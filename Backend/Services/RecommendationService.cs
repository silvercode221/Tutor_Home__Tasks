using Backend.Models;

namespace Backend.Services;

public interface IRecommendationService
{
    string? GetRecommendation(List<UserAnswer> userAnswers, List<Question> allQuestions);
}

public class RecommendationService : IRecommendationService
{
    // Recommend the most frequently missed concept
    public string? GetRecommendation(List<UserAnswer> userAnswers, List<Question> allQuestions)
    {
        // Get only incorrect answers
        var incorrectAnswers = userAnswers.Where(a => !a.IsCorrect).ToList();
        
        if (!incorrectAnswers.Any())
        {
            return null; // All answers correct
        }

        // Count how often each concept appears in missed questions
        var conceptFrequency = new Dictionary<string, int>();
        
        foreach (var answer in incorrectAnswers)
        {
            var question = allQuestions.FirstOrDefault(q => q.QuestionNumber == answer.QuestionNumber);
            if (question != null)
            {
                foreach (var concept in question.ConceptsTested)
                {
                    if (!conceptFrequency.ContainsKey(concept))
                    {
                        conceptFrequency[concept] = 0;
                    }
                    conceptFrequency[concept]++;
                }
            }
        }

        // Return most frequent concept (alphabetically if tied)
        return conceptFrequency
            .OrderByDescending(kvp => kvp.Value)
            .ThenBy(kvp => kvp.Key)
            .FirstOrDefault()
            .Key;
    }
}
