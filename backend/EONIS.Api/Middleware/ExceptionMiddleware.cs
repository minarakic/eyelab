using System.Text.Json;
using EONIS.Api.Exceptions;

namespace EONIS.Api.Middleware;

/// <summary>
/// Globalni middleware koji hvata sve izuzetke i vraća konzistentan JSON odgovor (ProblemDetails stil).
/// Poznati (AppException) se mapiraju na odgovarajući status kod; ostali na 500.
/// </summary>
public class ExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionMiddleware> _logger;

    public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (AppException ex)
        {
            await PosaljiOdgovor(context, ex.StatusCode, ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Neočekivana greška pri obradi zahteva.");
            await PosaljiOdgovor(context, StatusCodes.Status500InternalServerError,
                "Došlo je do neočekivane greške na serveru.");
        }
    }

    private static async Task PosaljiOdgovor(HttpContext context, int status, string poruka)
    {
        context.Response.ContentType = "application/json";
        context.Response.StatusCode = status;
        var telo = JsonSerializer.Serialize(new { status, poruka });
        await context.Response.WriteAsync(telo);
    }
}
