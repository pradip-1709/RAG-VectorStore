using HRPolicyAgent.Core.Entities;

namespace HRPolicyAgent.Core.Interfaces;

/// <summary>
/// Abstraction over any vector store backend (in-memory, Azure AI Search, etc.).
/// Callers add chunks and query by embedding — unaware of storage details.
/// </summary>
public interface IVectorStore
{
    /// <summary>Adds a batch of chunks (with pre-computed embeddings) to the store.</summary>
    Task AddAsync(IEnumerable<HrPolicyChunk> chunks);

    /// <summary>
    /// Returns the <paramref name="topK"/> chunks closest to <paramref name="queryEmbedding"/>
    /// by cosine similarity.
    /// </summary>
    Task<IReadOnlyList<HrPolicyChunk>> SearchAsync(float[] queryEmbedding, int topK = 5);

    /// <summary>Removes all chunks from the store (used before re-ingestion).</summary>
    Task ClearAsync();
}
