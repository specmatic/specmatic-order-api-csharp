using System.Text.Json.Serialization;

namespace order_api_csharp.models
{
    public class ErrorResponse
    {
        [JsonPropertyName("timestamp")]
        public required string TimeStamp { get; set; }

        [JsonPropertyName("error")]
        public required string Error { get; set; }

        [JsonPropertyName("message")]
        public required string Message { get; set; }

        public ErrorResponse() { }
    }
}
