# infra

Infrastructure for gamedex. It runs on the shared environment from [cloud](https://github.com/grabreu/cloud).

Requires Terraform `~> 1.17`, the Azure CLI, access to the [state storage](https://github.com/grabreu/cloud/blob/main/docs/runbooks/create-state-storage.md), a [Cloudflare token](../docs/runbooks/create-cloudflare-token.md) and the [API key secret](../docs/runbooks/create-api-key-secret.md). Run the commands from the repository root.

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

## Run

Once:

```powershell
az login
$env:ARM_SUBSCRIPTION_ID = az account show --query id --output tsv
$env:CLOUDFLARE_API_TOKEN = Read-Host "Cloudflare token"
terraform -chdir=infra/envs/prd init
```

Then:

```powershell
terraform -chdir=infra/envs/prd plan
terraform -chdir=infra/envs/prd apply
```

## Commands

```bash
# checks
terraform fmt -check -recursive infra
terraform -chdir=infra/envs/prd init -backend=false
terraform -chdir=infra/envs/prd validate
```

## Deploy

Terraform is applied locally by a human; the state is in Azure Blob Storage (`gamedex-prd.tfstate` in the `tfstate` container of `stgrabreutfstateprdbrs`) and CI only runs fmt and validate.
