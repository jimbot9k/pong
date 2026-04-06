using Pong.entities;

namespace Pong.managers;

public class ScoreManager()
{
    private int _playerScore = 0;
    private int _aiScore = 0;
    
    private const int WinningScore = 5;

    public void IncrementPlayerScore()
    {
        _playerScore++;
        System.Console.WriteLine($"Player Score: {_playerScore}");
    }
    
    public void IncrementAiScore()
    {
        _aiScore++;
        System.Console.WriteLine($"AI Score: {_aiScore}");
    }

    public void Reset()
    {
        _playerScore = 0;
        _aiScore = 0;
    }

    public int GetPlayerScore()
    {
        return _playerScore;
    }

    public int GetAiScore()
    {
        return _aiScore;
    }
}