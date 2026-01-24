using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace EaFramework.Config;

public static class ConfigReader
{
    public static TestSettings ReadConfig()
    {
        // Use AppContext.BaseDirectory which is guaranteed to point to the output folder
        var configPath = Path.Combine(AppContext.BaseDirectory, "appsettings.json");

        if (!File.Exists(configPath))
            throw new FileNotFoundException($"Config file not found: {configPath}");

        var configFile = File.ReadAllText(configPath);

        var jsonSerializerSettings = new JsonSerializerOptions()
        {
            PropertyNameCaseInsensitive = true
        };

        jsonSerializerSettings.Converters.Add(new JsonStringEnumConverter());

        return JsonSerializer.Deserialize<TestSettings>(configFile, jsonSerializerSettings)
               ?? throw new InvalidOperationException("Failed to deserialize TestSettings from appsettings.json");
    }
}
