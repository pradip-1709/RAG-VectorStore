namespace HRPolicyAgent.AI.Services;

/// <summary>
/// <see cref="IEmbeddingService"/> implementation backed by Azure OpenAI.
/// Uses the <c>text-embedding-ada-002</c> deployment (or any model configured
/// under <c>AzureOpenAI:EmbeddingDeployment</c> in appsettings.json).
/// </summary>
public sealed class AzureOpenAIEmbeddingService : IEmbeddingService
{
    private readonly EmbeddingClient _client;
    private readonly ILogger<AzureOpenAIEmbeddingService> _logger;

    public AzureOpenAIEmbeddingService(
        IOptions<AzureOpenAIOptions> options,
        ILogger<AzureOpenAIEmbeddingService> logger)
    {
        _logger = logger;
        var cfg = options.Value;

        var azureClient = new AzureOpenAIClient(
            new Uri(cfg.Endpoint),
            new AzureKeyCredential(cfg.ApiKey));

        _client = azureClient.GetEmbeddingClient(cfg.EmbeddingDeployment);
    }

    /// <inheritdoc/>
    public async Task<float[]> GetEmbeddingAsync(string text)
    {
        _logger.LogDebug("Generating Azure OpenAI embedding for {Chars} chars", text.Length);

        var result = await _client.GenerateEmbeddingAsync(text);
        return result.Value.ToFloats().ToArray();
    }

    /// <inheritdoc/>
    public async Task<float[][]> GetEmbeddingsAsync(IEnumerable<string> texts)
    {
        var textList = texts.ToList();
        _logger.LogDebug("Generating Azure OpenAI embeddings for {Count} texts", textList.Count);

        var result = await _client.GenerateEmbeddingsAsync(textList);
        return result.Value.Select(e => e.ToFloats().ToArray()).ToArray();
    }
}
