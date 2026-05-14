namespace HRPolicyAgent.Shared.Constants;

/// <summary>
/// Centralised constants shared across the HRPolicyAgent solution.
/// Avoids magic numbers being scattered and duplicated across projects.
/// </summary>
public static class AgentConstants
{
    // -------------------------------------------------------
    // Chunking (TextChunker)
    // -------------------------------------------------------

    /// <summary>Target chunk size in words (~400 words ≈ 500 tokens).</summary>
    public const int ChunkSize = 400;

    /// <summary>Slide-forward step — yields a 50-word overlap between chunks.</summary>
    public const int ChunkStepSize = 350;

    // -------------------------------------------------------
    // Embedding (EmbeddingGenerator)
    // -------------------------------------------------------

    /// <summary>Maximum number of texts sent per Azure OpenAI embedding API call.</summary>
    public const int EmbeddingBatchSize = 16;

    // -------------------------------------------------------
    // Vector Search
    // -------------------------------------------------------

    /// <summary>Default number of nearest-neighbour results to return.</summary>
    public const int DefaultTopK = 5;

    /// <summary>Default Azure AI Search index name for HR policy chunks.</summary>
    public const string DefaultIndexName = "hr-policies";

    // -------------------------------------------------------
    // AI / RAG
    // -------------------------------------------------------

    /// <summary>Number of retrieved chunks fed into the RAG context window.</summary>
    public const int RagTopK = 5;
}
