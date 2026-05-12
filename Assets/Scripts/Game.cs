using UnityEngine;

public class Game : MonoBehaviour
{
    public Car Car;
    public UI UI;

    void Start()
    {
        UI.HideGameOverScreen();
        UI.ShowStartScreen();
    }

    public void OnStartButtonClicked()
    {
        UI.HideStartScreen();
        InitializeGame();
    }

    private void InitializeGame()
    {
        UI.ResetScore();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
