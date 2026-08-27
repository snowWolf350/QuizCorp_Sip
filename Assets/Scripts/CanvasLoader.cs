using UnityEngine;

public class CanvasLoader : MonoBehaviour
{
    [SerializeField] GameObject _mainMenuCanvas;
    [SerializeField] GameObject _gameCanvas;
    [SerializeField] GameObject _QuestionCanvas;

    public void ShowMainMenu()
    {
        _mainMenuCanvas.SetActive(true);
        _gameCanvas.SetActive(false);
        _QuestionCanvas.SetActive(false);
    }
    public void ShowGameCanvas()
    {
        _mainMenuCanvas.SetActive(false);
        _gameCanvas.SetActive(true);
        _QuestionCanvas.SetActive(false);
    }
    public void ShowQuetionCanvas()
    {
        _mainMenuCanvas.SetActive(false);
        _gameCanvas.SetActive(false);
        _QuestionCanvas.SetActive(true);
    }
}
