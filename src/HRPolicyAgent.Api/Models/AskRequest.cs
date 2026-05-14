namespace HRPolicyAgent.Api.Models;

/// <summary>
/// Payload sent by the client to the /api/hr/ask endpoint.
/// </summary>
public class AskRequest
{
    /// <summary>
    /// The employee's question about HR policy.
    /// Example: "How many days of annual leave am I entitled to?"
    /// </summary>
    public string Question { get; set; } = string.Empty;
}
