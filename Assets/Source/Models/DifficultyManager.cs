using System.Collections.Generic;

namespace DIGA7009A.Models
{
  public struct GameRecord
  {
    public int gameNumber;
    public int difficulty;
    public int winner;
    public int totalMoves;
  }

  public class DifficultyManager
  {
    private const int MinDifficulty = 1;
    private const int MaxDifficulty = 5;
    private const int StreakThreshold = 2;

    private static readonly int[] depthByDifficulty = { 0, 1, 2, 4, 6, 8 };
    private static readonly float[] mistakeByDifficulty = { 0.0f, 0.50f, 0.30f, 0.15f, 0.05f, 0.0f };

    private int currentDifficulty;
    private int winStreak;
    private List<GameRecord> gameHistory;

    public int CurrentDifficulty
    {
      get
      {
        return currentDifficulty;
      }
    }

    public int SearchDepth
    {
      get
      {
        return depthByDifficulty[currentDifficulty];
      }
    }

    public float MistakeChance
    {
      get
      {
        return mistakeByDifficulty[currentDifficulty];
      }
    }

    public List<GameRecord> GameHistory
    {
      get
      {
        return gameHistory;
      }
    }

    public int TotalGames
    {
      get
      {
        return gameHistory.Count;
      }
    }

    //----------------------------------------------------------------------------------------------------------------------

    public DifficultyManager( int startingDifficulty )
    {
      if( startingDifficulty < MinDifficulty )
      {
        currentDifficulty = MinDifficulty;
      }
      else if( startingDifficulty > MaxDifficulty )
      {
        currentDifficulty = MaxDifficulty;
      }
      else
      {
        currentDifficulty = startingDifficulty;
      }

      winStreak = 0;
      gameHistory = new List<GameRecord>();
    }

    //----------------------------------------------------------------------------------------------------------------------

    public void RecordResult( int winner, int totalMoves )
    {
      GameRecord record = new GameRecord();
      record.gameNumber = gameHistory.Count + 1;
      record.difficulty = currentDifficulty;
      record.winner = winner;
      record.totalMoves = totalMoves;
      gameHistory.Add( record );

      if( winner == ConnectFourBoard.Player1 )
      {
        if( winStreak < 0 )
        {
          winStreak = 1;
        }
        else
        {
          winStreak++;
        }
      }
      else if( winner == ConnectFourBoard.Player2 )
      {
        if( winStreak > 0 )
        {
          winStreak = -1;
        }
        else
        {
          winStreak--;
        }
      }

      AdjustDifficulty();
    }

    //----------------------------------------------------------------------------------------------------------------------

    private void AdjustDifficulty()
    {
      if( winStreak >= StreakThreshold )
      {
        if( currentDifficulty < MaxDifficulty )
        {
          currentDifficulty++;
        }
        winStreak = 0;
      }
      else if( winStreak <= -StreakThreshold )
      {
        if( currentDifficulty > MinDifficulty )
        {
          currentDifficulty--;
        }
        winStreak = 0;
      }
    }

    //----------------------------------------------------------------------------------------------------------------------

    public void Reset()
    {
      currentDifficulty = 3;
      winStreak = 0;
      gameHistory.Clear();
    }

    //----------------------------------------------------------------------------------------------------------------------
  }
}
