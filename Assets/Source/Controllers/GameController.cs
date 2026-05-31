using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using DIGA7009A.Models;

namespace DIGA7009A.Controllers
{
  public class GameController : MonoBehaviour
  {
    private enum GameState
    {
      PlayerTurn,
      AITurn,
      GameOver
    }

    [Header( "Board" )]
    [SerializeField]
    private Transform BoardRoot = null;

    [Header( "Board Colors" )]
    [SerializeField]
    private Color Player1Color = new Color( 0.9f, 0.1f, 0.1f );
    [SerializeField]
    private Color Player2Color = new Color( 0.9f, 0.9f, 0.1f );
    [SerializeField]
    private Color EmptyColor = new Color( 0.15f, 0.15f, 0.2f );

    [Header( "Board Layout" )]
    [SerializeField]
    private float CellSpacing = 1.2f;

    [Header( "AI Settings" )]
    [SerializeField]
    private int DefaultSearchDepth = 6;
    [SerializeField]
    private bool UseAlphaBetaPruning = true;
    [SerializeField]
    private bool EnableDDA = true;
    [SerializeField]
    private int StartingDifficulty = 3;

    [Header( "Timing" )]
    [SerializeField]
    private float AITurnDelay = 0.3f;

    private ConnectFourBoard board;
    private MinimaxSolver solver;
    private DifficultyManager difficultyManager;
    private PerformanceProfiler profiler;

    private GameObject[,] cellObjects;
    private GameObject[] columnIndicators;

    [Header( "UI" )]
    [SerializeField]
    private Text StatusText = null;
    [SerializeField]
    private Text ScoreText = null;
    [SerializeField]
    private Text DifficultyText = null;
    [SerializeField]
    private Text AIDepthText = null;
    [SerializeField]
    private Text NodesText = null;
    [SerializeField]
    private Text TimeText = null;
    [SerializeField]
    private Text AlphaBetaText = null;
    [SerializeField]
    private Text ControlsText = null;

    private GameState currentGameState;
    private float aiTurnTimer;
    private string gameResultMessage;
    private int lastAINodesExplored;
    private long lastAITimeMs;
    private int playerWins;
    private int aiWins;
    private int draws;
    private int hoveredColumn;

    //----------------------------------------------------------------------------------------------------------------------

    private void Start()
    {
      board = new ConnectFourBoard();
      solver = new MinimaxSolver();
      difficultyManager = new DifficultyManager( StartingDifficulty );
      profiler = new PerformanceProfiler();

      InitializeBoard();
      InitializeUI();
      SetupCamera();

      currentGameState = GameState.PlayerTurn;
      gameResultMessage = "";
      hoveredColumn = -1;
    }

    //----------------------------------------------------------------------------------------------------------------------

    private void InitializeBoard()
    {
      cellObjects = new GameObject[ConnectFourBoard.Rows, ConnectFourBoard.Columns];
      for( int row = 0; row < ConnectFourBoard.Rows; row++ )
      {
        for( int column = 0; column < ConnectFourBoard.Columns; column++ )
        {
          cellObjects[row, column] = BoardRoot.Find( "Cell_" + row + "_" + column ).gameObject;
        }
      }

      columnIndicators = new GameObject[ConnectFourBoard.Columns];
      for( int column = 0; column < ConnectFourBoard.Columns; column++ )
      {
        columnIndicators[column] = BoardRoot.Find( "Indicator_" + column ).gameObject;
      }
    }

    //----------------------------------------------------------------------------------------------------------------------

    private void InitializeUI()
    {
      ControlsText.text = "[N] New Game  |  [P] Performance Test";
    }

    //----------------------------------------------------------------------------------------------------------------------

    private void SetupCamera()
    {
      Camera mainCamera = Camera.main;
      mainCamera.orthographic = true;
      mainCamera.orthographicSize = ( ConnectFourBoard.Rows * CellSpacing ) / 2.0f + 1.5f;
      mainCamera.transform.position = new Vector3(
          ( ConnectFourBoard.Columns - 1 ) * CellSpacing / 2.0f,
          ( ConnectFourBoard.Rows - 1 ) * CellSpacing / 2.0f + 0.5f,
          -10.0f );
      mainCamera.transform.rotation = Quaternion.identity;
      mainCamera.backgroundColor = new Color( 0.05f, 0.05f, 0.1f );
    }

