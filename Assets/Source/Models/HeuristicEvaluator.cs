namespace DIGA7009A.Models
{
  public class HeuristicEvaluator
  {
    private const int WinScore = 100000;
    private const int ThreeScore = 100;
    private const int TwoScore = 10;
    private const int OneScore = 1;
    private const int CenterBonus = 6;

    //----------------------------------------------------------------------------------------------------------------------

    public int Evaluate( ConnectFourBoard board, int maximizingPlayer, int depth )
    {
      int opponent = ConnectFourBoard.GetOpponent( maximizingPlayer );

      if( board.CheckWin( maximizingPlayer ) )
      {
        return WinScore + depth;
      }
      if( board.CheckWin( opponent ) )
      {
        return -(WinScore + depth);
      }
      if( board.IsBoardFull() )
      {
        return 0;
      }

      int score = 0;
      score += EvaluateCenterControl( board, maximizingPlayer );
      score += EvaluateWindows( board, maximizingPlayer, opponent );
      return score;
    }

    //----------------------------------------------------------------------------------------------------------------------

    private int EvaluateCenterControl( ConnectFourBoard board, int player )
    {
      int score = 0;
      int centerColumn = ConnectFourBoard.Columns / 2;
      for( int row = 0; row < ConnectFourBoard.Rows; row++ )
      {
        if( board.GetCell( row, centerColumn ) == player )
        {
          score += CenterBonus;
        }
      }
      return score;
    }

    //----------------------------------------------------------------------------------------------------------------------

    private int EvaluateWindows( ConnectFourBoard board, int player, int opponent )
    {
      int score = 0;

      for( int row = 0; row < ConnectFourBoard.Rows; row++ )
      {
        for( int column = 0; column <= ConnectFourBoard.Columns - ConnectFourBoard.ConnectTarget; column++ )
        {
          score += EvaluateSingleWindow( board, row, column, 0, 1, player, opponent );
        }
      }

      for( int row = 0; row <= ConnectFourBoard.Rows - ConnectFourBoard.ConnectTarget; row++ )
      {
        for( int column = 0; column < ConnectFourBoard.Columns; column++ )
        {
          score += EvaluateSingleWindow( board, row, column, 1, 0, player, opponent );
        }
      }

      for( int row = 0; row <= ConnectFourBoard.Rows - ConnectFourBoard.ConnectTarget; row++ )
      {
        for( int column = 0; column <= ConnectFourBoard.Columns - ConnectFourBoard.ConnectTarget; column++ )
        {
          score += EvaluateSingleWindow( board, row, column, 1, 1, player, opponent );
        }
      }

      for( int row = ConnectFourBoard.ConnectTarget - 1; row < ConnectFourBoard.Rows; row++ )
      {
        for( int column = 0; column <= ConnectFourBoard.Columns - ConnectFourBoard.ConnectTarget; column++ )
        {
          score += EvaluateSingleWindow( board, row, column, -1, 1, player, opponent );
        }
      }

      return score;
    }

    //----------------------------------------------------------------------------------------------------------------------

    private int EvaluateSingleWindow( ConnectFourBoard board, int startRow, int startColumn,
                                      int deltaRow, int deltaColumn, int player, int opponent )
    {
      int playerCount = 0;
      int opponentCount = 0;
      int emptyCount = 0;

      for( int index = 0; index < ConnectFourBoard.ConnectTarget; index++ )
      {
        int cell = board.GetCell( startRow + index * deltaRow, startColumn + index * deltaColumn );
        if( cell == player )
        {
          playerCount++;
        }
        else if( cell == opponent )
        {
          opponentCount++;
        }
        else
        {
          emptyCount++;
        }
      }

      return ScoreWindow( playerCount, opponentCount, emptyCount );
    }

    //----------------------------------------------------------------------------------------------------------------------

    private int ScoreWindow( int playerCount, int opponentCount, int emptyCount )
    {
      if( playerCount > 0 && opponentCount > 0 )
      {
        return 0;
      }

      if( playerCount == 3 && emptyCount == 1 )
      {
        return ThreeScore;
      }
      if( playerCount == 2 && emptyCount == 2 )
      {
        return TwoScore;
      }
      if( playerCount == 1 && emptyCount == 3 )
      {
        return OneScore;
      }
      if( opponentCount == 3 && emptyCount == 1 )
      {
        return -ThreeScore;
      }
      if( opponentCount == 2 && emptyCount == 2 )
      {
        return -TwoScore;
      }

      return 0;
    }

    //----------------------------------------------------------------------------------------------------------------------
  }
}
