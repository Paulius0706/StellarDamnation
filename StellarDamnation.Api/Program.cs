using System.Text.RegularExpressions;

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

// Handle --GenerateOpenApi argument to export the OpenAPI document and exit.
// Runs on an ephemeral port so it never conflicts with a running API instance.
var generateOpenApiIndex = Array.FindIndex(args, arg => arg == "--GenerateOpenApi");
if (generateOpenApiIndex >= 0)
{
    var outputPath = args[generateOpenApiIndex + 1];

    var task = app.RunAsync("http://127.0.0.1:0");
    await Task.Delay(2000); // Give the server time to start

    var boundAddress = app.Services
        .GetRequiredService<Microsoft.AspNetCore.Hosting.Server.IServer>()
        .Features
        .Get<Microsoft.AspNetCore.Hosting.Server.Features.IServerAddressesFeature>()!
        .Addresses
        .First();

    // The OpenAPI document path is declared as assembly metadata in the csproj.
    var documentPath = typeof(Program).Assembly
        .GetCustomAttributes(typeof(System.Reflection.AssemblyMetadataAttribute), false)
        .Cast<System.Reflection.AssemblyMetadataAttribute>()
        .First(a => a.Key == "OpenApiDocumentPath")
        .Value;

    using var client = new HttpClient();
    var response = await client.GetStringAsync($"{boundAddress}/{documentPath}");

    Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);
    File.WriteAllText(outputPath, response);

    Console.WriteLine($"OpenAPI document generated at: {outputPath}");
    await app.StopAsync();
    return;
}

app.Run();

