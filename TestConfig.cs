using System;
using System.IO;
using System.Text.Json;

namespace MapNests.DotNet.SampleApp
{
    /// <summary>
    /// Simple configuration helper for test app.
    /// Loads API key, origin and environment from appsettings.json
    /// (optional "Environment": DEV, STAGE, UAT or PROD; defaults to PROD).
    /// </summary>
    internal static class TestConfig
    {
        private const string DefaultApiKey = "";
        private const string DefaultOrigin = "";

        public static string ApiKey { get; } = Load("ApiKey", DefaultApiKey);
        public static string Origin { get; } = Load("Origin", DefaultOrigin);

        public static EnvironmentType Environment { get; } =
            Enum.TryParse<EnvironmentType>(Load("Environment", "PROD"), ignoreCase: true, out var parsed) && Enum.IsDefined(parsed)
                ? parsed
                : EnvironmentType.PROD;

        private static string Load(string name, string fallback)
        {
            try
            {
                var baseDir = AppContext.BaseDirectory;
                var path = Path.Combine(baseDir, "appsettings.json");

                if (!File.Exists(path))
                {
                    return fallback;
                }//if

                using var doc = JsonDocument.Parse(File.ReadAllText(path));
                if (doc.RootElement.TryGetProperty("MapNests", out var mapNests) &&
                    mapNests.TryGetProperty(name, out var valueElement) &&
                    valueElement.ValueKind == JsonValueKind.String)
                {
                    var value = valueElement.GetString();
                    return string.IsNullOrWhiteSpace(value) ? fallback : value!;
                }//if
            }//try
            catch
            {
                // Ignore and fall back.
            }//catch

            return fallback;
        }//mthd
    }//cls
}//ns


