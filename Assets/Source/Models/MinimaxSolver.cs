using System.Collections.Generic;
using System.Diagnostics;

namespace DIGA7009A.Models
{
  public class MinimaxSolver
  {
    private static readonly int[] preferredColumnOrder = { 3, 2, 4, 1, 5, 0, 6 };

    private HeuristicEvaluator evaluator;
    private int nodesExplored;
    private long elapsedMilliseconds;
    private int maximizingPlayer;
    private System.Random random;

    public int NodesExplored
    {
      get
      {
        return nodesExplored;
      }
    }

    public long ElapsedMilliseconds
    {
      get
      {
        return elapsedMilliseconds;
      }
    }

    //----------------------------------------------------------------------------------------------------------------------

    public MinimaxSolver()
    {
      evaluator = new HeuristicEvaluator();
      random = new System.Random();
    }

    //----------------------------------------------------------------------------------------------------------------------

    public int FindBestMove( ConnectFourBoard board, int depth, bool useAlphaBeta )
    {
      nodesExplored = 0;
      maximizingPlayer = board.CurrentPlayer;

      Stopwatch stopwatch = new Stopwatch();
      stopwatch.Start();

      List<int> legalMoves = GetOrderedLegalMoves( board );
      int bestMove = legalMoves[0];
      int bestScore = int.MinValue;

      for( int index = 0; index < legalMoves.Count; index++ )
      {
        int column = legalMoves[index];
        int row = board.DropPiece( column );

        int score;
        if( useAlphaBeta )
        {
          score = MinimaxAlphaBeta( board, depth - 1, int.MinValue + 1, int.MaxValue - 1, false );
        }
        else
        {
          score = Minimax( board, depth - 1, false );
        }

        board.UndoMove( column, row );

        if( score > bestScore )
        {
          bestScore = score;
          bestMove = column;
        }
      }

      stopwatch.Stop();
      elapsedMilliseconds = stopwatch.ElapsedMilliseconds;

      return bestMove;
    }

    //----------------------------------------------------------------------------------------------------------------------

    public int FindBestMoveWithDifficulty( ConnectFourBoard board, int depth, float mistakeChance )
    {
      if( (float)random.NextDouble() < mistakeChance )
      {
        List<int> moves = board.GetLegalMoves();
        return moves[random.Next( moves.Count )];
      }
      return FindBestMove( board, depth, true );
    }

    //----------------------------------------------------------------------------------------------------------------------

    private int Minimax( ConnectFourBoard board, int depth, bool isMaximizing )
    {
      nodesExplored++;

      if( depth == 0 || board.IsTerminal() )
      {
        return evaluator.Evaluate( board, maximizingPlayer, depth );
      }

      List<int> legalMoves = GetOrderedLegalMoves( board );

      if( isMaximizing )
      {
        int bestScore = int.MinValue;
        for( int index = 0; index < legalMoves.Count; index++ )
        {
          int column = legalMoves[index];
          int row = board.DropPiece( column );
          int score = Minimax( board, depth - 1, false );
          board.UndoMove( column, row );

          if( score > bestScore )
          {
            bestScore = score;
          }
        }
        return bestScore;
      }
      else
      {
        int bestScore = int.MaxValue;
        for( int index = 0; index < legalMoves.Count; index++ )
        {
          int column = legalMoves[index];
          int row = board.DropPiece( column );
          int score = Minimax( board, depth - 1, true );
          board.UndoMove( column, row );

          if( score < bestScore )
          {
            bestScore = score;
          }
        }
        return bestScore;
      }
    }

    //----------------------------------------------------------------------------------------------------------------------

    private int MinimaxAlphaBeta( ConnectFourBoard board, int depth, int alpha, int beta, bool isMaximizing )
    {
      nodesExplored++;

      if( depth == 0 || board.IsTerminal() )
      {
        return evaluator.Evaluate( board, maximizingPlayer, depth );
      }

      List<int> legalMoves = GetOrderedLegalMoves( board );

      if( isMaximizing )
      {
        int bestScore = int.MinValue;
        for( int index = 0; index < legalMoves.Count; index++ )
        {
          int column = legalMoves[index];
          int row = board.DropPiece( column );
          int score = MinimaxAlphaBeta( board, depth - 1, alpha, beta, false );
          board.UndoMove( column, row );

          if( score > bestScore )
          {
            bestScore = score;
          }
          if( bestScore > alpha )
          {
            alpha = bestScore;
          }
          if( beta <= alpha )
          {
            break;
          }
        }
        return bestScore;
      }
      else
      {
        int bestScore = int.MaxValue;
        for( int index = 0; index < legalMoves.Count; index++ )
        {
          int column = legalMoves[index];
          int row = board.DropPiece( column );
          int score = MinimaxAlphaBeta( board, depth - 1, alpha, beta, true );
          board.UndoMove( column, row );

          if( score < bestScore )
          {
            bestScore = score;
          }
          if( bestScore < beta )
          {
            beta = bestScore;
          }
          if( beta <= alpha )
          {
            break;
          }
        }
        return bestScore;
      }
    }

    //----------------------------------------------------------------------------------------------------------------------

    private List<int> GetOrderedLegalMoves( ConnectFourBoard board )
    {
      List<int> orderedMoves = new List<int>();
      for( int index = 0; index < preferredColumnOrder.Length; index++ )
      {
        int column = preferredColumnOrder[index];
        if( !board.IsColumnFull( column ) )
        {
          orderedMoves.Add( column );
        }
      }
      return orderedMoves;
    }

    //----------------------------------------------------------------------------------------------------------------------
  }
}
