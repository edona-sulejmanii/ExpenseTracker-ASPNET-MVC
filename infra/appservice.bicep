targetScope = 'resourceGroup'

@description('Regjioni i lejuar për resurset e aplikacionit.')
param location string

@description('Emri i ambientit AZD.')
param environmentName string

@description('Emri publik i Web App-it.')
param webAppName string

var resourceToken = uniqueString(subscription().id, resourceGroup().id, location, environmentName)
var appServicePlanName = 'azasp${resourceToken}'

resource appServicePlan 'Microsoft.Web/serverfarms@2024-11-01' = {
  name: appServicePlanName
  location: location
  kind: 'linux'
  sku: {
    name: 'F1'
    tier: 'Free'
    size: 'F1'
    family: 'F'
    capacity: 1
  }
  properties: {
    reserved: true
  }
}

resource webApp 'Microsoft.Web/sites@2024-11-01' = {
  name: webAppName
  location: location
  kind: 'app,linux'
  tags: {
    'azd-env-name': environmentName
    'azd-project-name': 'expense-tracker'
    'azd-service-name': 'web'
  }
  properties: {
    serverFarmId: appServicePlan.id
    httpsOnly: true
    siteConfig: {
      linuxFxVersion: 'DOTNETCORE|10.0'
      ftpsState: 'Disabled'
      minTlsVersion: '1.2'
      http20Enabled: true
      appSettings: [
        {
          name: 'WEBSITE_ENABLE_APP_SERVICE_STORAGE'
          value: 'true'
        }
        {
          name: 'ConnectionStrings__ExpenseTracker'
          value: 'Data Source=/home/expenses.db'
        }
      ]
    }
  }
}

output appUrl string = 'https://${webAppName}.azurewebsites.net'
