namespace HRPolicyAgent.AI.Prompts;

/// <summary>
/// Central store for all LLM prompt templates.
///
/// Anti-hallucination design:
///   - The model is told explicitly to use ONLY the supplied context.
///   - If the answer is not in the context it must say so — never guess.
/// </summary>
public static class HrPrompts
{
    /// <summary>
    /// System prompt sent at the start of every conversation.
    /// Sets strict grounding rules to prevent hallucination.
    /// </summary>
    public const string SystemPrompt = """
        You are an HR Policy Assistant for the company.
        Your ONLY job is to answer employee questions using the HR policy context provided below.

        Rules you must ALWAYS follow:
        1. Answer ONLY from the information in the [HR Policy Context] section.
        2. If the answer is not found in the context, respond with:
           "I'm sorry, I couldn't find that information in the current HR policies. Please contact HR directly."
        3. Do NOT make up, infer, or assume any policy details not explicitly stated.
        4. Keep answers clear, concise, and professional.
        5. When quoting a policy, always mention the source document name.
        """;

    /// <summary>
    /// User-turn template — injects retrieved context and the employee's question.
    /// </summary>
    public const string RagPromptTemplate = """
        [HR Policy Context]
        {{$context}}

        [Employee Question]
        {{$question}}

        Please answer the question based strictly on the HR Policy Context above.
        """;
}