    //----------------------------------------------------------------------------------------------------------------------

    private void Update()
    {
      HandleKeyboardInput();
      UpdateHoverColumn();

      if( currentGameState == GameState.PlayerTurn )
      {
        HandlePlayerInput();
      }
      else if( currentGameState == GameState.AITurn )
      {
        aiTurnTimer -= Time.deltaTime;
        if( aiTurnTimer <= 0.0f )
        {
          HandleAITurn();
        }
      }

      UpdateUI();
    }

    //----------------------------------------------------------------------------------------------------------------------

    private void HandleKeyboardInput()
    {
      if( Input.GetKeyDown( KeyCode.N ) )
      {
        ResetGame();
      }
      if( Input.GetKeyDown( KeyCode.P ) )
      {
        RunPerformanceTest();
      }
    }

    //----------------------------------------------------------------------------------------------------------------------

    private void UpdateUI()
    {
      if( currentGameState == GameState.GameOver )
      {
        StatusText.text = gameResultMessage;
      }
      else if( currentGameState == GameState.PlayerTurn )
      {
        StatusText.text = "Your Turn (Red)";
      }
      else
      {
        StatusText.text = "AI Thinking...";
      }

      ScoreText.text = "You " + playerWins + " | AI " + aiWins + " | Draws " + draws;

      if( EnableDDA )
      {
        DifficultyText.text = "Difficulty: " + difficultyManager.CurrentDifficulty + "/5";
        AIDepthText.text = "AI Depth: " + difficultyManager.SearchDepth;
      }
      else
      {
        DifficultyText.text = "";
        AIDepthText.text = "AI Depth: " + DefaultSearchDepth;
      }

      NodesText.text = "Nodes: " + lastAINodesExplored;
      TimeText.text = "Time: " + lastAITimeMs + " ms";

      string alphaBetaStatus;
      if( UseAlphaBetaPruning )
      {
        alphaBetaStatus = "ON";
      }
      else
      {
        alphaBetaStatus = "OFF";
      }
      AlphaBetaText.text = "Alpha-Beta: " + alphaBetaStatus;
    }

    //----------------------------------------------------------------------------------------------------------------------

    private void UpdateHoverColumn()
    {
      if( currentGameState != GameState.PlayerTurn )
      {
        ClearHighlight();
        hoveredColumn = -1;
        return;
      }

      Vector3 mouseWorldPosition = Camera.main.ScreenToWorldPoint(
          new Vector3( Input.mousePosition.x, Input.mousePosition.y, 0.0f ) );
      int column = WorldPositionToColumn( mouseWorldPosition );

      if( column != hoveredColumn )
      {
        hoveredColumn = column;
        if( hoveredColumn >= 0 && !board.IsColumnFull( hoveredColumn ) )
        {
          HighlightColumn( hoveredColumn, ConnectFourBoard.Player1 );
        }
        else
        {
          ClearHighlight();
        }
      }
    }

    //----------------------------------------------------------------------------------------------------------------------

    private void HandlePlayerInput()
    {
      if( !Input.GetMouseButtonDown( 0 ) )
      {
        return;
      }

      Vector3 mouseWorldPosition = Camera.main.ScreenToWorldPoint(
          new Vector3( Input.mousePosition.x, Input.mousePosition.y, 0.0f ) );
      int column = WorldPositionToColumn( mouseWorldPosition );

      if( column < 0 || column >= ConnectFourBoard.Columns )
      {
        return;
      }
      if( board.IsColumnFull( column ) )
      {
        return;
      }

      ExecuteMove( column );
    }

    //----------------------------------------------------------------------------------------------------------------------

    private void HandleAITurn()
    {
      int depth;
      float mistakeChance;

      if( EnableDDA )
      {
        depth = difficultyManager.SearchDepth;
        mistakeChance = difficultyManager.MistakeChance;
      }
      else
      {
        depth = DefaultSearchDepth;
        mistakeChance = 0.0f;
      }

      int column;
      if( mistakeChance > 0.0f )
      {
        column = solver.FindBestMoveWithDifficulty( board, depth, mistakeChance );
      }
      else
      {
        column = solver.FindBestMove( board, depth, UseAlphaBetaPruning );
      }

      lastAINodesExplored = solver.NodesExplored;
      lastAITimeMs = solver.ElapsedMilliseconds;

      ExecuteMove( column );
    }

