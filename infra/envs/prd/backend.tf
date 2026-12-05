terraform {
  required_version = "~> 1.17"

  cloud {
    organization = "grabreu"

    workspaces {
      name = "gamedex-prd"
    }
  }

  required_providers {
    azurerm = {
      source  = "hashicorp/azurerm"
      version = "~> 5.0"
    }
  }
}

provider "azurerm" {
  features {}
}
