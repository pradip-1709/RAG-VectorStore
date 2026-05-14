namespace HRPolicyAgent.Core.Interfaces;

/// <summary>
/// Abstraction over any embedding backend (Ollama local, Azure OpenAI, etc.).
/// Swap implementations without touching calling code.
/// </summary>
public interface IEmbeddingService
{
    /// <summary>
    /// Generates an embedding vector for the given <paramref name="text"/>.
    /// </summary>
    Task<float[]> GetEmbeddingAsync(string text);

    /// <summary>
    /// Generates embedding vectors for a batch of texts.
    /// </summary>
    Task<float[][]> GetEmbeddingsAsync(IEnumerable<string> texts);
}