    //----------------------------------------------------------------------------------------------------------------------

    private void ExecuteMove( int column )
    {
      int player = board.CurrentPlayer;
      int row = board.DropPiece( column );
      PlacePiece( row, column, player );

      if( board.CheckWinAtPosition( row, column ) )
      {
        HandleGameOver( player );
        return;
      }

      if( board.IsBoardFull() )
      {
        HandleGameOver( 0 );
        return;
      }

      if( board.CurrentPlayer == ConnectFourBoard.Player2 )
      {
        currentGameState = GameState.AITurn;
        aiTurnTimer = AITurnDelay;
      }
      else
      {
        currentGameState = GameState.PlayerTurn;
      }
    }

    //----------------------------------------------------------------------------------------------------------------------

    private void HandleGameOver( int winner )
    {
      currentGameState = GameState.GameOver;
      ClearHighlight();

      if( winner == ConnectFourBoard.Player1 )
      {
        gameResultMessage = "You Win!";
        playerWins++;
      }
      else if( winner == ConnectFourBoard.Player2 )
      {
        gameResultMessage = "AI Wins!";
        aiWins++;
      }
      else
      {
        gameResultMessage = "Draw!";
        draws++;
      }

      if( EnableDDA )
      {
        difficultyManager.RecordResult( winner, board.MoveCount );
      }
    }

    //----------------------------------------------------------------------------------------------------------------------

    private void ResetGame()
    {
      board.Reset();
      ClearAllPieces();
      currentGameState = GameState.PlayerTurn;
      gameResultMessage = "";
      lastAINodesExplored = 0;
      lastAITimeMs = 0;
      hoveredColumn = -1;
    }

    //----------------------------------------------------------------------------------------------------------------------

    private void PlacePiece( int row, int column, int player )
    {
      Color pieceColor;
      if( player == ConnectFourBoard.Player1 )
      {
        pieceColor = Player1Color;
      }
      else
      {
        pieceColor = Player2Color;
      }
      SetObjectColor( cellObjects[row, column], pieceColor );
    }

    //----------------------------------------------------------------------------------------------------------------------

    private void ClearAllPieces()
    {
      for( int row = 0; row < ConnectFourBoard.Rows; row++ )
      {
        for( int column = 0; column < ConnectFourBoard.Columns; column++ )
        {
          SetObjectColor( cellObjects[row, column], EmptyColor );
        }
      }
      ClearHighlight();
    }

    //----------------------------------------------------------------------------------------------------------------------

    private void HighlightColumn( int column, int player )
    {
      ClearHighlight();
      if( column < 0 || column >= ConnectFourBoard.Columns )
      {
        return;
      }

      Color indicatorColor;
      if( player == ConnectFourBoard.Player1 )
      {
        indicatorColor = Player1Color;
      }
      else
      {
        indicatorColor = Player2Color;
      }
      SetObjectColor( columnIndicators[column], indicatorColor );
    }

    //----------------------------------------------------------------------------------------------------------------------

    private void ClearHighlight()
    {
      for( int column = 0; column < ConnectFourBoard.Columns; column++ )
      {
        SetObjectColor( columnIndicators[column], EmptyColor );
      }
    }

    //----------------------------------------------------------------------------------------------------------------------

    private int WorldPositionToColumn( Vector3 worldPosition )
    {
      float relativeX = worldPosition.x / CellSpacing;
      int column = Mathf.RoundToInt( relativeX );
      if( column >= 0 && column < ConnectFourBoard.Columns )
      {
        return column;
      }
      return -1;
    }

    //----------------------------------------------------------------------------------------------------------------------

    private void SetObjectColor( GameObject targetObject, Color color )
    {
      Renderer renderer = targetObject.GetComponent<Renderer>();
      MaterialPropertyBlock block = new MaterialPropertyBlock();
      block.SetColor( "_BaseColor", color );
      block.SetColor( "_Color", color );
      renderer.SetPropertyBlock( block );
    }

    //----------------------------------------------------------------------------------------------------------------------

    private void RunPerformanceTest()
    {
      ConnectFourBoard testBoard = new ConnectFourBoard();
      List<ProfileResult> results = profiler.RunComparison( testBoard, 7 );
      Debug.Log( "Performance Comparison (Empty Board):\n" + profiler.FormatResultsCSV( results ) );
    }

    //----------------------------------------------------------------------------------------------------------------------
  }
}
