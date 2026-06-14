var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();
builder.Services.AddFriendsOnWheelAuthentication(builder.Configuration);
builder.Services.AddReverseProxy()
    .LoadFromConfig(builder.Configuration.GetSection("ReverseProxy"));

var app = builder.Build();

app.MapDefaultEndpoints();
app.UseAuthentication();
app.UseAuthorization();
app.MapReverseProxy();

app.Run();
