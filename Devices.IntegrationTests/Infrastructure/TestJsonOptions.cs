using System.Text.Json;
using System.Text.Json.Serialization;

namespace Devices.IntegrationTests.Infrastructure
{
    /// <summary>
    /// Provides centralized JSON serialization options
    /// used across integration tests.
    /// </summary>
    public static class TestJsonOptions
    {
        /// <summary>
        /// Default JSON serializer configuration for tests.
        /// </summary>
        public static readonly JsonSerializerOptions Default =
            new(JsonSerializerDefaults.Web)
            {
                // Allows property name matching regardless of case
                // when deserializing JSON payloads
                PropertyNameCaseInsensitive = true,

                Converters =
                {
                    // Serializes and deserializes enums as strings
                    // without applying any naming policy
                    new JsonStringEnumConverter(namingPolicy: null)
                }
            };
    }
}
