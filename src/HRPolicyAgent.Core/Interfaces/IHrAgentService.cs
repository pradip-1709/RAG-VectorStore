namespace HRPolicyAgent.Core.Interfaces;

/// <summary>
/// The HR Agent service that answers employee questions using RAG.
/// </summary>
public interface IHrAgentService
{
    /// <summary>
    /// Processes a user question and returns a grounded answer based on HR policies.
    /// </summary>
    /// <param name="question">The employee's question.</param>
    /// <returns>An answer grounded in retrieved HR policy documents.</returns>
    Task<string> AskAsync(string question);
}
