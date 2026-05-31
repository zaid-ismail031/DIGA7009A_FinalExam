using UnityEngine;
using System.Collections.Generic;
using System.IO;
using DIGA7009A.Models;

namespace DIGA7009A.Controllers
{
  public class PerformanceTestController : MonoBehaviour
  {
    [SerializeField]
    private bool RunOnStart = true;
    [SerializeField]
    private int MaxTestDepth = 7;
    [SerializeField]
    private int NumRandomPositions = 3;

    private PerformanceProfiler profiler;

    //----------------------------------------------------------------------------------------------------------------------

    private void Start()
    {
      profiler = new PerformanceProfiler();

      if( RunOnStart )
      {
        RunTests();
      }
    }

    //----------------------------------------------------------------------------------------------------------------------

    [ContextMenu( "Run Performance Tests" )]
    public void RunTests()
    {
      ConnectFourBoard emptyBoard = new ConnectFourBoard();
      List<ProfileResult> emptyResults = profiler.RunComparison( emptyBoard, MaxTestDepth );

      List<List<ProfileResult>> allResults = new List<List<ProfileResult>>();
      allResults.Add( emptyResults );

      for( int index = 0; index < NumRandomPositions; index++ )
      {
        int moveCount = 8 + index * 4;
        ConnectFourBoard randomBoard = profiler.GenerateRandomPosition( moveCount );

        if( randomBoard.IsTerminal() )
        {
          continue;
        }

        List<ProfileResult> results = profiler.RunComparison( randomBoard, MaxTestDepth );
        allResults.Add( results );
      }

      ExportResultsToCSV( allResults );
    }

    //----------------------------------------------------------------------------------------------------------------------

    private void ExportResultsToCSV( List<List<ProfileResult>> allResults )
    {
      string directory = Application.dataPath + "/Assets/PerformanceResults";
      if( !Directory.Exists( directory ) )
      {
        Directory.CreateDirectory( directory );
      }

      for( int testIndex = 0; testIndex < allResults.Count; testIndex++ )
      {
        string filename;
        if( testIndex == 0 )
        {
          filename = "empty_board.csv";
        }
        else
        {
          filename = "random_position_" + testIndex + ".csv";
        }

        string path = directory + "/" + filename;
        File.WriteAllText( path, profiler.FormatResultsCSV( allResults[testIndex] ) );
        Debug.Log( "Exported results to: " + path );
      }
    }

    //----------------------------------------------------------------------------------------------------------------------
  }
}
