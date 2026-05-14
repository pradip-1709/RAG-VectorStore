namespace HRPolicyAgent.Core.Entities;

/// <summary>
/// Represents a chunk of an HR policy document stored in the Azure AI Search vector index.
/// Field names mirror the hr-policies index schema.
/// </summary>
public class HrPolicyChunk
{
    /// <summary>Unique identifier for this chunk (maps to chunk_id).</summary>
    public string ChunkId { get; set; } = Guid.NewGuid().ToString();

    /// <summary>Identifier of the parent document (maps to parent_id).</summary>
    public string ParentId { get; set; } = string.Empty;

    /// <summary>The text content of this chunk (maps to content).</summary>
    public string Content { get; set; } = string.Empty;

    /// <summary>Title of the source document (maps to title).</summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>URL of the source document (maps to url).</summary>
    public string Url { get; set; } = string.Empty;

    /// <summary>File path of the source document (maps to filepath).</summary>
    public string Filepath { get; set; } = string.Empty;

    /// <summary>The embedding vector for semantic search (maps to contentVector).</summary>
    public float[] Embedding { get; set; } = [];

    /// <summary>Relevance score returned from vector search.</summary>
    public double Score { get; set; }
}
