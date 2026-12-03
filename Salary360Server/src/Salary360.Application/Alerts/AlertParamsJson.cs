using System.Text.Json;

namespace Salary360.Application.Alerts;

public static class AlertParamsJson
{
    private static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web);

    public static string Serialize(IReadOnlyDictionary<string, object> parameters)
        => JsonSerializer.Serialize(parameters, Options);

    public static IReadOnlyDictionary<string, object> Deserialize(string json)
    {
        if (string.IsNullOrWhiteSpace(json))
            return new Dictionary<string, object>();

        try
        {
            return JsonSerializer.Deserialize<Dictionary<string, object>>(json, Options)
                   ?? new Dictionary<string, object>();
        }
        catch (JsonException)
        {
            return new Dictionary<string, object>();
        }
    }
}