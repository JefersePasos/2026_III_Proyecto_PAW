using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http.HttpResults;
using PAW.DataAccess.Repositories;
using PAW.Models.DTO;

namespace PAW.MinimalAPI.Endpoints;

/// <summary>
/// Minimal API de Tasks. Sigue el patron del tutorial de Microsoft (MapGroup, TypedResults y DTOs),
/// pero usa la tabla Tasks y el repositorio inyectado en lugar de TodoItems y un DbContext.
/// </summary>
public static class TaskEndpoints
{
    public static RouteGroupBuilder MapTaskEndpoints(this IEndpointRouteBuilder routes)
    {
        var group = routes.MapGroup("/tasks").WithTags("Tasks");

        group.MapGet("/", GetAllTasks).WithName("GetTasks");
        group.MapGet("/{id:int}", GetTask).WithName("GetTaskById");
        group.MapPost("/", CreateTask).WithName("CreateTask");
        group.MapPut("/{id:int}", UpdateTask).WithName("UpdateTask");
        group.MapDelete("/{id:int}", DeleteTask).WithName("DeleteTask");

        return group;
    }

    // GET /tasks
    private static async Task<Ok<List<PawTaskDTO>>> GetAllTasks(IPawTaskRepository repository)
    {
        var tasks = await repository.ReadAsync() ?? [];
        return TypedResults.Ok(tasks.Select(PawTaskDTO.ConvertFrom).ToList());
    }

    // GET /tasks/{id}
    private static async Task<Results<Ok<PawTaskDTO>, NotFound>> GetTask(int id, IPawTaskRepository repository)
    {
        var task = await repository.FindAsync(id);
        if (task is null)
        {
            return TypedResults.NotFound();
        }

        return TypedResults.Ok(PawTaskDTO.ConvertFrom(task));
    }

    // POST /tasks
    private static async Task<Results<Created<PawTaskDTO>, ValidationProblem>> CreateTask(PawTaskDTO dto, IPawTaskRepository repository)
    {
        if (!TryValidate(dto, out var errors))
        {
            return TypedResults.ValidationProblem(errors);
        }

        var entity = PawTaskDTO.ConvertTo(dto);
        entity.Id = 0;
        entity.CreatedAt = DateTime.Now;
        entity.LastModified = DateTime.Now;

        await repository.CreateAsync(entity);

        return TypedResults.Created($"/tasks/{entity.Id}", PawTaskDTO.ConvertFrom(entity));
    }

    // PUT /tasks/{id}
    private static async Task<Results<NoContent, NotFound, ValidationProblem>> UpdateTask(int id, PawTaskDTO dto, IPawTaskRepository repository)
    {
        if (!TryValidate(dto, out var errors))
        {
            return TypedResults.ValidationProblem(errors);
        }

        var existing = await repository.FindAsync(id);
        if (existing is null)
        {
            return TypedResults.NotFound();
        }

        var entity = PawTaskDTO.ConvertTo(dto);
        entity.Id = id;
        entity.CreatedAt = existing.CreatedAt;
        entity.LastModified = DateTime.Now;

        await repository.UpdateAsync(entity);

        return TypedResults.NoContent();
    }

    // DELETE /tasks/{id}
    private static async Task<Results<NoContent, NotFound>> DeleteTask(int id, IPawTaskRepository repository)
    {
        var existing = await repository.FindAsync(id);
        if (existing is null)
        {
            return TypedResults.NotFound();
        }

        await repository.DeleteAsync(existing);

        return TypedResults.NoContent();
    }

    // Los Minimal APIs no validan DataAnnotations solos: se validan aqui las reglas del DTO
    private static bool TryValidate(PawTaskDTO dto, out Dictionary<string, string[]> errors)
    {
        var results = new List<ValidationResult>();
        var isValid = Validator.TryValidateObject(dto, new ValidationContext(dto), results, validateAllProperties: true);

        errors = results
            .SelectMany(r => r.MemberNames.DefaultIfEmpty(string.Empty)
                .Select(member => (Member: member, Message: r.ErrorMessage ?? "Invalid value.")))
            .GroupBy(x => x.Member)
            .ToDictionary(g => g.Key, g => g.Select(x => x.Message).ToArray());

        return isValid;
    }
}
