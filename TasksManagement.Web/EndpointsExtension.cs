using Microsoft.AspNetCore.Mvc;
using TasksManagement.Domain.Models;
using TasksManagement.Domain.Services;

namespace TasksManagement.Web;

public static class EndpointsExtension
{
    public static void MapEndpoints(this IEndpointRouteBuilder routes)
    {
        var group = routes.MapGroup("api/v1");

        group.MapGet("/tasks", async (ITasksService taskService, ManagedTaskStatus status) =>
        {
            var result = await taskService.Get(status);
            return result.GetHttpResult();
        })
        .AddEndpointFilter<LoggingFilter>()
        .WithOpenApi();

        group.MapGet("/tasks/{id}", async (ITasksService taskservice, int id) =>
        {
            var result = await taskservice.GetById(id);
            return result.GetHttpResult();
        })
       .AddEndpointFilter<LoggingFilter>()
       .WithOpenApi();

        group.MapPost("/tasks", async (ITasksService tasksSerive, [FromBody] ManagedTask managedTask) =>
        {
            var result = await tasksSerive.Create(managedTask);
            return result.GetHttpResult();
        })
        .AddEndpointFilter<LoggingFilter>()
        .WithOpenApi();
    }

    public static IResult GetHttpResult<T>(this Result<T> result)
    {
        return result.ErrorCode switch
        {
            ErrorCode.Success => Results.Ok(result.Data),
            ErrorCode.Created => Results.Created(
            $"/tasks/{(result.Data as ManagedTask)?.Id}",
            result.Data
        ),
            ErrorCode.NotFound => Results.NotFound(new { error = result.ErrorDescription }),
            ErrorCode.BadRequest => Results.BadRequest(new { error = result.ErrorDescription }),
            ErrorCode.Conflict => Results.Conflict(new
            {
                error = result.ErrorDescription
            }),
            ErrorCode.ServerError => Results.Problem(
            title: "Server Error",
            detail: result.ErrorDescription,
            statusCode: StatusCodes.Status500InternalServerError
        ),

            _ => Results.Problem(
                     title: "Unknown Error",
                     detail: result.ErrorDescription,
                     statusCode: StatusCodes.Status500InternalServerError
                 )

        };
    }
}