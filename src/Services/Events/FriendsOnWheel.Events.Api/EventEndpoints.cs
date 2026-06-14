using System.Security.Claims;
using FriendsOnWheel.Contracts.Auth;
using FriendsOnWheel.Contracts.Dtos;
using FriendsOnWheel.Events.Domain;
using Microsoft.AspNetCore.Mvc;

namespace FriendsOnWheel.Events.Api;

public static class EventEndpoints
{
    public static IEndpointRouteBuilder MapEventEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/events")
            .RequireAuthorization(FoWPolicies.ApprovedUser);

        group.MapGet("/", async (IEventsService eventsService, ClaimsPrincipal user, CancellationToken cancellationToken) =>
        {
            var userId = GetUserId(user);
            var events = await eventsService.ListEventsForUserAsync(userId, cancellationToken);
            return Results.Ok(events);
        });

        group.MapGet("/near", async (
            [FromQuery] string location,
            IEventsService eventsService,
            CancellationToken cancellationToken) =>
        {
            if (string.IsNullOrWhiteSpace(location))
            {
                return Results.BadRequest(new { error = "Query parameter 'location' is required." });
            }

            var events = await eventsService.ListEventsNearLocationAsync(location, cancellationToken);
            return Results.Ok(events);
        });

        group.MapGet("/{id:guid}", async (
            Guid id,
            IEventsService eventsService,
            CancellationToken cancellationToken) =>
        {
            var eventDto = await eventsService.GetByIdAsync(id, cancellationToken);
            return eventDto is null ? Results.NotFound() : Results.Ok(eventDto);
        });

        group.MapPost("/", async (
            CreateEventRequest request,
            IEventsService eventsService,
            ClaimsPrincipal user,
            CancellationToken cancellationToken) =>
        {
            var userId = GetUserId(user);
            var created = await eventsService.CreateAsync(request, userId, cancellationToken);
            return Results.Created($"/events/{created.Id}", created);
        }).RequireAuthorization(FoWPolicies.AdminOnly);

        group.MapPut("/{id:guid}", async (
            Guid id,
            UpdateEventRequest request,
            IEventsService eventsService,
            CancellationToken cancellationToken) =>
        {
            var updated = await eventsService.UpdateAsync(id, request, cancellationToken);
            return updated is null ? Results.NotFound() : Results.Ok(updated);
        }).RequireAuthorization(FoWPolicies.AdminOnly);

        group.MapDelete("/{id:guid}", async (
            Guid id,
            IEventsService eventsService,
            CancellationToken cancellationToken) =>
        {
            var deleted = await eventsService.DeleteAsync(id, cancellationToken);
            return deleted ? Results.NoContent() : Results.NotFound();
        }).RequireAuthorization(FoWPolicies.AdminOnly);

        group.MapPost("/{id:guid}/invitations", async (
            Guid id,
            SendInvitationsRequest request,
            IEventsService eventsService,
            CancellationToken cancellationToken) =>
        {
            try
            {
                var invitations = await eventsService.SendInvitationsAsync(
                    id,
                    request.UserIds,
                    cancellationToken);

                return Results.Ok(invitations);
            }
            catch (KeyNotFoundException)
            {
                return Results.NotFound();
            }
        }).RequireAuthorization(FoWPolicies.AdminOnly);

        return app;
    }

    private static Guid GetUserId(ClaimsPrincipal user)
    {
        var userIdValue = user.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? user.FindFirstValue("sub");

        if (string.IsNullOrWhiteSpace(userIdValue) || !Guid.TryParse(userIdValue, out var userId))
        {
            throw new InvalidOperationException("Authenticated user id claim is missing or invalid.");
        }

        return userId;
    }
}
