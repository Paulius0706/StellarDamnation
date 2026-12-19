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

var web = builder.AddViteApp("web", "../StellarDamnation.Web")
    .WithReference(api)
    .WaitFor(api)
    .WithExternalHttpEndpoints()
    .WithUrlForEndpoint("http", url =>
    {
        url.DisplayText = "React App";
    });


builder.Build().Run();
