using Apps.Ollang.Models.Identifiers;
using Apps.Ollang.Models.Responses;
using Apps.Ollang.Utils;
using Blackbird.Applications.Sdk.Common;
using Blackbird.Applications.Sdk.Common.Actions;
using Blackbird.Applications.Sdk.Common.Invocation;
using RestSharp;

namespace Apps.Ollang.Actions;

[ActionList("Projects")]
public class ProjectActions(InvocationContext invocationContext) : Invocable(invocationContext)
{
    [Action("Get project", Description = "Get project details, including the folder it belongs to.")]
    public async Task<ProjectResponse> GetProject([ActionParameter] ProjectIdentifier input)
    {
        ActionInputValidator.ValidateRequired(input.ProjectId, "Project ID");
        var request = new RestRequest(
            $"/integration/project/{Uri.EscapeDataString(input.ProjectId)}",
            Method.Get);
        return await Client.ExecuteWithErrorHandling<ProjectResponse>(request);
    }
}
