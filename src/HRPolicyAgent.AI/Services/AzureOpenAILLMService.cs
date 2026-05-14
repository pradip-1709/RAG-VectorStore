using Azure.AI.OpenAI;
using Azure;
using HRPolicyAgent.AI.Configuration;
using HRPolicyAgent.Core.Interfaces;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using OpenAI.Chat;

namespace HRPolicyAgent.AI.Services;

/// <summary>
/// Azure OpenAI implementation of <see cref="ILLMService"/>.
/// Uses the Azure.AI.OpenAI SDK directly — independent of Semantic Kernel —
/// so <see cref="ILLMService"/> callers need no Kernel dependency.
/// </summary>
public sealed class AzureOpenAILLMService : ILLMService
{
    private readonly ChatClient _chatClient;
    private readonly ILogger<AzureOpenAILLMService> _logger;

    public AzureOpenAILLMService(
        IOptions<AzureOpenAIOptions> options,
        ILogger<AzureOpenAILLMService> logger)
    {
        _logger = logger;
        var cfg = options.Value;

        var azureClient = new AzureOpenAIClient(
            new Uri(cfg.Endpoint),
            new AzureKeyCredential(cfg.ApiKey));

        _chatClient = azureClient.GetChatClient(cfg.ChatDeployment);
    }

    /// <inheritdoc/>
    public async Task<string> GetResponseAsync(string prompt)
    {
        _logger.LogInformation("Sending prompt to Azure OpenAI");

        try
        {
            var messages = new List<ChatMessage>
            {
                new SystemChatMessage(
                    "You are an HR Policy Assistant. Answer only from the provided context."),
                new UserChatMessage(prompt)
            };

            var response = await _chatClient.CompleteChatAsync(messages);
            var answer = response.Value.Content[0].Text;

            _logger.LogInformation("Azure OpenAI response received ({Chars} chars)", answer.Length);
            return answer;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Azure OpenAI call failed");
            throw;
        }
    }
}
