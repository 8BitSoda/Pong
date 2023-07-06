using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GameManager : MonoBehaviour
{
    [Header("Game")]
    [SerializeField] private int winningScore;
    [SerializeField] private TextMeshProUGUI winningText;
    [SerializeField] public Menu activeMenu;
    private bool isPaused = false;
    public bool isNewGame = false;

    [Header("Objects")]
    [SerializeField] private Paddle paddle1;
    [SerializeField] private Paddle paddle2;
    [SerializeField] private Ball ball;

    [Header("GUI")]
    [SerializeField] private TextMeshProUGUI player1ScoreText;
    [SerializeField] private TextMeshProUGUI player2ScoreText;
    [SerializeField] private GameObject retryButton;
    [SerializeField] private GameObject mainMenuButton;

    [Header("Menus")]
    [SerializeField] private GameObject mainMenu;
    [SerializeField] private GameObject playMenu;
    [SerializeField] private GameObject pauseMenu;

    private static int player1Score = 0;
    private static int player2Score = 0;

    public static GameManager Instance { get; private set; }

    public enum Menu
    {
        Main,
        Play,
        Pause
    }

    private void Awake()
    {
        if (Instance != null && Instance != this) Destroy(this);
        else Instance = this;

        DontDestroyOnLoad(this);
    }

    private void Start() {
        UpdateMenu(activeMenu);
        if (activeMenu == Menu.Play) Reset();
    }

    private void Update()
    {
        if (player1Score >= winningScore)
        {
            winningText.text = "Player 1 Wins";
            winningText.enabled = true;
            GameOver();
        }

        if (player2Score >= winningScore)
        {
            winningText.text = "Player 2 Wins";
            winningText.enabled = true;
            GameOver();
        }

        if (activeMenu == Menu.Play && Input.GetKeyDown(KeyCode.Escape))
        {
            UpdateMenu(Menu.Pause);
        }
    }

    public void UpdateMenu(Menu targetMenu)
    {
        isPaused = activeMenu == Menu.Pause;
        Time.timeScale = 1f;
        playMenu.SetActive(false);
        mainMenu.SetActive(false);
        pauseMenu.SetActive(false);


        activeMenu = targetMenu;

        switch (activeMenu)
        {
            case Menu.Main:
                Reset();
                mainMenu.SetActive(true);
                HidePlayMode();
                break;

            case Menu.Play:
                playMenu.SetActive(true);
                ShowPlayMode();
                if (!isPaused) Reset();
                break;

            case Menu.Pause:
                playMenu.SetActive(true);
                pauseMenu.SetActive(true);
                Time.timeScale = 0f;
                break;
        }
    }

    public void Score(bool player1Scored)
    {
        if (player1Scored) player1Score++;
        else player2Score++;

        isNewGame = false;
        UpdateScoreText();
        ball.Reset();
    }

    private void UpdateScoreText()
    {
        player1ScoreText.text = player1Score.ToString();
        player2ScoreText.text = player2Score.ToString();
    }

    private void GameOver()
    {
        retryButton.SetActive(true);
        mainMenuButton.SetActive(true);
        ball.gameObject.SetActive(false);
    }

    public void Reset()
    {
        isNewGame = true;
        player1Score = 0;
        player2Score = 0;
        paddle1.Reset();
        paddle2.Reset();
        ball.Reset();
        UpdateScoreText();
        winningText.enabled = false;
        retryButton.SetActive(false);
        mainMenuButton.SetActive(false);
        Time.timeScale = 1f;
    }

    public void ShowPlayMode()
    {
        paddle1.gameObject.SetActive(true);
        paddle2.gameObject.SetActive(true);
        ball.gameObject.SetActive(true);
        player1ScoreText.enabled = true;
        player2ScoreText.enabled = true;
    }

    public void HidePlayMode()
    {
        paddle1.gameObject.SetActive(false);
        paddle2.gameObject.SetActive(false);
        ball.gameObject.SetActive(false);
        player1ScoreText.enabled = false;
        player2ScoreText.enabled = false;
    }

    public void ExitGame()
    {
        Application.Quit();
    }
}