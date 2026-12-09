using UnityEngine;
using TMPro;

public class UIManager : MonoBehaviour
{
    [SerializeField] private GameObject[] panels;
    [SerializeField] private TextMeshProUGUI scoreTxt, finishScoreTxt;
    [SerializeField] private TextMeshProUGUI levelTitleTxt;
    [SerializeField] private TextMeshProUGUI hudLevelTxt;

    private void OnEnable()
    {
        GameManager.OnGameStateChanged += PanelActivator;
        GameManager.OnScoreStateChanged += UpdateUI;
    }

    private void Start()
    {
        int lvl = GameManager.Instance.currentLevelIndex;
        if (levelTitleTxt != null)
        {
            levelTitleTxt.text = $"LEVEL {lvl}";
        }
        if (hudLevelTxt != null)
        {
            hudLevelTxt.text = $"LVL {lvl}";
        }

        GameManager.Instance.UpdateGameState(GameState.ready);
    }

    private void UpdateUI(AddScore state)
    {
        if (state == AddScore.addScore && scoreTxt != null)
        {
            scoreTxt.text = GameManager.Instance.totalScore.ToString();
        }
        else if (state == AddScore.multiplierScore && finishScoreTxt != null)
        {
            finishScoreTxt.text = GameManager.Instance.totalScore.ToString();
        }
    }

    private void PanelActivator(GameState state)
    {
        if (panels == null || panels.Length < 4) return;

        panels[0].SetActive(state == GameState.ready || state == GameState.mainmenu);
        panels[1].SetActive(state == GameState.playing || state == GameState.bonus);
        panels[2].SetActive(state == GameState.restart);
        panels[3].SetActive(state == GameState.finish);

        switch (state)
        {
            case GameState.ready:
            case GameState.mainmenu:
                if (scoreTxt != null)
                    scoreTxt.text = GameManager.Instance.totalScore.ToString();
                break;
            case GameState.finish:
                if (finishScoreTxt != null)
                    finishScoreTxt.text = GameManager.Instance.totalScore.ToString();
                break;
        }
    }

    public void OnClickRestart()
    {
        GameManager.Instance.RestartCurrentLevel();
    }

    public void OnClickNextLevel()
    {
        GameManager.Instance.LoadNextLevel();
    }

    public void OnClickMainMenu()
    {
        GameManager.Instance.LoadMainMenu(false);
    }

    public void OnClickLevels()
    {
        GameManager.Instance.LoadMainMenu(true);
    }

    private void OnDisable()
    {
        GameManager.OnGameStateChanged -= PanelActivator;
        GameManager.OnScoreStateChanged -= UpdateUI;
    }
}
