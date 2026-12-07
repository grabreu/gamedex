resource "azurerm_resource_group" "app" {
  name     = "rg-${var.workload}-${local.suffix}"
  location = var.location

  tags = local.tags
}

resource "azurerm_cosmosdb_sql_database" "main" {
  name                = var.workload
  resource_group_name = data.azurerm_resource_group.cloud.name
  account_name        = data.azurerm_cosmosdb_account.cloud.name

  lifecycle {
    prevent_destroy = true
  }
}

resource "azapi_resource" "games_container" {
  type      = "Microsoft.DocumentDB/databaseAccounts/sqlDatabases/containers@2026-07-15"
  name      = "games"
  parent_id = azurerm_cosmosdb_sql_database.main.id

  body = {
    properties = {
      resource = {
        id           = "games"
        partitionKey = { paths = ["/id"], kind = "Hash" }

        vectorEmbeddingPolicy = {
          vectorEmbeddings = [{
            path             = "/embedding"
            dataType         = "float32"
            dimensions       = 1536
            distanceFunction = "cosine"
          }]
        }

        indexingPolicy = {
          includedPaths = [{ path = "/*" }]
          excludedPaths = [{ path = "/embedding/*" }, { path = "/\"_etag\"/?" }]
          vectorIndexes = [{ path = "/embedding", type = "quantizedFlat" }]
        }
      }

      options = { throughput = 400 }
    }
  }
}

resource "azurerm_user_assigned_identity" "api" {
  name                = "id-${var.workload}-api-${local.suffix}"
  resource_group_name = azurerm_resource_group.app.name
  location            = azurerm_resource_group.app.location

  tags = local.tags
}

resource "azurerm_cosmosdb_sql_role_assignment" "api" {
  resource_group_name = data.azurerm_resource_group.cloud.name
  account_name        = data.azurerm_cosmosdb_account.cloud.name

  principal_id       = azurerm_user_assigned_identity.api.principal_id
  role_definition_id = "${data.azurerm_cosmosdb_account.cloud.id}/sqlRoleDefinitions/00000000-0000-0000-0000-000000000002" # Cosmos DB Built-in Data Contributor
  scope              = "${data.azurerm_cosmosdb_account.cloud.id}/dbs/${azurerm_cosmosdb_sql_database.main.name}"
}

resource "azurerm_role_assignment" "api_key" {
  principal_id   = azurerm_user_assigned_identity.api.principal_id
  principal_type = "ServicePrincipal"

  role_definition_name = "Key Vault Secrets User"
  scope                = "${data.azurerm_key_vault.cloud.id}/secrets/${var.workload}-api-key"
}

resource "azurerm_role_assignment" "api_openai" {
  principal_id   = azurerm_user_assigned_identity.api.principal_id
  principal_type = "ServicePrincipal"

  role_definition_name = "Cognitive Services OpenAI User"
  scope                = data.azurerm_cognitive_account.cloud.id
}

resource "azurerm_container_app" "api" {
  name                         = "ca-${var.workload}-api-${local.suffix}"
  resource_group_name          = azurerm_resource_group.app.name
  container_app_environment_id = data.azurerm_container_app_environment.cloud.id

  revision_mode         = "Single"
  workload_profile_name = "Consumption"

  identity {
    type         = "UserAssigned"
    identity_ids = [azurerm_user_assigned_identity.api.id]
  }

  secret {
    name                = "api-key"
    key_vault_secret_id = "${data.azurerm_key_vault.cloud.vault_uri}secrets/${var.workload}-api-key"
    identity            = azurerm_user_assigned_identity.api.id
  }

  ingress {
    external_enabled = true
    target_port      = 8080

    traffic_weight {
      latest_revision = true
      percentage      = 100
    }
  }

  template {
    min_replicas = 0
    max_replicas = 1

    container {
      name   = "api"
      image  = "ghcr.io/grabreu/gamedex-api:b15bf815bb0fbb3aabf3442033f1f11ed95b0af6"
      cpu    = 0.25
      memory = "0.5Gi"

      env {
        name  = "ASPNETCORE_FORWARDEDHEADERS_ENABLED"
        value = "true"
      }

      env {
        name  = "ConnectionStrings__Cosmos"
        value = data.azurerm_cosmosdb_account.cloud.endpoint
      }

      env {
        name  = "ConnectionStrings__OpenAI"
        value = "${data.azurerm_cognitive_account.cloud.endpoint}openai/v1/"
      }

      env {
        name  = "AZURE_CLIENT_ID"
        value = azurerm_user_assigned_identity.api.client_id
      }

      env {
        name        = "Authentication__Schemes__ApiKey__Key"
        secret_name = "api-key"
      }

      liveness_probe {
        transport = "HTTP"
        port      = 8080
        path      = "/health/live"
      }

      readiness_probe {
        transport = "HTTP"
        port      = 8080
        path      = "/health/ready"
      }
    }
  }

  lifecycle {
    ignore_changes = [template[0].container[0].image]
  }

  depends_on = [azurerm_role_assignment.api_key]

  tags = local.tags
}

resource "cloudflare_dns_record" "api" {
  zone_id = data.cloudflare_zone.main.zone_id
  name    = local.api_hostname
  type    = "CNAME"
  content = azurerm_container_app.api.ingress[0].fqdn
  ttl     = 1
  proxied = false
}

resource "cloudflare_dns_record" "api_verification" {
  zone_id = data.cloudflare_zone.main.zone_id
  name    = "asuid.${local.api_hostname}"
  type    = "TXT"
  content = "\"${azurerm_container_app.api.custom_domain_verification_id}\""
  ttl     = 1
}

resource "azurerm_container_app_custom_domain" "api" {
  name             = local.api_hostname
  container_app_id = azurerm_container_app.api.id

  depends_on = [cloudflare_dns_record.api, cloudflare_dns_record.api_verification]

  lifecycle {
    ignore_changes = [certificate_binding_type, container_app_environment_certificate_id]
  }
}

resource "azurerm_container_app_environment_managed_certificate" "api" {
  name                         = "cert-${var.workload}-api-${local.suffix}"
  container_app_environment_id = data.azurerm_container_app_environment.cloud.id
  subject_name                 = local.api_hostname
  domain_control_validation    = "CNAME"

  tags = local.tags

  depends_on = [azurerm_container_app_custom_domain.api]
}

resource "azurerm_user_assigned_identity" "cd" {
  name                = "id-${var.workload}-cd-${local.suffix}"
  resource_group_name = azurerm_resource_group.app.name
  location            = azurerm_resource_group.app.location

  tags = local.tags
}

resource "azurerm_federated_identity_credential" "cd" {
  name                      = "github-prd"
  user_assigned_identity_id = azurerm_user_assigned_identity.cd.id

  issuer   = "https://token.actions.githubusercontent.com"
  audience = ["api://AzureADTokenExchange"]
  subject  = "repo:grabreu@314079170/gamedex@1484750267:environment:prd"
}

resource "azurerm_role_assignment" "cd_app" {
  principal_id   = azurerm_user_assigned_identity.cd.principal_id
  principal_type = "ServicePrincipal"

  role_definition_name = "Container Apps Contributor"
  scope                = azurerm_container_app.api.id
}
