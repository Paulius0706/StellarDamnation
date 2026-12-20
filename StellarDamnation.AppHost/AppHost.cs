var builder = DistributedApplication.CreateBuilder(args);

var api = builder.AddDotnetProject("api", "../StellarDamnation.Api/StellarDamnation.Api.csproj")
    .WithUrls(context =>
    {
        context.Urls.Clear();
        var http = context.GetEndpoint("http");
        context.Urls.Add(new ResourceUrlAnnotation
        {
            Url = $"{http.Url}/swagger",
            DisplayText = "Swagger"
        });
    });

// Ensure OpenAPI document exists before starting web project
var openApiPath = Path.GetFullPath("../StellarDamnation.Web/src/api/v1.json");
if (!File.Exists(openApiPath))
{
    Console.WriteLine("OpenAPI document not found. Generating...");
    var apiProjectPath = Path.GetFullPath("../StellarDamnation.Api/StellarDamnation.Api.csproj");
    var processInfo = new System.Diagnostics.ProcessStartInfo
    {
        FileName = "dotnet",
        Arguments = $"run --project \"{apiProjectPath}\" -- --GenerateOpenApi \"{openApiPath}\"",
        RedirectStandardOutput = true,
        RedirectStandardError = true,
        UseShellExecute = false,
        CreateNoWindow = true
    };
    
    using var process = System.Diagnostics.Process.Start(processInfo);
    process?.WaitForExit();
    
    if (process?.ExitCode != 0)
    {
        Console.WriteLine($"Warning: Failed to generate OpenAPI document. Exit code: {process?.ExitCode}");
        Console.WriteLine(process?.StandardError.ReadToEnd());
    }
}


var webPort = 5173;
var web = builder.AddViteApp("web", "../StellarDamnation.Web")
    .WithEndpoint("http", e =>
    {
        e.Port = webPort;
        e.TargetPort = webPort;
        e.IsProxied = false;
    })
    .WithReference(api)
    .WaitFor(api)
    .WithEnvironment("VITE_PORT", webPort.ToString())
    .WithExternalHttpEndpoints()
    .WithUrls(context =>
    {
        context.Urls.Clear();
        context.Urls.Add(new ResourceUrlAnnotation
        {
            Url = $"http://localhost:{webPort}",
            DisplayText = "React App"
        });
    });


builder.Build().Run();
