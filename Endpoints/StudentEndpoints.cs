using estudiantes_icinf.Models;
using estudiantes_icinf.Repositories;

namespace estudiantes_icinf.Endpoints;

public static class StudentEndpoints
{
    public static void MapStudentEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/students").WithTags("Students");
        group.MapGet("/", async (IStudentRepository repo) =>
        {
            var students = await repo.GetAllAsync();
            var response = new ApiResponse<IEnumerable<Student>>(
                success: true,
                statusCode: 200,
                message: $"Se obtuvieron {students.Count()} estudiantes exitosamente.",
                data: students
            );
            return Results.Ok(response);
        });

        group.MapGet("/{id:guid}", async (Guid id, IStudentRepository repo) =>
        {
            var student = await repo.GetByIdAsync(id);
            if (student == null)
            {
                var errorResponse = new ApiResponse<Student>(
                    success: false,
                    statusCode: 404,
                    message: $"No se encontró ningún estudiante con el ID {id}.",
                    data: null
                );
                return Results.Json(errorResponse, statusCode: 404);
            }

            var successResponse = new ApiResponse<Student>(
                success: true,
                statusCode: 200,
                message: "Estudiante recuperado con éxito.",
                data: student
            );
            return Results.Ok(successResponse);
        });

        group.MapPost("/", async (CreateStudentDto dto, IStudentRepository repo) =>
        {
            if (await repo.GetByEmailAsync(dto.Email) is not null)
            {
                var errorResponse = new ApiResponse<object>(
                    success: false,
                    statusCode: 409,
                    message: "El email ya está registrado.",
                    data: null
                );
                return Results.Json(errorResponse, statusCode: 409);
            }

            var creado = await repo.AddAsync(dto);
            var successResponse = new ApiResponse<Student>(
                success: true,
                statusCode: 201,
                message: "Estudiante creado exitosamente.",
                data: creado
            );
            return Results.Json(successResponse, statusCode: 201);
        });

        group.MapPatch("/{id:guid}", async (Guid id, UpdateStudentDto dto, IStudentRepository repo) =>
        {
            if (dto.Email is not null && await repo.GetByEmailAsync(dto.Email, id) is not null)
            {
                var errorResponse = new ApiResponse<object>(
                    success: false,
                    statusCode: 409,
                    message: "El email ya está registrado.",
                    data: null
                );
                return Results.Json(errorResponse, statusCode: 409);
            }

            var actualizado = await repo.UpdateAsync(id, dto);
            var successResponse = new ApiResponse<Student>(
                success: true,
                statusCode: 200,
                message: "Estudiante actualizado con éxito.",
                data: actualizado
            );
            return Results.Ok(successResponse);
        });

        group.MapDelete("/{id:guid}", async (Guid id, IStudentRepository repo) =>
        {
            await repo.DeleteAsync(id);
            var successResponse = new ApiResponse<object>(
                success: true,
                statusCode: 200,
                message: "Estudiante eliminado exitosamente.",
                data: null
            );
            return Results.Ok(successResponse);
        });
    }
}
