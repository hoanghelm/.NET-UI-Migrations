# Topics 19: CORS Security

[<- Previous: Authorization: Roles & Policies](./18-authorization-roles-policies.md) | [Back to Index](./README.md) | [Next: API Key Authentication ->](./20-api-key-authentication.md)

---

## What Is CORS?

CORS (Cross-Origin Resource Sharing) is a browser security feature. When JavaScript on `https://frontend.com` tries to call an API on `https://api.backend.com`, the browser blocks it by default. CORS headers tell the browser "it's okay, I trust this origin."

This only applies to browser requests. Server-to-server calls, Postman, curl -- none of them care about CORS.

## When Do You Need It?

- Your frontend (React, Angular, etc.) is on a different domain than your API
- A third-party site needs to call your API
- During development when frontend runs on `localhost:3000` and API on `localhost:5000`

For a traditional MVC app where views and API live together, you technically don't need CORS. But this project has API endpoints that could be called from a separate frontend, so we configure it.

## Our CORS Configuration

See: `../Program.cs`

```csharp
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowConfigured", policy =>
    {
        var origins = builder.Configuration
            .GetSection("Cors:AllowedOrigins")
            .Get<string[]>() ?? Array.Empty<string>();

        policy.WithOrigins(origins)
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials();
    });
});
```

Then in the middleware pipeline:

```csharp
app.UseCors("AllowConfigured");
```

The allowed origins come from `appsettings.json`, so each environment can have its own list.

## Per-Environment Origins

See: `../appsettings.Development.json`

```json
{
  "Cors": {
    "AllowedOrigins": [ "http://localhost:5292", "https://localhost:7292" ]
  }
}
```

See: `../appsettings.Production.json`

```json
{
  "Cors": {
    "AllowedOrigins": [ "https://ecommerce-demo.com" ]
  }
}
```

Development is permissive (localhost ports). Production is locked down to the exact production domain.

## What Each Setting Does

| Setting | What It Does |
|---------|-------------|
| `WithOrigins(origins)` | Only these domains can call your API from a browser |
| `AllowAnyHeader()` | Accept any HTTP header (Content-Type, Authorization, etc.) |
| `AllowAnyMethod()` | Allow GET, POST, PUT, DELETE, etc. |
| `AllowCredentials()` | Allow cookies to be sent cross-origin |

### A Note on AllowCredentials

You cannot use `.AllowAnyOrigin()` together with `.AllowCredentials()`. That's a security rule -- if you're accepting cookies, you must specify exactly which origins are trusted.

## Common Mistake

Don't do this in production:

```csharp
// DO NOT do this
policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod();
```

This tells the browser "anyone can call my API," which defeats the purpose.

## Key Takeaways

- CORS is a browser-only security feature
- Always use explicit origins in production
- Keep the config in `appsettings.json` so each environment has its own rules
- Place `app.UseCors()` before `app.UseAuthorization()` in the pipeline

---

[<- Previous: Authorization: Roles & Policies](./18-authorization-roles-policies.md) | [Back to Index](./README.md) | [Next: API Key Authentication ->](./20-api-key-authentication.md)
