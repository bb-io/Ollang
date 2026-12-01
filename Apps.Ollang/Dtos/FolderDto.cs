using Newtonsoft.Json;

namespace Apps.Ollang.Dtos;

public class FolderDto
{
    public string Id { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public string? Type { get; set; }

    [JsonProperty("hexColor")]
    public string? HexColor { get; set; }

    [JsonProperty("createdAt")]
    public DateTime? CreatedAt { get; set; }

    [JsonProperty("projectCount")]
    public int? ProjectCount { get; set; }
}
