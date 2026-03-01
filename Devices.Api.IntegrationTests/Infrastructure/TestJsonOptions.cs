using System.Text.Json;
using System.Text.Json.Serialization;

namespace Devices.Api.IntegrationTests.Infrastructure
{
    public static class TestJsonOptions
    {
        public static readonly JsonSerializerOptions Default =
            new(JsonSerializerDefaults.Web)
            {
                PropertyNameCaseInsensitive = true,
                Converters =
                {
                    new JsonStringEnumConverter(namingPolicy: null)
                }
            };
    }
}