using Azure;
using Azure.Search.Documents;
using Azure.Search.Documents.Models;
using HRPolicyAgent.Core.Entities;
using HRPolicyAgent.VectorStore.Configuration;
using Microsoft.Extensions.Options;

namespace HRPolicyAgent.Ingestion.Storage;

/// <summary>
/// Uploads embedded HR policy chunks to Azure AI Search.
/// </summary>
public class SearchIndexUploader
{
    private readonly SearchClient _searchClient;

    public SearchIndexUploader(IOptions<AzureSearchOptions> options)
    {
        var cfg = options.Value;

        _searchClient = new SearchClient(
            new Uri(cfg.Endpoint),
            cfg.IndexName,
            new AzureKeyCredential(cfg.ApiKey));
    }

    /// <summary>
    /// Uploads chunks in batches of 100 (Azure Search limit per request).
    /// Uses MergeOrUpload so re-running ingestion is idempotent.
    /// </summary>
    public async Task UploadAsync(IReadOnlyList<HrPolicyChunk> chunks)
    {
        const int batchSize = 100;

        for (int i = 0; i < chunks.Count; i += batchSize)
        {
            var batch = chunks.Skip(i).Take(batchSize);

            // Map domain entities to Azure Search documents
            var documents = batch.Select(c => new SearchDocument
            {
                ["chunk_id"]      = c.ChunkId,
                ["parent_id"]     = c.ParentId,
                ["content"]       = c.Content,
                ["title"]         = c.Title,
                ["url"]           = c.Url,
                ["filepath"]      = c.Filepath,
                ["contentVector"] = c.Embedding
            });

            await _searchClient.MergeOrUploadDocumentsAsync(documents);
        }
    }
}
