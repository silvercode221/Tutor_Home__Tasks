import { useState } from 'react';

const API_URL = 'http://localhost:5000/api';

function App() {
  // State management
  const [state, setState] = useState('start'); // start, taking, results
  const [attemptId, setAttemptId] = useState(null);
  const [questions, setQuestions] = useState([]);
  const [answers, setAnswers] = useState({});
  const [results, setResults] = useState(null);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState(null);

  // Start a new test
  const startTest = async () => {
    setLoading(true);
    setError(null);
    try {
      const response = await fetch(`${API_URL}/test/start`, {
        method: 'POST',
      });
      const data = await response.json();
      setAttemptId(data.attemptId);
      setQuestions(data.questions);
      setState('taking');
    } catch (err) {
      setError('Failed to start test. Make sure the backend is running.');
      console.error(err);
    } finally {
      setLoading(false);
    }
  };

  // Save user's answer for a question
  const handleAnswerChange = (questionNumber, answer) => {
    setAnswers(prev => ({
      ...prev,
      [questionNumber]: answer
    }));
  };

  // Submit all answers and get results
  const submitTest = async () => {
    setLoading(true);
    setError(null);
    try {
      const response = await fetch(`${API_URL}/test/${attemptId}/submit`, {
        method: 'POST',
        headers: {
          'Content-Type': 'application/json',
        },
        body: JSON.stringify({ answers }),
      });
      const data = await response.json();
      
      // Get detailed results
      const resultsResponse = await fetch(`${API_URL}/test/${attemptId}/results`);
      const resultsData = await resultsResponse.json();
      
      setResults(resultsData);
      setState('results');
    } catch (err) {
      setError('Failed to submit test. Please try again.');
      console.error(err);
    } finally {
      setLoading(false);
    }
  };

  // Reset to take a new test
  const restartTest = () => {
    setState('start');
    setAttemptId(null);
    setQuestions([]);
    setAnswers({});
    setResults(null);
    setError(null);
  };

  // Check if all questions have been answered
  const allQuestionsAnswered = questions.length > 0 && 
    questions.every(q => answers[q.questionNumber]);

  const answeredCount = Object.keys(answers).length;
  const progress = questions.length > 0 ? (answeredCount / questions.length) * 100 : 0;

  // Loading screen
  if (loading) {
    return (
      <div className="container">
        <div className="loading">Loading...</div>
      </div>
    );
  }

  // Start screen
  if (state === 'start') {
    return (
      <div className="container">
        <h1>Test Taking System</h1>
        <p className="subtitle">Complete this 10-question quiz and get a personalized study recommendation</p>
        {error && <div className="error">{error}</div>}
        <button onClick={startTest}>Start Test</button>
      </div>
    );
  }

  // Test taking screen
  if (state === 'taking') {
    return (
      <div className="container">
        <h1>Test in Progress</h1>
        <p className="subtitle">Answer all questions to see your results</p>
        
        <div className="progress">
          <div className="progress-bar" style={{ width: `${progress}%` }}></div>
        </div>
        <p style={{ marginBottom: '20px', color: '#666' }}>
          {answeredCount} of {questions.length} questions answered
        </p>

        {error && <div className="error">{error}</div>}
        
        {questions.map((question) => (
          <div key={question.questionNumber} className="question">
            <div className="question-text">
              {question.questionNumber}. {question.questionText}
            </div>
            <div className="choices">
              {Object.entries(question.choices).map(([key, value]) => (
                <div key={key} className="choice">
                  <input
                    type="radio"
                    id={`q${question.questionNumber}-${key}`}
                    name={`question-${question.questionNumber}`}
                    value={key}
                    checked={answers[question.questionNumber] === key}
                    onChange={() => handleAnswerChange(question.questionNumber, key)}
                  />
                  <label htmlFor={`q${question.questionNumber}-${key}`}>
                    <strong>{key}:</strong> {value}
                  </label>
                </div>
              ))}
            </div>
          </div>
        ))}
        
        <button 
          onClick={submitTest} 
          disabled={!allQuestionsAnswered}
        >
          Submit Test
        </button>
        {!allQuestionsAnswered && (
          <p style={{ marginTop: '10px', color: '#666' }}>
            Please answer all questions before submitting
          </p>
        )}
      </div>
    );
  }

  // Results screen
  if (state === 'results' && results) {
    const percentage = Math.round((results.score / results.totalQuestions) * 100);
    
    return (
      <div className="container">
        <h1>Test Results</h1>
        
        <div className="score">
          Score: {results.score} / {results.totalQuestions} ({percentage}%)
        </div>

        {results.recommendedConcept && (
          <div className="recommendation">
            <h3>📚 Recommended Study Topic</h3>
            <p>{results.recommendedConcept}</p>
            <p style={{ marginTop: '10px', fontSize: '0.9rem' }}>
              This concept appeared most frequently in questions you missed.
            </p>
          </div>
        )}

        {!results.recommendedConcept && (
          <div className="recommendation" style={{ background: '#d4edda', borderColor: '#28a745' }}>
            <h3>🎉 Perfect Score!</h3>
            <p style={{ color: '#155724' }}>
              Excellent work! You answered all questions correctly.
            </p>
          </div>
        )}

        <h2 style={{ marginTop: '30px' }}>Question Review</h2>
        {results.questionResults.map((qr) => (
          <div 
            key={qr.questionNumber} 
            className={`question-result ${qr.isCorrect ? 'correct' : 'incorrect'}`}
          >
            <div className="question-result-header">
              Question {qr.questionNumber}: {qr.isCorrect ? '✓ Correct' : '✗ Incorrect'}
            </div>
            <div className="question-result-details">
              <p><strong>Your answer:</strong> {qr.selectedAnswer}</p>
              {!qr.isCorrect && (
                <p><strong>Correct answer:</strong> {qr.correctAnswer}</p>
              )}
              <p><strong>Concepts tested:</strong> {qr.conceptsTested.join(', ')}</p>
            </div>
          </div>
        ))}

        <button onClick={restartTest} style={{ marginTop: '20px' }}>
          Take Another Test
        </button>
      </div>
    );
  }

  return null;
}

export default App;
