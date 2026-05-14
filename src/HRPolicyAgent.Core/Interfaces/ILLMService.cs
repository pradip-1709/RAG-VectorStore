namespace HRPolicyAgent.Core.Interfaces;

/// <summary>
/// Abstraction over any LLM backend (local GGUF via LLamaSharp, Azure OpenAI, etc.).
/// Consumers receive a plain text response and are unaware of which backend is used.
/// </summary>
public interface ILLMService
{
    /// <summary>
    /// Sends <paramref name="prompt"/> to the underlying LLM and returns the generated text.
    /// </summary>
    Task<string> GetResponseAsync(string prompt);
}
