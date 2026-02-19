using Microsoft.AspNetCore.Mvc;
using Backend.Models;
using Backend.Services;

namespace Backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TestController : ControllerBase
{
    private readonly ITestService _testService;

    public TestController(ITestService testService)
    {
        _testService = testService;
    }

    // Start a new test and return questions
    [HttpPost("start")]
    public async Task<ActionResult<StartTestResponse>> StartTest()
    {
        var response = await _testService.StartTestAsync();
        return Ok(response);
    }

    // Submit answers and get score
    [HttpPost("{attemptId}/submit")]
    public async Task<ActionResult<SubmitTestResponse>> SubmitTest(int attemptId, [FromBody] SubmitTestRequest request)
    {
        try
        {
            var response = await _testService.SubmitTestAsync(attemptId, request);
            return Ok(response);
        }
        catch (ArgumentException ex)
        {
            return NotFound(ex.Message);
        }
    }

    // Get detailed results for a test
    [HttpGet("{attemptId}/results")]
    public async Task<ActionResult<TestResultResponse>> GetResults(int attemptId)
    {
        var response = await _testService.GetTestResultAsync(attemptId);
        if (response == null)
        {
            return NotFound("Test attempt not found");
        }
        return Ok(response);
    }

    // Get all questions (for testing)
    [HttpGet("questions")]
    public ActionResult<List<Question>> GetQuestions()
    {
        var questions = _testService.LoadQuestions();
        return Ok(questions);
    }
}
