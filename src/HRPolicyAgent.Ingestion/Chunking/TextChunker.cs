using HRPolicyAgent.Core.Entities;
using HRPolicyAgent.Shared.Constants;

namespace HRPolicyAgent.Ingestion.Chunking;

/// <summary>
/// Splits long page text into overlapping chunks of roughly 400 words.
///
/// Strategy:
///  - Split text into words.
///  - Slide a window of <ChunkSize> words forward by <StepSize> words.
///  - The overlap = ChunkSize - StepSize keeps context across chunk boundaries.
/// </summary>
public class TextChunker
{
    // Target chunk size in words (~400 words ≈ 500 tokens)
    private const int ChunkSize = AgentConstants.ChunkSize;

    // Slide forward by 350 words → 50-word overlap between consecutive chunks
    private const int StepSize = AgentConstants.ChunkStepSize;

    /// <summary>
    /// Splits the given text into overlapping word-window chunks.
    /// </summary>
    /// <param name="text">Full page or section text.</param>
    /// <param name="sourceDocument">Name of the originating file.</param>
    /// <param name="pageNumber">Page number within the source document.</param>
    /// <returns>List of <see cref="HrPolicyChunk"/> objects ready for embedding.</returns>
    public IReadOnlyList<HrPolicyChunk> Chunk(string text, string sourceDocument, int pageNumber)
    {
        if (string.IsNullOrWhiteSpace(text))
            return [];

        // Tokenise by whitespace (word-level approximation of token count)
        var words = text.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        var chunks = new List<HrPolicyChunk>();

        for (int start = 0; start < words.Length; start += StepSize)
        {
            // Take up to ChunkSize words from the current position
            var window = words.Skip(start).Take(ChunkSize).ToArray();
            var content = string.Join(' ', window);

            chunks.Add(new HrPolicyChunk
            {
                ChunkId = Guid.NewGuid().ToString(),
                ParentId = sourceDocument,
                Content = content,
                Title = Path.GetFileNameWithoutExtension(sourceDocument),
                Filepath = sourceDocument
            });

            // Stop if this window already reached the end of the text
            if (start + ChunkSize >= words.Length)
                break;
        }

        return chunks;
    }
}
