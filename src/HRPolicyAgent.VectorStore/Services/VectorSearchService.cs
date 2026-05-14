using Azure;
using Azure.AI.OpenAI;
using Azure.Search.Documents;
using Azure.Search.Documents.Models;
using HRPolicyAgent.Core.Entities;
using HRPolicyAgent.Core.Interfaces;
using HRPolicyAgent.Shared.Configuration;
using HRPolicyAgent.VectorStore.Configuration;
using Microsoft.Extensions.Options;
using OpenAI.Embeddings;

namespace HRPolicyAgent.VectorStore.Services;

/// <summary>
/// Implements semantic vector search using Azure AI Search and Azure OpenAI embeddings.
/// </summary>
public class VectorSearchService : IVectorSearchService
{
    private readonly SearchClient _searchClient;
    private readonly EmbeddingClient _embeddingClient;
    private readonly EmbeddingOptions _embeddingOptions;

    public VectorSearchService(
        IOptions<AzureSearchOptions> searchOptions,
        IOptions<EmbeddingOptions> embeddingOptions)
    {
        var search = searchOptions.Value;
        _embeddingOptions = embeddingOptions.Value;

        // Initialize Azure AI Search client
        _searchClient = new SearchClient(
            new Uri(search.Endpoint),
            search.IndexName,
            new AzureKeyCredential(search.ApiKey));

        // Initialize Azure OpenAI embedding client
        var openAiClient = new AzureOpenAIClient(
            new Uri(_embeddingOptions.Endpoint),
            new AzureKeyCredential(_embeddingOptions.ApiKey));

        _embeddingClient = openAiClient.GetEmbeddingClient(_embeddingOptions.EmbeddingDeployment);
    }

    /// <inheritdoc/>
    public async Task<IReadOnlyList<HrPolicyChunk>> SearchAsync(string query, int topK = 5)
    {
        // Step 1: Generate embedding for the user's query
        var embeddingResult = await _embeddingClient.GenerateEmbeddingAsync(query);
        var queryVector = embeddingResult.Value.ToFloats().ToArray();

        // Step 2: Perform vector search against Azure AI Search
        var vectorQuery = new VectorizedQuery(queryVector)
        {
            KNearestNeighborsCount = topK,
            Fields = { "contentVector" }
        };

        var searchOptions = new SearchOptions
        {
            VectorSearch = new VectorSearchOptions
            {
                Queries = { vectorQuery }
            },
            Size = topK,
            Select = { "chunk_id", "parent_id", "content", "title", "url", "filepath" }
        };

        var response = await _searchClient.SearchAsync<SearchDocument>(null, searchOptions);

        // Step 3: Map results to domain entities
        var results = new List<HrPolicyChunk>();

        await foreach (var result in response.Value.GetResultsAsync())
        {
            if ((result.Score ?? 0) < 0.8)
                continue;

            var chunk = new HrPolicyChunk
            {
                ChunkId  = result.Document.GetString("chunk_id") ?? string.Empty,
                ParentId = result.Document.GetString("parent_id") ?? string.Empty,
                Content  = result.Document.GetString("content") ?? string.Empty,
                Title    = result.Document.GetString("title") ?? string.Empty,
                Url      = result.Document.GetString("url") ?? string.Empty,
                Filepath = result.Document.GetString("filepath") ?? string.Empty,
                Score    = result.Score ?? 0
            };

            results.Add(chunk);
        }

        return results;
    }
}
