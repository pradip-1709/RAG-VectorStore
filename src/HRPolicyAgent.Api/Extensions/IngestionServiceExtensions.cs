using HRPolicyAgent.Ingestion;
using HRPolicyAgent.Ingestion.Chunking;
using HRPolicyAgent.Ingestion.Embeddings;
using HRPolicyAgent.Ingestion.Storage;

namespace HRPolicyAgent.Api.Extensions;

/// <summary>
/// Registers the ingestion pipeline and its dependencies into DI.
/// PolicyIngestionPipeline loads PDFs, chunks text, generates embeddings,
/// and uploads them to Azure AI Search.
/// </summary>
public static class IngestionServiceExtensions
{
    public static IServiceCollection AddIngestionPipeline(
        this IServiceCollection services)
    {
        services.AddScoped<TextChunker>();
        services.AddScoped<EmbeddingGenerator>();
        services.AddScoped<SearchIndexUploader>();
        services.AddScoped<PolicyIngestionPipeline>();

        return services;
    }
}
