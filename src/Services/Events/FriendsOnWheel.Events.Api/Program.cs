using FriendsOnWheel.Contracts.Extensions;
using FriendsOnWheel.Events.Api;
using FriendsOnWheel.Events.Infrastructure;
using FriendsOnWheel.Persistence;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();
builder.Services.AddFriendsOnWheelAuthentication(builder.Configuration);
builder.Services.AddPersistence(builder.Configuration);
builder.Services.AddEventsInfrastructure();
builder.Services.AddOpenApi();

var app = builder.Build();

app.MapDefaultEndpoints();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapEventEndpoints();

app.Run();
