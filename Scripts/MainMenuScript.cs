using UnityEngine;
using UnityEngine. SceneManagement;

public class MainMenuScript : MonoBehaviour
{
    [SerializeField] private script GameManger;

    void Awake()
    {
        GameManger.onGameStateChanged += GameMangerOnOnGameStateChanged;
    }

    void OnDestory()
    {
        GameManger.onGameStateChanged -= GameMangerOnOnGameStateChanged;
    }

    private void GameMangerOnOnGameStateChanged(GameState state)
    {
        throw new System.NotImplementedException();
    }

  //Buttons
  public void StartGame()
  {
    //SceneManager.LoadScene(1);
    GameManger.Instance.updateGameState(GameState.mainScene);
  }

  public void QuitGame()
  {
    Application.Quit();
  }

  public void Settings()
  {

  }

  public void Invetory()
  {
    
  }
// buttoons end


    void Update()
    {
        
    }
}
