using HRPolicyAgent.AI.Configuration;
using Microsoft.Extensions.Options;
using Microsoft.SemanticKernel;

namespace HRPolicyAgent.AI.Kernel;

/// <summary>
/// Builds and configures the Semantic Kernel instance.
///
/// Responsibilities:
///   - Register Azure OpenAI chat completion service.
///   - Keep kernel creation isolated so it can be unit-tested or swapped.
/// </summary>
public class KernelFactory
{
    private readonly AzureOpenAIOptions _options;

    public KernelFactory(IOptions<AzureOpenAIOptions> options)
    {
        _options = options.Value;
    }

    /// <summary>
    /// Creates a new <see cref="Microsoft.SemanticKernel.Kernel"/> wired to Azure OpenAI.
    /// </summary>
    public Microsoft.SemanticKernel.Kernel Create()
    {
        var builder = Microsoft.SemanticKernel.Kernel.CreateBuilder();

        // Register Azure OpenAI as the chat completion back-end
        builder.AddAzureOpenAIChatCompletion(
            deploymentName: _options.ChatDeployment,
            endpoint: _options.Endpoint,
            apiKey: _options.ApiKey);

        return builder.Build();
    }
}
