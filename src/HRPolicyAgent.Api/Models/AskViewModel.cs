using System.ComponentModel.DataAnnotations;

namespace HRPolicyAgent.Api.Models;

public class AskViewModel
{
    [Required(ErrorMessage = "Please enter a question.")]
    [Display(Name = "Your Question")]
    public string Question { get; set; } = string.Empty;

    public string? Answer { get; set; }

    public DateTime? GeneratedAt { get; set; }
}
