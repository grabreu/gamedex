# Create the API key secret

> **Status:** tested on 2026-12-07

Once, before the first `terraform apply`. The API reads its key from the shared Key Vault, and Terraform does not create the value.

## Steps

1. Store a random key in the vault:

   ```powershell
   az keyvault secret set --vault-name kv-grabreu-prd-brs --name gamedex-api-key --value ([guid]::NewGuid().ToString("N")) --output none
   ```
