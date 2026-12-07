# infra

Infrastructure for gamedex. It runs on the shared environment from [cloud](https://github.com/grabreu/cloud).

Run the commands from the repository root.

## Resources

| Resource            | Name                                                                     |
| ------------------- | ------------------------------------------------------------------------ |
| Resource group      | `rg-gamedex-prd-brs`                                                     |
| Cosmos DB database  | `gamedex`, container `games` with a vector index (in the shared account) |
| API identity        | `id-gamedex-api-prd-brs`                                                 |
| Container App       | `ca-gamedex-api-prd-brs`                                                 |
| Deploy identity     | `id-gamedex-cd-prd-brs`                                                  |
| Managed certificate | `cert-gamedex-api-prd-brs` (in the shared environment)                   |
| DNS records         | `api.gamedex` and `asuid.api.gamedex` on `grabreu.dev`                   |

## Usage

State is in the HCP Terraform workspace `gamedex-prd` (execution mode **Local**); CI only runs fmt and validate.

```powershell
terraform login
az login
$env:ARM_SUBSCRIPTION_ID = az account show --query id --output tsv
$env:CLOUDFLARE_API_TOKEN = Read-Host "Cloudflare token"
terraform -chdir=infra/envs/prd init
terraform -chdir=infra/envs/prd plan
terraform -chdir=infra/envs/prd apply
```

## Manual steps

Not managed by Terraform:

- API key secret in the shared Key Vault, before the first apply:

  ```powershell
  az keyvault secret set --vault-name kv-grabreu-prd-brs --name gamedex-api-key --value ([guid]::NewGuid().ToString("N")) --output none
  ```

- Cloudflare API token with `DNS: Edit` and `Zone: Read` on `grabreu.dev`.
- `AZURE_CLIENT_ID`, `AZURE_TENANT_ID` and `AZURE_SUBSCRIPTION_ID` secrets in the `prd` environment, used by the deploy job.
- Certificate binding, once after the certificate is created ([provider issue](https://github.com/hashicorp/terraform-provider-azurerm/issues/27362)):

  ```powershell
  az containerapp hostname bind --hostname api.gamedex.grabreu.dev --resource-group rg-gamedex-prd-brs --name ca-gamedex-api-prd-brs --environment (az containerapp env show --name cae-grabreu-prd-brs --resource-group rg-grabreu-prd-brs --query id --output tsv) --certificate cert-gamedex-api-prd-brs --validation-method CNAME
  ```

## Checks

```bash
terraform fmt -check -recursive infra
terraform -chdir=infra/envs/prd init -backend=false
terraform -chdir=infra/envs/prd validate
```
