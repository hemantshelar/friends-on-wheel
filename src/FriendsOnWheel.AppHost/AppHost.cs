var builder = DistributedApplication.CreateBuilder(args);

var connectionString = builder.Configuration["ConnectionStrings:friendsdb"]
    ?? throw new InvalidOperationException("ConnectionStrings:friendsdb is required in AppHost configuration.");

IResourceBuilder<ProjectResource> ApplySharedConfig(IResourceBuilder<ProjectResource> project) =>
    project
        .WithEnvironment("ConnectionStrings__friendsdb", connectionString)
        .WithEnvironment("Jwt__SigningKey", builder.Configuration["Jwt:SigningKey"] ?? "")
        .WithEnvironment("Jwt__Issuer", builder.Configuration["Jwt:Issuer"] ?? "friends-on-wheel")
        .WithEnvironment("Jwt__Audience", builder.Configuration["Jwt:Audience"] ?? "friends-on-wheel-api")
        .WithEnvironment("Authentication__Google__ClientId", builder.Configuration["Authentication:Google:ClientId"] ?? "")
        .WithEnvironment("Authentication__Google__ClientSecret", builder.Configuration["Authentication:Google:ClientSecret"] ?? "")
        .WithEnvironment("Chat__Provider", builder.Configuration["Chat:Provider"] ?? "OpenAI")
        .WithEnvironment("Chat__Endpoint", builder.Configuration["Chat:Endpoint"] ?? "")
        .WithEnvironment("Chat__Model", builder.Configuration["Chat:Model"] ?? "")
        .WithEnvironment("Chat__ApiKey", builder.Configuration["Chat:ApiKey"] ?? "")
        .WithEnvironment("Web__AuthCallbackUrl", builder.Configuration["Web:AuthCallbackUrl"] ?? "");

var identity = ApplySharedConfig(builder.AddProject<Projects.FriendsOnWheel_Identity_Api>("identity"))
    .WithExternalHttpEndpoints();

var users = ApplySharedConfig(builder.AddProject<Projects.FriendsOnWheel_Users_Api>("users"))
    .WithReference(identity);

var events = ApplySharedConfig(builder.AddProject<Projects.FriendsOnWheel_Events_Api>("events"))
    .WithReference(identity);

var notifications = ApplySharedConfig(builder.AddProject<Projects.FriendsOnWheel_Notifications_Api>("notifications"));

var agent = ApplySharedConfig(builder.AddProject<Projects.FriendsOnWheel_Agent_Api>("agent"))
    .WithReference(identity)
    .WithExternalHttpEndpoints();

var gateway = ApplySharedConfig(builder.AddProject<Projects.FriendsOnWheel_Gateway>("gateway"))
    .WithReference(identity)
    .WithReference(users)
    .WithReference(events)
    .WithReference(notifications)
    .WithExternalHttpEndpoints();

ApplySharedConfig(builder.AddProject<Projects.FriendsOnWheel_Web>("web"))
    .WithReference(gateway)
    .WithReference(agent)
    .WithReference(identity)
    .WithExternalHttpEndpoints();

builder.Build().Run();
