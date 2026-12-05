# infra

Azure resources for gamedex. It runs on the shared environment from [cloud](https://github.com/grabreu/cloud).

Run the commands from the repository root.

## Resources

| Resource        | Name                     |
| --------------- | ------------------------ |
| Resource group  | `rg-gamedex-prd-brs`     |
| Container App   | `ca-gamedex-api-prd-brs` |
| Deploy identity | `id-gamedex-cd-prd-brs`  |

## Usage

State is in the HCP Terraform workspace `gamedex-prd` (execution mode **Local**); CI only runs fmt and validate. Needs `terraform login`.

```powershell
az login
$env:ARM_SUBSCRIPTION_ID = az account show --query id --output tsv
terraform -chdir=infra/envs/prd init
terraform -chdir=infra/envs/prd plan
terraform -chdir=infra/envs/prd apply
```

The deploy job uses the `AZURE_CLIENT_ID`, `AZURE_TENANT_ID` and `AZURE_SUBSCRIPTION_ID` secrets of the `prd` environment.

## Checks

```bash
terraform fmt -check -recursive infra
terraform -chdir=infra/envs/prd init -backend=false
terraform -chdir=infra/envs/prd validate
```
