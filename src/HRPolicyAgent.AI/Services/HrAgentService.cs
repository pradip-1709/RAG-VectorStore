using HRPolicyAgent.AI.Kernel;
using HRPolicyAgent.AI.Prompts;
using HRPolicyAgent.Core.Interfaces;
using HRPolicyAgent.Shared.Constants;
using Microsoft.Extensions.Logging;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;

namespace HRPolicyAgent.AI.Services;

/// <summary>
/// Implements the HR Agent using Semantic Kernel + RAG.
///
/// Flow:
///   1. Receive employee question.
///   2. Search vector store for relevant HR policy chunks.
///   3. Build a grounded prompt (context + question).
///   4. Call Azure OpenAI via Semantic Kernel.
///   5. Return the answer.
/// </summary>
public class HrAgentService : IHrAgentService
{
    private readonly IVectorSearchService _vectorSearch;
    private readonly KernelFactory _kernelFactory;
    private readonly ILogger<HrAgentService> _logger;

    public HrAgentService(
        IVectorSearchService vectorSearch,
        KernelFactory kernelFactory,
        ILogger<HrAgentService> logger)
    {
        _vectorSearch = vectorSearch;
        _kernelFactory = kernelFactory;
        _logger = logger;
    }

    /// <inheritdoc/>
    public async Task<string> AskAsync(string question)
    {
        if (string.IsNullOrWhiteSpace(question))
            return "Please provide a valid question.";

        _logger.LogInformation("Processing question: {Question}", question);

        // Step 1 — Retrieve the most relevant policy chunks from the vector store
        var chunks = await _vectorSearch.SearchAsync(question, topK: AgentConstants.RagTopK);

        if (chunks.Count == 0)
        {
            _logger.LogWarning("No relevant chunks found for question: {Question}", question);
            return "I'm sorry, I couldn't find that information in the current HR policies. Please contact HR directly.";
        }

        // Step 2 — Build the grounded context block from retrieved chunks
        //           Each chunk is labelled with its source so the model can cite it
        var context = string.Join("\n\n", chunks.Select((c, i) =>
            $"[Source {i + 1}: {c.Title}, {c.Filepath}]\n{c.Content}"));

        _logger.LogInformation("Built context from {Count} chunk(s)", chunks.Count);

        // Step 3 — Compose the prompt using the RAG template
        var userMessage = HrPrompts.RagPromptTemplate
            .Replace("{{$context}}", context)
            .Replace("{{$question}}", question);

        // Step 4 — Build Semantic Kernel and construct the chat history
        var kernel = _kernelFactory.Create();
        var chatService = kernel.GetRequiredService<IChatCompletionService>();

        var chatHistory = new ChatHistory();
        chatHistory.AddSystemMessage(HrPrompts.SystemPrompt);
        chatHistory.AddUserMessage(userMessage);

        // Step 5 — Call Azure OpenAI and return the grounded answer
        var response = await chatService.GetChatMessageContentAsync(chatHistory);

        var answer = response.Content ?? "No response received from the AI model.";
        _logger.LogInformation("Answer generated successfully");

        return answer;
    }
}
