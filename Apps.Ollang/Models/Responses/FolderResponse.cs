using Apps.Ollang.Dtos;
using Blackbird.Applications.Sdk.Common;

namespace Apps.Ollang.Models.Responses;

public class FolderResponse
{
    public FolderResponse(FolderDto folder)
    {
        FolderId = folder.Id;
        Name = folder.Name;
        Type = folder.Type;
        HexColor = folder.HexColor;
        CreatedAt = folder.CreatedAt;
        ProjectCount = folder.ProjectCount;
    }

    [Display("Folder ID")]
    public string FolderId { get; set; }

    [Display("Name")]
    public string Name { get; set; }

    [Display("Type")]
    public string? Type { get; set; }

    [Display("Hex color")]
    public string? HexColor { get; set; }

    [Display("Created at")]
    public DateTime? CreatedAt { get; set; }

    [Display("Project count")]
    public int? ProjectCount { get; set; }
}
