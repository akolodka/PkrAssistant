using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Logging;
using PkrAssistant.Api.Extensions;
using PkrAssistant.Application.ProtocolAssembly;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PkrAssistant.Api.Endpoints;

public static class DebugEndpoints
{
    private const string RouteGroup = "api/debug";

    public static void MapUtcEndpoint(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup(RouteGroup);

        group.MapGet("/utc", (ILoggerFactory factory, HttpContext context) =>
        {
            // хороший способ установить категорию записи => фильтры проходят => лог виден
            var logger = factory.CreateLogger(typeof(DebugEndpoints));

            var path = context.Request.Path;

            var requestMethod = context.Request.Method;

            // пустая строка в выводе указана намеренно, разделяет записи для человека
            logger.LogInformation("""
                 {Method} => "{Path}", текущее время UTC {Time}
        
                 """,
                 requestMethod,
                 path,
                 DateTime.UtcNow.AsRuTime());
        });
    }

    public static void MapExcelEndpoint(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup(RouteGroup);

        group.MapGet("/excel-file", async Task<IResult> (IProtocolAssemblyService service) =>
        {
            // Достаточно для интеграционного тестирования
            var request = new AssemblyRequest(Guid.Empty, new List<Guid>());

            var result = await service.AssembleAsync(request);

            if (result.IsSuccess is false)
            {
                return TypedResults.Problem(
                    title: "Некорректная сборка файла",
                    detail: "Отсутствует контент файла",
                    statusCode: StatusCodes.Status500InternalServerError);
            }

            // result.IsSuccess гарантирует, что FileContent не null
            byte[] fileContent = result.FileContent!;

            return TypedResults.File(
                fileContent,
                contentType: "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                fileDownloadName: "result.xlsx");
        });
    }
}
