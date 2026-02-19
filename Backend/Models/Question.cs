using System.Text.Json.Serialization;

namespace Backend.Models;

public class Question
{
    [JsonPropertyName("question_number")]
    public int QuestionNumber { get; set; }
    
    [JsonPropertyName("question_text")]
    public string QuestionText { get; set; } = string.Empty;
    
    [JsonPropertyName("choices")]
    public Dictionary<string, string> Choices { get; set; } = new();
    
    [JsonPropertyName("correct_answer")]
    public string CorrectAnswer { get; set; } = string.Empty;
    
    [JsonPropertyName("concepts_tested")]
    public List<string> ConceptsTested { get; set; } = new();
}

public class QuestionsData
{
    [JsonPropertyName("questions")]
    public List<Question> Questions { get; set; } = new();
}
