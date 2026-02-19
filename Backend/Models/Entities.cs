using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Backend.Models;

public class TestAttempt
{
    [Key]
    public int Id { get; set; }
    
    public DateTime StartedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    public int? Score { get; set; }
    
    // Navigation property
    public List<UserAnswer> UserAnswers { get; set; } = new();
}

public class UserAnswer
{
    [Key]
    public int Id { get; set; }
    
    public int AttemptId { get; set; }
    public int QuestionNumber { get; set; }
    public string SelectedAnswer { get; set; } = string.Empty;
    public bool IsCorrect { get; set; }
    public string ConceptsMissed { get; set; } = string.Empty; // JSON array
    
    // Navigation property
    [ForeignKey("AttemptId")]
    public TestAttempt? TestAttempt { get; set; }
}
