using FriendsOnWheel.Agent.Application;
using FriendsOnWheel.Agent.Infrastructure;
using FriendsOnWheel.Contracts.Auth;
using FriendsOnWheel.Contracts.Dtos;
using FriendsOnWheel.Contracts.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();
builder.Services.AddFriendsOnWheelOptions(builder.Configuration);
builder.Services.AddFriendsOnWheelAuthentication(builder.Configuration);
builder.Services.AddAgentApplication();
builder.Services.AddAgentInfrastructure();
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

app.MapPost("/chat", async (
    ChatRequest request,
    System.Security.Claims.ClaimsPrincipal user,
    AgentChatService chatService,
    CancellationToken cancellationToken) =>
{
    var response = await chatService.ChatAsync(request, user, cancellationToken);
    return Results.Ok(response);
})
.RequireAuthorization(FoWPolicies.ApprovedUser)
.WithName("AgentChat");

app.Run();
