using FriendsOnWheel.Contracts.Auth;
using FriendsOnWheel.Contracts.Dtos;
using FriendsOnWheel.Contracts.Enums;
using FriendsOnWheel.Persistence;
using FriendsOnWheel.Users.Application;
using FriendsOnWheel.Users.Application.Abstractions;
using FriendsOnWheel.Users.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();
builder.Services.AddPersistence(builder.Configuration);
builder.Services.AddUsersApplication();
builder.Services.AddUsersInfrastructure();
builder.Services.AddFriendsOnWheelAuthentication(builder.Configuration);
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

app.MapGet("/users", async (
    UserStatus? status,
    DateTimeOffset? since,
    IUsersService usersService,
    CancellationToken cancellationToken) =>
{
    var users = await usersService.ListUsersAsync(status, since, cancellationToken);
    return Results.Ok(users);
})
.RequireAuthorization(FoWPolicies.AdminOnly)
.WithName("ListUsers");

app.MapGet("/users/{id:guid}", async (
    Guid id,
    IUsersService usersService,
    CancellationToken cancellationToken) =>
{
    var user = await usersService.GetUserAsync(id, cancellationToken);
    return user is null ? Results.NotFound() : Results.Ok(user);
})
.RequireAuthorization(FoWPolicies.AdminOnly)
.WithName("GetUser");

app.MapPatch("/users/{id:guid}/status", async (
    Guid id,
    UpdateUserStatusRequest request,
    IUsersService usersService,
    CancellationToken cancellationToken) =>
{
    var user = await usersService.UpdateStatusAsync(id, request.Status, cancellationToken);
    return user is null ? Results.NotFound() : Results.Ok(user);
})
.RequireAuthorization(FoWPolicies.AdminOnly)
.WithName("UpdateUserStatus");

app.Run();
