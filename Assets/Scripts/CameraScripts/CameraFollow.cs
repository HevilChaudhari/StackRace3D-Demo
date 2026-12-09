using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [SerializeField] private Transform playerTarget;
    [SerializeField] private Vector3 offset;

    private void LateUpdate()
    {
        if (playerTarget == null) return;
        transform.position = new Vector3(playerTarget.position.x, transform.position.y, playerTarget.position.z) + offset;
    }

    public void Restart()
    {
        GameManager.Instance.RestartCurrentLevel();
    }

    public void NextLevel()
    {
        GameManager.Instance.LoadNextLevel();
    }

    public void GoToMainMenu()
    {
        GameManager.Instance.LoadMainMenu(false);
    }

    public void GoToLevels()
    {
        GameManager.Instance.LoadMainMenu(true);
    }
}
