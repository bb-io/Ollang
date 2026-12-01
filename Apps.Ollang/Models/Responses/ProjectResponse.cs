using Blackbird.Applications.Sdk.Common;
using Newtonsoft.Json;

namespace Apps.Ollang.Models.Responses;

public class ProjectResponse
{
    [Display("Project ID")]
    [JsonProperty("id")]
    public string ProjectId { get; set; } = string.Empty;

    [Display("Name")]
    public string Name { get; set; } = string.Empty;

    [Display("Folder ID", Description = "Folder containing this project, when assigned.")]
    [JsonProperty("folderId")]
    public string? FolderId { get; set; }

    [Display("Source language")]
    public string? SourceLanguage { get; set; }

    [Display("Created at")]
    public DateTime CreatedAt { get; set; }

    [Display("Orders count")]
    public int? OrdersCount { get; set; }
}
