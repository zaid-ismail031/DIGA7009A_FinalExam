using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace DIGA7009A.Models
{
  public struct ProfileResult
  {
    public int depth;
    public int minimaxNodes;
    public long minimaxTimeMs;
    public int alphaBetaNodes;
    public long alphaBetaTimeMs;
    public float pruningEfficiency;
  }

  public class PerformanceProfiler
  {
    private System.Random random;

    //----------------------------------------------------------------------------------------------------------------------

    public PerformanceProfiler()
    {
      random = new System.Random( 42 );
    }

    //----------------------------------------------------------------------------------------------------------------------

    public List<ProfileResult> RunComparison( ConnectFourBoard board, int maxDepth )
    {
      List<ProfileResult> results = new List<ProfileResult>();
      MinimaxSolver solver = new MinimaxSolver();

      for( int depth = 1; depth <= maxDepth; depth++ )
      {
        ProfileResult result = new ProfileResult();
        result.depth = depth;

        ConnectFourBoard testBoard = board.Clone();
        solver.FindBestMove( testBoard, depth, false );
        result.minimaxNodes = solver.NodesExplored;
        result.minimaxTimeMs = solver.ElapsedMilliseconds;

        testBoard = board.Clone();
        solver.FindBestMove( testBoard, depth, true );
        result.alphaBetaNodes = solver.NodesExplored;
        result.alphaBetaTimeMs = solver.ElapsedMilliseconds;

        if( result.minimaxNodes > 0 )
        {
          result.pruningEfficiency = 1.0f - (float)result.alphaBetaNodes / (float)result.minimaxNodes;
        }
        else
        {
          result.pruningEfficiency = 0.0f;
        }

        results.Add( result );
      }

      return results;
    }

    //----------------------------------------------------------------------------------------------------------------------

    public ConnectFourBoard GenerateRandomPosition( int moveCount )
    {
      ConnectFourBoard board = new ConnectFourBoard();
      for( int index = 0; index < moveCount; index++ )
      {
        List<int> moves = board.GetLegalMoves();
        if( moves.Count == 0 || board.IsTerminal() )
        {
          break;
        }
        int column = moves[random.Next( moves.Count )];
        board.DropPiece( column );
      }
      return board;
    }

    //----------------------------------------------------------------------------------------------------------------------

    public string FormatResultsCSV( List<ProfileResult> results )
    {
      StringBuilder stringBuilder = new StringBuilder();
      stringBuilder.AppendLine( "Depth,MinimaxNodes,MinimaxTimeMs,AlphaBetaNodes,AlphaBetaTimeMs,PruningEfficiency" );

      for( int index = 0; index < results.Count; index++ )
      {
        ProfileResult result = results[index];
        stringBuilder.AppendLine( string.Format( CultureInfo.InvariantCulture, "{0},{1},{2},{3},{4},{5:F4}",
            result.depth, result.minimaxNodes, result.minimaxTimeMs, result.alphaBetaNodes, result.alphaBetaTimeMs,
            result.pruningEfficiency ) );
      }

      return stringBuilder.ToString();
    }

    //----------------------------------------------------------------------------------------------------------------------
  }
}
