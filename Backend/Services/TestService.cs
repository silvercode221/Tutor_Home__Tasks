using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Backend.Data;
using Backend.Models;

namespace Backend.Services;

public interface ITestService
{
    Task<StartTestResponse> StartTestAsync();
    Task<SubmitTestResponse> SubmitTestAsync(int attemptId, SubmitTestRequest request);
    Task<TestResultResponse?> GetTestResultAsync(int attemptId);
    List<Question> LoadQuestions();
}

public class TestService : ITestService
{
    private readonly TutorDbContext _context;
    private readonly IRecommendationService _recommendationService;
    private readonly List<Question> _questions;

    public TestService(TutorDbContext context, IRecommendationService recommendationService)
    {
        _context = context;
        _recommendationService = recommendationService;
        _questions = LoadQuestions();
    }

    public List<Question> LoadQuestions()
    {
        // Find questions JSON file in Backend folder or parent directory
        var possiblePaths = new[]
        {
            Path.Combine(Directory.GetCurrentDirectory(), "Engineering Manager Take-Home Assignment - Questions.json"),
            Path.Combine(Directory.GetCurrentDirectory(), "..", "Engineering Manager Take-Home Assignment - Questions.json")
        };
        
        string? jsonPath = null;
        foreach (var path in possiblePaths)
        {
            if (File.Exists(path))
            {
                jsonPath = path;
                break;
            }
        }
        
        if (jsonPath == null)
        {
            throw new FileNotFoundException("Could not find questions JSON file. Please ensure 'Engineering Manager Take-Home Assignment - Questions.json' is in the Backend folder or parent directory.");
        }
        
        var jsonContent = File.ReadAllText(jsonPath);
        var questionsData = JsonSerializer.Deserialize<QuestionsData>(jsonContent, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });
        return questionsData?.Questions ?? new List<Question>();
    }

    // Create a new test attempt
    public async Task<StartTestResponse> StartTestAsync()
    {
        var attempt = new TestAttempt
        {
            StartedAt = DateTime.UtcNow
        };

        _context.TestAttempts.Add(attempt);
        await _context.SaveChangesAsync();

        var questionDtos = _questions.Select(q => new QuestionDto
        {
            QuestionNumber = q.QuestionNumber,
            QuestionText = q.QuestionText,
            Choices = q.Choices
        }).ToList();

        return new StartTestResponse
        {
            AttemptId = attempt.Id,
            Questions = questionDtos
        };
    }

    // Submit answers and calculate score
    public async Task<SubmitTestResponse> SubmitTestAsync(int attemptId, SubmitTestRequest request)
    {
        var attempt = await _context.TestAttempts.FindAsync(attemptId);
        if (attempt == null)
        {
            throw new ArgumentException("Test attempt not found");
        }

        var userAnswers = new List<UserAnswer>();
        var incorrectQuestions = new List<int>();
        var score = 0;

        foreach (var question in _questions)
        {
            if (request.Answers.TryGetValue(question.QuestionNumber, out var selectedAnswer))
            {
                var isCorrect = selectedAnswer == question.CorrectAnswer;
                if (isCorrect) score++;
                else incorrectQuestions.Add(question.QuestionNumber);

                var conceptsMissed = isCorrect ? new List<string>() : question.ConceptsTested;

                var userAnswer = new UserAnswer
                {
                    AttemptId = attemptId,
                    QuestionNumber = question.QuestionNumber,
                    SelectedAnswer = selectedAnswer,
                    IsCorrect = isCorrect,
                    ConceptsMissed = JsonSerializer.Serialize(conceptsMissed)
                };

                userAnswers.Add(userAnswer);
            }
        }

        attempt.CompletedAt = DateTime.UtcNow;
        attempt.Score = score;

        _context.UserAnswers.AddRange(userAnswers);
        await _context.SaveChangesAsync();

        var recommendation = _recommendationService.GetRecommendation(userAnswers, _questions);

        return new SubmitTestResponse
        {
            Score = score,
            TotalQuestions = _questions.Count,
            IncorrectQuestions = incorrectQuestions,
            RecommendedConcept = recommendation
        };
    }

    // Get detailed results for a test attempt
    public async Task<TestResultResponse?> GetTestResultAsync(int attemptId)
    {
        var attempt = await _context.TestAttempts
            .Include(t => t.UserAnswers)
            .FirstOrDefaultAsync(t => t.Id == attemptId);

        if (attempt == null)
        {
            return null;
        }

        var questionResults = new List<QuestionResultDto>();

        foreach (var question in _questions)
        {
            var userAnswer = attempt.UserAnswers.FirstOrDefault(a => a.QuestionNumber == question.QuestionNumber);
            if (userAnswer != null)
            {
                questionResults.Add(new QuestionResultDto
                {
                    QuestionNumber = question.QuestionNumber,
                    QuestionText = question.QuestionText,
                    SelectedAnswer = userAnswer.SelectedAnswer,
                    CorrectAnswer = question.CorrectAnswer,
                    IsCorrect = userAnswer.IsCorrect,
                    ConceptsTested = question.ConceptsTested
                });
            }
        }

        var recommendation = _recommendationService.GetRecommendation(attempt.UserAnswers, _questions);

        return new TestResultResponse
        {
            AttemptId = attempt.Id,
            StartedAt = attempt.StartedAt,
            CompletedAt = attempt.CompletedAt,
            Score = attempt.Score ?? 0,
            TotalQuestions = _questions.Count,
            QuestionResults = questionResults,
            RecommendedConcept = recommendation
        };
    }
}
