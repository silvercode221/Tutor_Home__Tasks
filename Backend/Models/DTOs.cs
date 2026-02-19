namespace Backend.Models;

public class StartTestResponse
{
    public int AttemptId { get; set; }
    public List<QuestionDto> Questions { get; set; } = new();
}

public class QuestionDto
{
    public int QuestionNumber { get; set; }
    public string QuestionText { get; set; } = string.Empty;
    public Dictionary<string, string> Choices { get; set; } = new();
}

public class SubmitTestRequest
{
    public Dictionary<int, string> Answers { get; set; } = new();
}

public class SubmitTestResponse
{
    public int Score { get; set; }
    public int TotalQuestions { get; set; }
    public List<int> IncorrectQuestions { get; set; } = new();
    public string? RecommendedConcept { get; set; }
}

public class TestResultResponse
{
    public int AttemptId { get; set; }
    public DateTime StartedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    public int Score { get; set; }
    public int TotalQuestions { get; set; }
    public List<QuestionResultDto> QuestionResults { get; set; } = new();
    public string? RecommendedConcept { get; set; }
}

public class QuestionResultDto
{
    public int QuestionNumber { get; set; }
    public string QuestionText { get; set; } = string.Empty;
    public string SelectedAnswer { get; set; } = string.Empty;
    public string CorrectAnswer { get; set; } = string.Empty;
    public bool IsCorrect { get; set; }
    public List<string> ConceptsTested { get; set; } = new();
}
