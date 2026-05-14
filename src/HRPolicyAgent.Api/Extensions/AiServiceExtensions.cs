using HRPolicyAgent.AI.Configuration;
using HRPolicyAgent.AI.Kernel;
using HRPolicyAgent.AI.Services;
using HRPolicyAgent.Core.Interfaces;

namespace HRPolicyAgent.Api.Extensions;

/// <summary>
/// Registers Azure OpenAI LLM, Azure OpenAI embeddings,
/// and the HR Agent RAG pipeline into DI.
/// </summary>
public static class AiServiceExtensions
{
    public static IServiceCollection AddAiServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.Configure<AzureOpenAIOptions>(
            configuration.GetSection(AzureOpenAIOptions.SectionName));

        // Azure OpenAI for both LLM and embeddings
        services.AddScoped<ILLMService, AzureOpenAILLMService>();
        services.AddScoped<IEmbeddingService, AzureOpenAIEmbeddingService>();
        services.AddSingleton<KernelFactory>();
        services.AddScoped<IHrAgentService, HrAgentService>();

        return services;
    }
}
