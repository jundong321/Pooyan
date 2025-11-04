using System.Collections;
using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    // For singleton.
    public static GameManager Instance { get; private set; }

    public float spawnInterval = 2f;
    public GameObject balloonPrefab;

    [Header("Round Settings")]
    public float roundTime = 30f; // 30 seconds per round
    public int targetScore = 1000;

    [Header("UI Elements")]
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI timerText;
    public TextMeshProUGUI statusText;

    private int score = 0;
    private float roundStartTime;
    private bool gameActive = true;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Keep it singleton.
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }

        StartRound();
    }

    private void StartRound()
    {
        score = 0;
        gameActive = true;
        roundStartTime = Time.time;
        statusText.text = "";
        StartCoroutine(SpawnBalloons());
    }

    private IEnumerator SpawnBalloons()
    {
        while (gameActive)
        {
            Instantiate(balloonPrefab, new Vector3(Random.Range(-6f, 8f), -6f, 0), Quaternion.identity);
            yield return new WaitForSeconds(spawnInterval + Random.Range(-0.5f, 0.5f));
        }
    }

    void Update()
    {
        if (gameActive)
        {
            UpdateUI();
            if (score >= targetScore)
            {
                GameWin();
            }
            else if (Time.time > roundStartTime + roundTime)
            {
                GameOver();
            }
        }
    }

    public void AddScore(int points)
    {
        score += points;
    }

    private void GameWin()
    {
        gameActive = false;
        statusText.text = "You Win!";
    }

    private void GameOver()
    {
        gameActive = false;
        statusText.text = "Game Over!";
    }

    private void UpdateUI()
    {
        scoreText.text = "Score: " + score + " / " + targetScore;
        float timeLeft = Mathf.Max(0, roundTime - (Time.time - roundStartTime));
        timerText.text = "Time: " + timeLeft.ToString("F1") + "s";
    }
}
