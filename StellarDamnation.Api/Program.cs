var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.

app.UseHttpsRedirection();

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

app.Run();
