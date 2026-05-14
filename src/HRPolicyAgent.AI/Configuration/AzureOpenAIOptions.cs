namespace HRPolicyAgent.AI.Configuration;

/// <summary>
/// Settings for the Azure OpenAI chat completion model.
/// Bound from appsettings.json → "AzureOpenAI" section.
/// </summary>
public class AzureOpenAIOptions
{
    public const string SectionName = "AzureOpenAI";

    /// <summary>Azure OpenAI service endpoint, e.g. https://my-resource.openai.azure.com/</summary>
    public string Endpoint { get; set; } = string.Empty;

    /// <summary>API key for the Azure OpenAI resource.</summary>
    public string ApiKey { get; set; } = string.Empty;

    /// <summary>Deployment name for the chat completion model (e.g. gpt-4o).</summary>
    public string ChatDeployment { get; set; } = "gpt-4o";

    /// <summary>Deployment name for the embedding model (e.g. text-embedding-ada-002).</summary>
    public string EmbeddingDeployment { get; set; } = "text-embedding-ada-002";
}
