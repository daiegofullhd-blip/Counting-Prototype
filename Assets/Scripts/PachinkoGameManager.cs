using TMPro;
using UnityEngine;

public class PachinkoGameManager : MonoBehaviour
{
    [SerializeField] private int totalBalls = 20;
    [SerializeField] private TMP_Text countText;
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text ballsLeftText;
    [SerializeField] private TMP_Text finalText;
    [SerializeField] private GameObject completionPanel;
    [SerializeField] private PachinkoLauncher launcher;

    private int ballsLaunched;
    private int ballsResolved;
    private int count;
    private int score;
    private bool gameComplete;

    public int TotalBalls => totalBalls;
    public int BallsLaunched => ballsLaunched;
    public int BallsResolved => ballsResolved;
    public int Count => count;
    public int Score => score;
    public int BallsLeft => Mathf.Max(0, totalBalls - ballsLaunched);
    public bool IsGameComplete => gameComplete;

    private void Awake()
    {
        ResetGame();
    }

    public bool TryRegisterLaunch()
    {
        if (gameComplete || ballsLaunched >= totalBalls)
        {
            return false;
        }

        ballsLaunched++;
        RefreshHud();
        return true;
    }

    public void RegisterResult(PachinkoBall ball, int points)
    {
        if (ball == null || !ball.TryMarkResolved())
        {
            return;
        }

        ballsResolved++;
        if (points > 0)
        {
            count++;
            score += points;
        }

        RefreshHud();
        Destroy(ball.gameObject);

        if (ballsLaunched == totalBalls && ballsResolved >= totalBalls)
        {
            CompleteGame();
        }
    }

    public void ResetGame()
    {
        Time.timeScale = 1f;
        foreach (PachinkoBall ball in FindObjectsByType<PachinkoBall>(FindObjectsSortMode.None))
        {
            if (Application.isPlaying)
            {
                Destroy(ball.gameObject);
            }
            else
            {
                DestroyImmediate(ball.gameObject);
            }
        }

        ballsLaunched = 0;
        ballsResolved = 0;
        count = 0;
        score = 0;
        gameComplete = false;
        if (completionPanel != null)
        {
            completionPanel.SetActive(false);
        }

        if (launcher != null)
        {
            launcher.ResetLauncher();
        }

        RefreshHud();
    }

    private void CompleteGame()
    {
        gameComplete = true;
        if (finalText != null)
        {
            finalText.text = $"FINAL SCORE  {score}\nBALLS COUNTED  {count} / {totalBalls}";
        }

        if (completionPanel != null)
        {
            completionPanel.SetActive(true);
        }
    }

    private void RefreshHud()
    {
        if (countText != null) countText.text = $"COUNT  {count}";
        if (scoreText != null) scoreText.text = $"SCORE  {score}";
        if (ballsLeftText != null) ballsLeftText.text = $"BALLS LEFT  {BallsLeft}";
    }
}
