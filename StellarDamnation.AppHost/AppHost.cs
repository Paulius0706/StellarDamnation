var builder = DistributedApplication.CreateBuilder(args);

var api = builder.AddDotnetProject("api", "../StellarDamnation.Api/StellarDamnation.Api.csproj");

var web = builder.AddNpmApp("web", "../StellarDamnation.Web", "dev")
        .WithReference(api)
       .WaitFor(api);

// The dashboard renders links from ResourceUrlAnnotation. Remove all auto-generated
// ones so each resource shows exactly ONE link, then add a single explicit link below.
foreach (var resource in new IResource[] { api.Resource, web.Resource })
{
    foreach (var annotation in resource.Annotations.OfType<ResourceUrlAnnotation>().ToList())
    {
        resource.Annotations.Remove(annotation);
    }
}

// After the orchestrator allocates the real ports, add exactly one link per resource.
builder.Eventing.Subscribe<AfterEndpointsAllocatedEvent>((@event, ct) =>
{
    foreach (var ep in api.Resource.Annotations.OfType<EndpointAnnotation>())
    {
        if (ep.Name == "swagger" && ep.AllocatedEndpoint is { } apiAllocated)
        {
            api.Resource.Annotations.Add(new ResourceUrlAnnotation
            {
                Url = $"http://localhost:{apiAllocated.Port}/swagger",
                DisplayText = $"Swagger ({apiAllocated.Port})"
            });
        }
    }

    foreach (var ep in web.Resource.Annotations.OfType<EndpointAnnotation>())
    {
        if (ep.UriScheme == "http" && ep.AllocatedEndpoint is { } webAllocated)
        {
            web.Resource.Annotations.Add(new ResourceUrlAnnotation
            {
                Url = $"http://localhost:{webAllocated.Port}",
                DisplayText = $"Web ({webAllocated.Port})"
            });
            break;
        }
    }

    return Task.CompletedTask;
});

// Named endpoint so the swagger port can be found above. UriScheme/Transport http because
// the API's swagger page is served over plain http (https would hit the redirect port).
api.WithEndpoint("swagger", e =>
{
    e.UriScheme = "http";
    e.Name = "swagger";
    e.Transport = "http";
});


builder.Build().Run();
