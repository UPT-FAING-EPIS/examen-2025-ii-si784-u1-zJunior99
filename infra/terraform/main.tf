provider "azurerm" {
  features {}
}

resource "azurerm_resource_group" "main" {
  name     = "apuestas-deportivas-rg"
  location = "East US"
}

resource "azurerm_app_service_plan" "main" {
  name                = "apuestas-deportivas-plan"
  location            = azurerm_resource_group.main.location
  resource_group_name = azurerm_resource_group.main.name
  sku {
    tier     = "Standard"
    size     = "S1"
  }
}

resource "azurerm_app_service" "backend" {
  name                = "apuestas-deportivas-backend"
  location            = azurerm_resource_group.main.location
  resource_group_name = azurerm_resource_group.main.name
  app_service_plan_id = azurerm_app_service_plan.main.id

  app_settings = {
    "WEBSITE_NODE_DEFAULT_VERSION" = "14"
    "ConnectionStrings:DefaultConnection" = "Your_Connection_String_Here"
  }
}

resource "azurerm_app_service" "frontend" {
  name                = "apuestas-deportivas-frontend"
  location            = azurerm_resource_group.main.location
  resource_group_name = azurerm_resource_group.main.name
  app_service_plan_id = azurerm_app_service_plan.main.id

  app_settings = {
    "REACT_APP_API_URL" = "https://${azurerm_app_service.backend.default_site_hostname}/api"
  }
}

output "backend_url" {
  value = azurerm_app_service.backend.default_site_hostname
}

output "frontend_url" {
  value = azurerm_app_service.frontend.default_site_hostname
}