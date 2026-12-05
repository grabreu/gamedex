resource "azurerm_resource_group" "app" {
  name     = "rg-${var.workload}-${local.suffix}"
  location = var.location

  tags = local.tags
}

resource "azurerm_container_app" "api" {
  name                         = "ca-${var.workload}-api-${local.suffix}"
  resource_group_name          = azurerm_resource_group.app.name
  container_app_environment_id = data.azurerm_container_app_environment.cloud.id

  revision_mode         = "Single"
  workload_profile_name = "Consumption"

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

  tags = local.tags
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
