using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class MainMenuUI : MonoBehaviour
{
    [SerializeField] private GameObject mainMenuPanel;
    [SerializeField] private GameObject levelSelectPanel;
    [SerializeField] private Button[] levelButtons;

    private void Start()
    {
        bool openLevels = GameManager.Instance.openLevelSelectOnMenuLoad;
        GameManager.Instance.openLevelSelectOnMenuLoad = false;

        ShowLevelSelect(openLevels);
        RefreshLevelButtons();
    }

    public void OnClickPlay()
    {
        int targetLevel = GameManager.Instance.GetHighestUnlockedLevel();
        GameManager.Instance.LoadLevel(targetLevel);
    }

    public void OnClickOpenLevels()
    {
        ShowLevelSelect(true);
        RefreshLevelButtons();
    }

    public void OnClickBackToMenu()
    {
        ShowLevelSelect(false);
    }

    public void OnClickSelectLevel(int levelNumber)
    {
        GameManager.Instance.LoadLevel(levelNumber);
    }

    private void ShowLevelSelect(bool showLevels)
    {
        if (mainMenuPanel != null) mainMenuPanel.SetActive(!showLevels);
        if (levelSelectPanel != null) levelSelectPanel.SetActive(showLevels);

        GameManager.Instance.UpdateGameState(showLevels ? GameState.levelSelect : GameState.mainmenu);
    }

    private void RefreshLevelButtons()
    {
        if (levelButtons == null) return;

        for (int i = 0; i < levelButtons.Length; i++)
        {
            Button btn = levelButtons[i];
            if (btn == null) continue;

            int levelNum = i + 1;
            bool completed = GameManager.Instance.IsLevelCompleted(levelNum);
            int bestScore = GameManager.Instance.GetLevelBestScore(levelNum);

            TextMeshProUGUI label = btn.GetComponentInChildren<TextMeshProUGUI>();
            if (label != null)
            {
                label.text = completed
                    ? $"LVL {levelNum}\n<size=65%>BEST: {bestScore}</size>"
                    : $"LVL {levelNum}";
            }

            btn.onClick.RemoveAllListeners();
            btn.onClick.AddListener(() => OnClickSelectLevel(levelNum));
        }
    }
}
