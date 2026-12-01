using Apps.Ollang.Handlers;
using Blackbird.Applications.Sdk.Common;
using Blackbird.Applications.Sdk.Common.Dynamic;

namespace Apps.Ollang.Models.Identifiers;

public class FolderIdentifier
{
    [Display("Folder ID", Description = "Folder to retrieve.")]
    [DataSource(typeof(FolderDataSourceHandler))]
    public string FolderId { get; set; } = string.Empty;
}
