namespace NutryFlux.Web.Response;

public record ErrorResponse(
    int StatusCode,
    string Message,
    string? Details = null
);