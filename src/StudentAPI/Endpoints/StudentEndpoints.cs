using StudentApi.Models;
using StudentApi.Services;

namespace StudentApi.Endpoints;

public static class StudentEndpoint
{
    private static string _route = "/students";

    public static IEndpointRouteBuilder MapStudents(
        this IEndpointRouteBuilder routes)
    {
        var group = routes.MapGroup(_route);

        group.MapGet("/", async (StudentService service) =>
        {
            var list = await service.GetAsync();
            return Results.Ok(list);
        });

        group.MapGet("/{id}", async (StudentService service, string id) =>
        {
            var s = await service.GetAsync(id);
            return Results.Ok(s);
        });

        group.MapPost("/", async (StudentService service, Student s) =>
        {
            await service.CreateAsync(s);
            return Results.Created($"{_route}/{s.Id}", s);
        });

        group.MapPut("/", async (StudentService service, Student s, string id) =>
        {
            var student = await service.GetAsync(id);

            if (student is null)
                return Results.NotFound();

            s.Id = id;

            await service.UpdateAsync(id, s);
            return Results.NoContent();
        });

        group.MapDelete("/", async (StudentService service, string id) =>
        {
            var student = await service.GetAsync(id);

            if (student is null)
                return Results.NotFound();

            await service.RemoveAsync(id);
            return Results.NoContent();
        });


        // Assignment 7
        // Insert many
        group.MapPost("/many", async (StudentService service, List<Student> students) =>
        {
            await service.CreateManyAsync(students);
            return Results.Ok(students);
        });

        // Filter by last name
        group.MapGet("/lastname/{lastName}", async (StudentService service, string lastName) =>
        {
            var list = await service.FilterByLastNameAsync(lastName);
            return Results.Ok(list);
        });

        // Students younger than X
        group.MapGet("/younger", async (StudentService service, int age) =>
        {
            var list = await service.GetYoungerThanAsync(age);
            return Results.Ok(list);
        });

        return routes;
    }
    
}
