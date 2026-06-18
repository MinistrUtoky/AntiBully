using UnityEngine;
using UnityEngine.UI;

public class MenuUI : MonoBehaviour
{
    [SerializeField] private Button playClassicButton;
    [SerializeField] private Button playMarathonButton;
    [SerializeField] private Button playDailyButton;

    private void Start()
    {
        playClassicButton.onClick.AddListener(() => TetrisManager.Instance.StartGame(TetrisManager.GameMode.Classic));
        playMarathonButton.onClick.AddListener(() => TetrisManager.Instance.StartGame(TetrisManager.GameMode.Marathon));
        playDailyButton.onClick.AddListener(() => TetrisManager.Instance.StartGame(TetrisManager.GameMode.Daily));
    }
}
