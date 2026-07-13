namespace NutryFlux.Domain.Configuration;

public class OpenFoodFactsSettings
{
    public string BaseAddress { get; set; } = string.Empty;
    public int TimeoutSeconds { get; set; } = 30;
    public int CacheExpirationMinutes { get; set; } = 60;
    public string UserAgent { get; set; } = string.Empty;
}