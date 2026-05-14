using Azure;
using HRPolicyAgent.Core.Interfaces;
using HRPolicyAgent.Shared.Configuration;
using HRPolicyAgent.VectorStore.Configuration;
using HRPolicyAgent.VectorStore.Services;
using Microsoft.SemanticKernel.Connectors.AzureAISearch;

namespace HRPolicyAgent.Api.Extensions;

/// <summary>
/// Registers the vector search services into DI.
/// </summary>
public static class VectorStoreServiceExtensions
{
    public static IServiceCollection AddVectorStore(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // Bind Azure Search config
        services.Configure<AzureSearchOptions>(
            configuration.GetSection(AzureSearchOptions.SectionName));

        // Bind embedding config (shared with ingestion)
        services.Configure<EmbeddingOptions>(
            configuration.GetSection(EmbeddingOptions.SectionName));

        // Azure AI Search vector store (backed by Azure AI Search)
        var searchOptions = configuration.GetSection(AzureSearchOptions.SectionName).Get<AzureSearchOptions>()!;
        services.AddAzureAISearchVectorStore(
            new Uri(searchOptions.Endpoint),
            new AzureKeyCredential(searchOptions.ApiKey));

        services.AddScoped<IVectorSearchService, VectorSearchService>();

        return services;
    }
}
