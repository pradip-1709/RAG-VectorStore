namespace HRPolicyAgent.Shared.Configuration;

/// <summary>
/// Configuration options for Azure OpenAI embeddings.
/// Shared by both <c>HRPolicyAgent.VectorStore</c> and <c>HRPolicyAgent.Ingestion</c>
/// — both projects generate embeddings from the same Azure OpenAI resource.
/// Bound from appsettings.json → "AzureOpenAI" section.
/// </summary>
public class EmbeddingOptions
{
    public const string SectionName = "AzureOpenAI";

    /// <summary>The Azure OpenAI service endpoint URL.</summary>
    public string Endpoint { get; set; } = string.Empty;

    /// <summary>The Azure OpenAI API key.</summary>
    public string ApiKey { get; set; } = string.Empty;

    /// <summary>Deployment name for the embedding model (e.g. text-embedding-ada-002).</summary>
    public string EmbeddingDeployment { get; set; } = "text-embedding-ada-002";
}
