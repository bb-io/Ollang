using Apps.Ollang.Dtos;
using Apps.Ollang.Models.Identifiers;
using Apps.Ollang.Models.Responses;
using Apps.Ollang.Utils;
using Blackbird.Applications.Sdk.Common;
using Blackbird.Applications.Sdk.Common.Actions;
using Blackbird.Applications.Sdk.Common.Exceptions;
using Blackbird.Applications.Sdk.Common.Invocation;
using RestSharp;

namespace Apps.Ollang.Actions;

[ActionList("Folders")]
public class FolderActions(InvocationContext invocationContext) : Invocable(invocationContext)
{
    [Action("Get folder", Description = "Get a folder's name and details by its ID.")]
    public async Task<FolderResponse> GetFolder([ActionParameter] FolderIdentifier input)
    {
        ActionInputValidator.ValidateRequired(input.FolderId, "Folder ID");
        var folders = await Client.Paginate<FolderDto>(page =>
            new RestRequest("/integration/folder", Method.Get)
                .AddQueryParameter("page", page)
                .AddQueryParameter("take", 50));

        var folder = folders.FirstOrDefault(folder => folder.Id == input.FolderId);
        if (folder is null)
            throw new PluginMisconfigurationException(
                "The folder could not be found in the connected account. Check the Folder ID and select a folder available to this connection.");

        return new FolderResponse(folder);
    }
}
