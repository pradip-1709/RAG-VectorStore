using Azure;
using Azure.AI.OpenAI;
using HRPolicyAgent.Core.Entities;
using HRPolicyAgent.Shared.Configuration;
using HRPolicyAgent.Shared.Constants;
using Microsoft.Extensions.Options;
using OpenAI.Embeddings;

namespace HRPolicyAgent.Ingestion.Embeddings;

/// <summary>
/// Generates embeddings for policy chunks using Azure OpenAI.
/// </summary>
public class EmbeddingGenerator
{
    private readonly EmbeddingClient _client;

    public EmbeddingGenerator(IOptions<EmbeddingOptions> options)
    {
        var cfg = options.Value;

        var openAiClient = new AzureOpenAIClient(
            new Uri(cfg.Endpoint),
            new AzureKeyCredential(cfg.ApiKey));

        _client = openAiClient.GetEmbeddingClient(cfg.EmbeddingDeployment);
    }

    /// <summary>
    /// Generates and attaches an embedding vector to each chunk.
    /// Sends chunks in batches of 16 to stay within API limits.
    /// </summary>
    public async Task GenerateAsync(IList<HrPolicyChunk> chunks)
    {
        const int batchSize = AgentConstants.EmbeddingBatchSize;

        for (int i = 0; i < chunks.Count; i += batchSize)
        {
            var batch = chunks.Skip(i).Take(batchSize).ToList();
            var texts = batch.Select(c => c.Content).ToList();

            // Call Azure OpenAI to embed the batch
            var response = await _client.GenerateEmbeddingsAsync(texts);

            // Attach each embedding vector back to its chunk
            for (int j = 0; j < batch.Count; j++)
                batch[j].Embedding = response.Value[j].ToFloats().ToArray();
        }
    }
}
