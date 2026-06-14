using FriendsOnWheel.Contracts.Extensions;
using FriendsOnWheel.Notifications.Api;
using FriendsOnWheel.Notifications.Infrastructure;
using FriendsOnWheel.Persistence;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();
builder.Services.AddFriendsOnWheelOptions(builder.Configuration);
builder.Services.AddPersistence(builder.Configuration);
builder.Services.AddNotificationsInfrastructure();
builder.Services.AddOpenApi();

var app = builder.Build();

app.MapDefaultEndpoints();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.MapNotificationEndpoints();

app.Run();
