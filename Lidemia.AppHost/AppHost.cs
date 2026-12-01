var builder = DistributedApplication.CreateBuilder(args);

builder.AddDotnetProject("web", "..\\Lidemia\\Lidemia.csproj");

builder.Build().Run();
