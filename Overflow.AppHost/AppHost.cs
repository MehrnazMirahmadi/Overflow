var builder = DistributedApplication.CreateBuilder(args);
var keycloak = builder.AddKeycloak("keycloak", 6001)
    .WithDataVolume("keyclock-data");

builder.Build().Run();

