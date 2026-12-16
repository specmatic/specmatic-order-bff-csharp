using System.Text.Json.Serialization;
namespace order_bff_csharp.models;

public class IdResponse(int id)
{
    [JsonPropertyName("id")]public int Id { get; init; } = id;
}