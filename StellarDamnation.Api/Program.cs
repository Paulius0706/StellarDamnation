var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddOpenApi();

// Allow the Vite dev server (and any local frontend) to call the API directly.
// The API gets a random port on every run, so allow any localhost origin.
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy => policy
        .SetIsOriginAllowed(origin =>
            Uri.TryCreate(origin, UriKind.Absolute, out var uri) &&
            (uri.Host == "localhost" || uri.Host == "127.0.0.1"))
        .AllowAnyHeader()
        .AllowAnyMethod());
});

var app = builder.Build();

// Configure the HTTP request pipeline.

app.UseHttpsRedirection();

app.UseCors();

app.UseAuthorization();

app.MapControllers();

app.MapOpenApi();

app.MapGet("/swagger", () => Results.Content(
    """
    <!DOCTYPE html>
    <html>
    <head>
      <title>StellarDamnation API - Swagger UI</title>
      <meta charset="utf-8" />
      <link rel="stylesheet" href="https://unpkg.com/swagger-ui-dist@5/swagger-ui.css" />
    </head>
    <body>
      <div id="swagger-ui"></div>
      <script src="https://unpkg.com/swagger-ui-dist@5/swagger-ui-bundle.js"></script>
      <script>
        SwaggerUIBundle({ url: '/openapi/v1.json', dom_id: '#swagger-ui' });
      </script>
    </body>
    </html>
    """,
    "text/html"));

// Handle --GenerateOpenApi argument to export OpenAPI document and exit
var generateOpenApiIndex = Array.FindIndex(args, arg => arg == "--GenerateOpenApi");
if (generateOpenApiIndex >= 0 && generateOpenApiIndex + 1 < args.Length)
{
    var outputPath = args[generateOpenApiIndex + 1];

    // Read the URL from launchSettings.json (http profile) so the generated
    // document stays in sync if the port changes there.
    var launchSettingsPath = Path.Combine(AppContext.BaseDirectory, "Properties", "launchSettings.json");
    using var launchSettingsDoc = System.Text.Json.JsonDocument.Parse(File.ReadAllText(launchSettingsPath));
    var applicationUrl = launchSettingsDoc.RootElement
        .GetProperty("profiles").GetProperty("http").GetProperty("applicationUrl").GetString()
        ?? throw new InvalidOperationException("Could not read applicationUrl from launchSettings.json.");
    var address = applicationUrl.Split(';')[0]; // first URL is the http one

    var task = app.RunAsync(address);
    await Task.Delay(2000); // Give the server time to start

    using var client = new HttpClient();
    var response = await client.GetStringAsync($"{address}/openapi/v1.json");

    Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);
    File.WriteAllText(outputPath, response);
    
    Console.WriteLine($"OpenAPI document generated at: {outputPath}");
    return;
}

app.Run();
