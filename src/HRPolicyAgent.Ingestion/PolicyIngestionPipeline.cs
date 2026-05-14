using HRPolicyAgent.Ingestion.Chunking;
using HRPolicyAgent.Ingestion.Embeddings;
using HRPolicyAgent.Ingestion.Storage;
using Microsoft.Extensions.Logging;
using UglyToad.PdfPig;

namespace HRPolicyAgent.Ingestion;

/// <summary>
/// Orchestrates the full HR policy ingestion pipeline:
///
///   Load PDF → Chunk text → Generate embeddings → Upload to Azure AI Search
///
/// Usage:
///   1. Call <see cref="IngestAsync"/> for each policy file.
///   2. The index is ready to serve semantic queries.
/// </summary>
public class PolicyIngestionPipeline
{
    private readonly TextChunker _chunker;
    private readonly EmbeddingGenerator _embeddingGenerator;
    private readonly SearchIndexUploader _uploader;
    private readonly ILogger<PolicyIngestionPipeline> _logger;

    public PolicyIngestionPipeline(
        TextChunker chunker,
        EmbeddingGenerator embeddingGenerator,
        SearchIndexUploader uploader,
        ILogger<PolicyIngestionPipeline> logger)
    {
        _chunker = chunker;
        _embeddingGenerator = embeddingGenerator;
        _uploader = uploader;
        _logger = logger;
    }

    /// <summary>
    /// Ingests a single HR policy PDF document into Azure AI Search.
    /// </summary>
    /// <param name="filePath">Absolute or relative path to the PDF file.</param>
    public async Task IngestAsync(string filePath)
    {
        var fileName = Path.GetFileName(filePath);
        _logger.LogInformation("Starting ingestion for: {File}", fileName);

        // Step 1 — Load PDF pages directly via PdfPig
        var pages = LoadPdfPages(filePath);
        _logger.LogInformation("Loaded {PageCount} page(s) from {File}", pages.Count, fileName);

        // Step 2 — Chunk each page into overlapping text windows
        var allChunks = pages
            .SelectMany(page => _chunker.Chunk(page.Value, fileName, page.Key))
            .ToList();

        _logger.LogInformation("Created {ChunkCount} chunk(s)", allChunks.Count);

        // Step 3 — Generate embeddings via Azure OpenAI
        await _embeddingGenerator.GenerateAsync(allChunks);
        _logger.LogInformation("Embeddings generated for {ChunkCount} chunk(s)", allChunks.Count);

        // Step 4 — Upload chunks + embeddings to Azure AI Search
        await _uploader.UploadAsync(allChunks);
        _logger.LogInformation("Ingestion complete for: {File}", fileName);
    }

    /// <summary>
    /// Ingests all PDF documents in the given folder.
    /// </summary>
    /// <param name="folderPath">Path to the folder containing policy PDF files.</param>
    /// <param name="searchPattern">File glob pattern, default is *.pdf</param>
    public async Task IngestFolderAsync(string folderPath, string searchPattern = "*.pdf")
    {
        var files = Directory.GetFiles(folderPath, searchPattern);
        _logger.LogInformation("Found {Count} file(s) in {Folder}", files.Length, folderPath);

        foreach (var file in files)
            await IngestAsync(file);
    }

    private static IReadOnlyDictionary<int, string> LoadPdfPages(string filePath)
    {
        if (!File.Exists(filePath))
            throw new FileNotFoundException($"PDF not found: {filePath}");

        using var document = PdfDocument.Open(filePath);
        var pages = new Dictionary<int, string>();

        foreach (var page in document.GetPages())
        {
            var text = string.Join(" ", page.GetWords().Select(w => w.Text));
            if (!string.IsNullOrWhiteSpace(text))
                pages[page.Number] = text;
        }

        return pages;
    }
}
