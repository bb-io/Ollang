using Apps.Ollang.Handlers;
using Blackbird.Applications.Sdk.Common;
using Blackbird.Applications.Sdk.Common.Dynamic;

namespace Apps.Ollang.Models.Identifiers;

public class ProjectIdentifier
{
    [Display("Project ID", Description = "Project to retrieve.")]
    [DataSource(typeof(ProjectDataSourceHandler))]
    public string ProjectId { get; set; } = string.Empty;
}
