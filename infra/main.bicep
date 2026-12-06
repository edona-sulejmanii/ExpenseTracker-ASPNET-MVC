targetScope = 'subscription'

@description('Regjioni i lejuar për resurset e aplikacionit.')
param location string

@description('Emri i ambientit AZD.')
param environmentName string

@description('Emri publik i Web App-it.')
param webAppName string

@description('Resource group-i i aplikacionit.')
param resourceGroupName string

resource appResourceGroup 'Microsoft.Resources/resourceGroups@2024-03-01' = {
  name: resourceGroupName
  location: location
}

module appService './appservice.bicep' = {
  name: 'appservice-${environmentName}'
  scope: appResourceGroup
  params: {
    location: location
    environmentName: environmentName
    webAppName: webAppName
  }
}

output appUrl string = appService.outputs.appUrl
