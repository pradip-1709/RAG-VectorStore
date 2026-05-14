namespace HRPolicyAgent.VectorStore.Configuration;

/// <summary>
/// Configuration options for Azure AI Search.
/// </summary>
public class AzureSearchOptions
{
    public const string SectionName = "AzureSearch";

    /// <summary>
    /// The Azure AI Search service endpoint URL.
    /// </summary>
    public string Endpoint { get; set; } = string.Empty;

    /// <summary>
    /// The admin or query API key.
    /// </summary>
    public string ApiKey { get; set; } = string.Empty;

    /// <summary>
    /// The name of the search index containing HR policy chunks.
    /// </summary>
    public string IndexName { get; set; } = "hr-policies";
}
