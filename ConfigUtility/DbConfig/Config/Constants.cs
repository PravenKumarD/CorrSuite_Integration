namespace corr.app.config;

public class Constant
{
  public static string APP_SETTINGS = """
{
  "ConnectionStrings": {
    "CorrIntegrationDbConnectionStringSQL": "{CONN_STR}"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
"AllowedHosts": "*",
  "Kestrel": {
    "Endpoints": {
      "Http": {
        "Url": "http://0.0.0.0:{HTTP_PORT}"
      }
    }
  }
}
""";

  public static string DATA_SCANNER_CONFIG = """
{
  "ConnectionStrings": {
    "CorrIntegrationDbConnectionStringPg": "",
    "CorrIntegrationDbConnectionStringSQL": "{CONN_STR}"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning",
      "Microsoft.EntityFrameworkCore.Database.Command": "Warning"
    }
  },
  "AllowedHosts": "*"
}
""";



  public static string API_SETTINGS = """
{
  "ConnectionStrings": {
    "CorrIntegrationDbConnectionStringSQL": "{CONN_STR}"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
"AllowedHosts": "*",
  "Kestrel": {
    "Endpoints": {
      "Http": {
        "Url": "http://0.0.0.0:{HTTP_API_PORT}"
      }
    }
  }
}
""";

}