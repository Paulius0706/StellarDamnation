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
