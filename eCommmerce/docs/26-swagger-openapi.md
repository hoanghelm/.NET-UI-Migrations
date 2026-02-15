[← Previous: Topic 25](./25-restful-api.md) | [Back to Index](./README.md) | [Next: Topic 27 →](./27-frontend-javascript-architecture.md)

# Topics 26: Swagger & OpenAPI

Swagger gives you a web UI to browse and test your API endpoints without writing any client code. You fire up the app, go to `/swagger`, and you get an interactive page listing every endpoint with the ability to send requests right from the browser.

## Setting It Up

The setup in our project is conditional -- Swagger is only enabled when the config says so.

See: `../Program.cs`

```csharp
var enableSwagger = builder.Configuration.GetValue<bool>("App:EnableSwagger");
if (enableSwagger)
{
    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddSwaggerGen(options =>
    {
        options.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
        {
            Title = "eCommerce API",
            Version = "v1"
        });
    });
}
```

And the middleware:

```csharp
if (enableSwagger)
{
    app.UseSwagger();
    app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "eCommerce API v1"));
}
```

Two steps: register the services, then add the middleware. Both are guarded by the feature flag.

## The Feature Flag

In `appsettings.json` (base config), Swagger is off by default:

```json
"App": {
    "EnableSwagger": false
}
```

In `appsettings.Development.json`, it is turned on:

```json
"App": {
    "EnableSwagger": true
}
```

In `appsettings.Production.json`, it stays off:

```json
"App": {
    "EnableSwagger": false
}
```

This is a good pattern -- you want interactive API docs during development, but you probably do not want to expose them in production.

## Accessing Swagger

Based on the launch profile in `Properties/launchSettings.json`, the development URLs are:

- HTTP: `http://localhost:5292`
- HTTPS: `https://localhost:7264`

So Swagger is available at:

```
http://localhost:5292/swagger
https://localhost:7264/swagger
```

You will see all your API controllers listed with expandable sections for each endpoint. Click on an endpoint, hit "Try it out", fill in parameters, and execute.

## When to Use It

Swagger is great for:
- **Quick testing** -- faster than Postman for simple requests
- **Team communication** -- backend and frontend devs can see the API contract
- **Exploring the API** -- when you forget what endpoints exist

That said, for anything complex (auth flows, chained requests), you will still want Postman or a similar tool.

## How It Works Under the Hood

`AddEndpointsApiExplorer()` tells .NET to discover all your API endpoints. `AddSwaggerGen()` generates an OpenAPI spec (a JSON document describing your API). `UseSwaggerUI()` serves a web page that renders that spec interactively.

The spec itself is always available at `/swagger/v1/swagger.json` if you want to use it with other tools or code generators.

---

[← Previous: Topic 25](./25-restful-api.md) | [Back to Index](./README.md) | [Next: Topic 27 →](./27-frontend-javascript-architecture.md)
