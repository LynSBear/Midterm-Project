using UnityEngine;
using UnityEngine. SceneManagement;

public class GameManagerScript : MonoBehaviour
{
  public static GameManger Instance;
  public GameState state;

  private MainMenuScript mainMenu;
  private AudioScript audio;



  void Awake()
  {
    Instance = this;
    mainMenu = gameObject.GetComponent<MainMenuScript>();
    audio = gameObject.GetComponent<AudioScript>();
  }
  

  void Start()
  {
    updateGameState(GameState.startingGame);
  }


  public void updateGameState(GameState newState)
  {
    state = newState

    switch (newState)
    {
      case GameState.startingGame:
          handleMainMenuButtons();
          break;
      case GameState.mainScene:
          break;
      case GameState.win:
          break;
      case GameState.lose:
          break;
      default:
          throw new ArgumentOutOfRangeException(nameof(newState), newState, null);
    }

      onGameStateChanged?.Invoke(newState);
  }


  private void handleMainMenuButtons()
  {

  }


  public enum GameState
  {
    startingGame,
    mainScene,
    win,
    lose
  }
  
}
