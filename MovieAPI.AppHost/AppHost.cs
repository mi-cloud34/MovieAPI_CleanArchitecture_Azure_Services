using Microsoft.Extensions.Hosting;

var builder = DistributedApplication.CreateBuilder(args);

var movieApi = builder.AddProject<Projects.MovieAPI_WebAPI>("movieapi-webapi");

if (builder.Environment.IsDevelopment())
{
    
    var localDb = builder.AddConnectionString("PostgreSql");
    
    movieApi.WithReference(localDb);
}
else
{

    var prodDb = builder.AddConnectionString("PostgreSql");
    var redis = builder.AddConnectionString("Redis");
    var serviceBus = builder.AddConnectionString("AzureBus");
    var storage = builder.AddConnectionString("Azure-Storage");
    
    movieApi.WithReference(prodDb)
            .WithReference(redis)
            .WithReference(serviceBus)
            .WithReference(storage);
}

builder.Build().Run();
