using HRPolicyAgent.Core.Entities;

namespace HRPolicyAgent.Core.Interfaces;

/// <summary>
/// Provides semantic search over HR policy chunks stored in a vector database.
/// </summary>
public interface IVectorSearchService
{
    /// <summary>
    /// Searches for the most relevant policy chunks matching the query.
    /// </summary>
    /// <param name="query">The user's natural language query.</param>
    /// <param name="topK">Number of top results to return.</param>
    /// <returns>A list of relevant policy chunks ranked by similarity.</returns>
    Task<IReadOnlyList<HrPolicyChunk>> SearchAsync(string query, int topK = 5);
}
