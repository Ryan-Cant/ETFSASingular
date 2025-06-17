# ETFSA

For more detail on the project, please follow this [link](https://singularsystems.sharepoint.com/sites/ScrummyBears/_layouts/15/Doc.aspx?sourcedoc=%7Bedc2c661-7f90-4848-83ca-72bbe0701e05%7D&action=edit&wd=target%28ETFSA.one%7Cad22d905-6588-4664-96e8-b81d04c7cceb%2FOverview%7Ce78c2d36-381b-4980-968f-7ba18095fb4d%2F%29&wdorigin=703&wdpartid=%7B07930887-e2e4-4d2c-bb78-e342f32f3214%7D%7B254%7D&wdsectionfileid=ad22d905-6588-4664-96e8-b81d04c7cceb)
<br/><br/>

## 🛠 Project Setup

### Setting Up Environment Variables for KYCDD Integration

This project uses environment variables to securely provide sensitive API keys (`KYCDDApiKey` and `KYCDDWebhookSigningKey`) at runtime. These keys are **not hardcoded** in the `web.config` file, and instead are injected via [ASP.NET Config Builders](https://learn.microsoft.com/en-us/aspnet/config-builder).
<br/><br/>

#### How to Set the Values

Run the following **PowerShell commands as Administrator** to define the environment variables at the machine level:

```powershell
[System.Environment]::SetEnvironmentVariable("KYCDDApiKey", "your-api-key", "Machine")
[System.Environment]::SetEnvironmentVariable("KYCDDWebhookSigningKey", "your-signing-key", "Machine")
```

> 🛑 Make sure you run PowerShell **as Administrator** — otherwise the variables won’t persist at the machine level.  
> 🛑 Please replace the "your-api-key" and "your-signing-key" with the actual keys  
<br/><br/>

#### Web.config Reference

These values are declared in `web.config` like this:

```xml
<appSettings configBuilders="Environment">
  ...
  <add key="KYCDDApiKey" value="KYCDDApiKey from Web.config" />
  <add key="KYCDDWebhookSigningKey" value="KYCDDWebhookSigningKey from Web.config" />
  ...
</appSettings>
```

At runtime, the values from the **environment** will override the ones in `web.config`. If the environment variables are not found, the fallback values from `value="..."` will be used instead.
