output "api_url" {
  value = "https://${azurerm_container_app.api.ingress[0].fqdn}"
}

output "cd_client_id" {
  value = azurerm_user_assigned_identity.cd.client_id
}
