using System.Collections.Generic;

namespace DIGA7009A.Models
{
  public class ConnectFourBoard
  {
    public const int Rows = 6;
    public const int Columns = 7;
    public const int Empty = 0;
    public const int Player1 = 1;
    public const int Player2 = 2;
    public const int ConnectTarget = 4;

    private int[,] grid;
    private int currentPlayer;
    private int moveCount;

    public int CurrentPlayer
    {
      get
      {
        return currentPlayer;
      }
    }

    public int MoveCount
    {
      get
      {
        return moveCount;
      }
    }

    public int LastMovedPlayer
    {
      get
      {
        if( currentPlayer == Player1 )
        {
          return Player2;
        }
        return Player1;
      }
    }

    //----------------------------------------------------------------------------------------------------------------------

    public ConnectFourBoard()
    {
      grid = new int[Rows, Columns];
      currentPlayer = Player1;
      moveCount = 0;
    }

    //----------------------------------------------------------------------------------------------------------------------

    public int GetCell( int row, int column )
    {
      return grid[row, column];
    }

    //----------------------------------------------------------------------------------------------------------------------

    public bool IsColumnFull( int column )
    {
      return grid[Rows - 1, column] != Empty;
    }

    //----------------------------------------------------------------------------------------------------------------------

    public List<int> GetLegalMoves()
    {
      List<int> moves = new List<int>();
      for( int column = 0; column < Columns; column++ )
      {
        if( !IsColumnFull( column ) )
        {
          moves.Add( column );
        }
      }
      return moves;
    }

    //----------------------------------------------------------------------------------------------------------------------

    public int DropPiece( int column )
    {
      for( int row = 0; row < Rows; row++ )
      {
        if( grid[row, column] == Empty )
        {
          grid[row, column] = currentPlayer;
          moveCount++;
          SwitchPlayer();
          return row;
        }
      }
      return -1;
    }

    //----------------------------------------------------------------------------------------------------------------------

    public void UndoMove( int column, int row )
    {
      grid[row, column] = Empty;
      moveCount--;
      SwitchPlayer();
    }

    //----------------------------------------------------------------------------------------------------------------------

    private void SwitchPlayer()
    {
      if( currentPlayer == Player1 )
      {
        currentPlayer = Player2;
      }
      else
      {
        currentPlayer = Player1;
      }
    }

    //----------------------------------------------------------------------------------------------------------------------

    public bool CheckWin( int player )
    {
      for( int row = 0; row < Rows; row++ )
      {
        for( int column = 0; column <= Columns - ConnectTarget; column++ )
        {
          if( grid[row, column] == player &&
              grid[row, column + 1] == player &&
              grid[row, column + 2] == player &&
              grid[row, column + 3] == player )
          {
            return true;
          }
        }
      }

      for( int row = 0; row <= Rows - ConnectTarget; row++ )
      {
        for( int column = 0; column < Columns; column++ )
        {
          if( grid[row, column] == player &&
              grid[row + 1, column] == player &&
              grid[row + 2, column] == player &&
              grid[row + 3, column] == player )
          {
            return true;
          }
        }
      }

      for( int row = 0; row <= Rows - ConnectTarget; row++ )
      {
        for( int column = 0; column <= Columns - ConnectTarget; column++ )
        {
          if( grid[row, column] == player &&
              grid[row + 1, column + 1] == player &&
              grid[row + 2, column + 2] == player &&
              grid[row + 3, column + 3] == player )
          {
            return true;
          }
        }
      }

      for( int row = ConnectTarget - 1; row < Rows; row++ )
      {
        for( int column = 0; column <= Columns - ConnectTarget; column++ )
        {
          if( grid[row, column] == player &&
              grid[row - 1, column + 1] == player &&
              grid[row - 2, column + 2] == player &&
              grid[row - 3, column + 3] == player )
          {
            return true;
          }
        }
      }

      return false;
    }

    //----------------------------------------------------------------------------------------------------------------------

    public bool CheckWinAtPosition( int row, int column )
    {
      int player = grid[row, column];
      if( player == Empty )
      {
        return false;
      }

      if( CountDirection( row, column, 0, 1, player ) + CountDirection( row, column, 0, -1, player ) + 1 >= ConnectTarget )
      {
        return true;
      }
      if( CountDirection( row, column, 1, 0, player ) + CountDirection( row, column, -1, 0, player ) + 1 >= ConnectTarget )
      {
        return true;
      }
      if( CountDirection( row, column, 1, 1, player ) + CountDirection( row, column, -1, -1, player ) + 1 >= ConnectTarget )
      {
        return true;
      }
      if( CountDirection( row, column, 1, -1, player ) + CountDirection( row, column, -1, 1, player ) + 1 >= ConnectTarget )
      {
        return true;
      }

      return false;
    }

    //----------------------------------------------------------------------------------------------------------------------

    private int CountDirection( int row, int column, int deltaRow, int deltaColumn, int player )
    {
      int count = 0;
      int currentRow = row + deltaRow;
      int currentColumn = column + deltaColumn;
      while( currentRow >= 0 && currentRow < Rows && currentColumn >= 0 && currentColumn < Columns && grid[currentRow, currentColumn] == player )
      {
        count++;
        currentRow += deltaRow;
        currentColumn += deltaColumn;
      }
      return count;
    }

    //----------------------------------------------------------------------------------------------------------------------

    public bool IsBoardFull()
    {
      return moveCount >= Rows * Columns;
    }

    //----------------------------------------------------------------------------------------------------------------------

    public bool IsTerminal()
    {
      return CheckWin( Player1 ) || CheckWin( Player2 ) || IsBoardFull();
    }

    //----------------------------------------------------------------------------------------------------------------------

    public static int GetOpponent( int player )
    {
      if( player == Player1 )
      {
        return Player2;
      }
      return Player1;
    }

    //----------------------------------------------------------------------------------------------------------------------

    public ConnectFourBoard Clone()
    {
      ConnectFourBoard clone = new ConnectFourBoard();
      clone.currentPlayer = currentPlayer;
      clone.moveCount = moveCount;
      for( int row = 0; row < Rows; row++ )
      {
        for( int column = 0; column < Columns; column++ )
        {
          clone.grid[row, column] = grid[row, column];
        }
      }
      return clone;
    }

    //----------------------------------------------------------------------------------------------------------------------

    public void Reset()
    {
      for( int row = 0; row < Rows; row++ )
      {
        for( int column = 0; column < Columns; column++ )
        {
          grid[row, column] = Empty;
        }
      }
      currentPlayer = Player1;
      moveCount = 0;
    }

    //----------------------------------------------------------------------------------------------------------------------
  }
}
