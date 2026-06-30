using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MenuUI : MonoBehaviour
{
    [Header("Main page")]
    [SerializeField] private Button _playGame;
    [SerializeField] private Button _selectMode;
    [SerializeField] private Button _showRecords;
    [SerializeField] private Button[] _toMainButtons;

    [Header("Pages")]
    [SerializeField] private VerticalLayoutGroup _main;
    [SerializeField] private VerticalLayoutGroup _modes;
    [SerializeField] private VerticalLayoutGroup _records;

    [Header("Modes")]
    [SerializeField] private Button _classicButton;
    [SerializeField] private Button _marathonButton;
    [SerializeField] private Button _dailyButton;
    [SerializeField] private Toggle _hardmodeToggle;

    [Header("Marathon difficulties")]
    [SerializeField] private Image _diffName;
    [SerializeField] private Slider _difficultySlider;

    [Header("Records")]
    [SerializeField] private TMP_Text _recordsHolder;

    private TetrisManager.GameMode _selectedMode = TetrisManager.GameMode.Classic;
    private TetrisManager.MarathonDifficulty _selectedDifficulty = TetrisManager.MarathonDifficulty.Easy;


    private void Start()
    {
        SetMode(_classicButton, TetrisManager.GameMode.Classic);
        _difficultySlider.value = 0;
        SetDifficulty(0);
        RefillRecordsContent();
        OpenLayout(_main);

        TetrisManager.OnMainmenu += SetToDefault;

        _playGame.onClick.AddListener(() => TetrisManager.Instance.StartGame(_selectedMode, _selectedDifficulty));
        _selectMode.onClick.AddListener(() => OpenLayout(_modes));
        _showRecords.onClick.AddListener(() => OpenLayout(_records));
        foreach (Button b in  _toMainButtons) b.onClick.AddListener(() => OpenLayout(_main));

        _classicButton.onClick.AddListener(() => SetMode(_classicButton, TetrisManager.GameMode.Classic));
        _marathonButton.onClick.AddListener(() => SetMode(_marathonButton, TetrisManager.GameMode.Marathon));
        _dailyButton.onClick.AddListener(() => SetMode(_dailyButton, TetrisManager.GameMode.Daily));

        _difficultySlider.onValueChanged.AddListener(SetDifficulty);

        _hardmodeToggle.onValueChanged.AddListener(TetrisManager.Instance.Board.SetHardmode);
    }
    private void OnDestroy()
    {
        TetrisManager.OnMainmenu -= SetToDefault;
    }

    private void SetToDefault()
    {
        //SetMode(_classicButton, TetrisManager.GameMode.Classic);
        //_difficultySlider.value = 0;
        //SetDifficulty(0);
        RefillRecordsContent();
        OpenLayout(_main);
    }

    private void RefillRecordsContent()
    {
        IEnumerable<int> bs = SaveManager.BestScores;
        StringBuilder sb = new ();
        int i = 0;
        foreach (int score in bs) 
        {
            i++;
            sb.Append($"{i}. {score}\n");
        }
        _recordsHolder.text = sb.ToString();
    }

    private void SetMode(Button toFocus, TetrisManager.GameMode mode)
    {
        _classicButton.interactable = true;
        _marathonButton.interactable = true;
        _dailyButton.interactable = true;
        toFocus.interactable = false;
        _selectedMode = mode;
        if (!_marathonButton.interactable)
        {
            _diffName.gameObject.SetActive(true);
            _difficultySlider.gameObject.SetActive(true);
        }
        else
        {
            _diffName.gameObject.SetActive(false);
            _difficultySlider.gameObject.SetActive(false);
        }
    }

    private void SetDifficulty(float value)
    {
        _selectedDifficulty = value == 0? 
                                TetrisManager.MarathonDifficulty.Easy 
                                : (value == 1? 
                                    TetrisManager.MarathonDifficulty.Medium 
                                    : TetrisManager.MarathonDifficulty.Hard);
    }

    private void OpenLayout(VerticalLayoutGroup layout)
    {
        _main.gameObject.SetActive(false);
        _modes.gameObject.SetActive(false);
        _records.gameObject.SetActive(false);
        layout.gameObject.SetActive(true);
    }
}
