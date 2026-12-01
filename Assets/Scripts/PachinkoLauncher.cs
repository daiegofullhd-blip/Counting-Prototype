using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class PachinkoLauncher : MonoBehaviour
{
    [SerializeField] private PachinkoGameManager gameManager;
    [SerializeField] private PachinkoBall ballPrefab;
    [SerializeField] private Transform spawnPoint;
    [SerializeField] private float moveSpeed = 8f;
    [SerializeField] private float minX = -6.2f;
    [SerializeField] private float maxX = 6.2f;
    [SerializeField] private bool automaticDrop = true;
    [SerializeField] private float automaticStartDelay = 0.75f;
    [SerializeField] private float automaticDropInterval = 0.65f;

    private Vector3 initialPosition;
    private float nextAutomaticDropTime;

    private void Awake()
    {
        initialPosition = transform.position;
        ScheduleAutomaticDrop(automaticStartDelay);
    }

    private void Update()
    {
        float horizontal = 0f;
        bool launchPressed = false;
        bool restartPressed = false;

#if ENABLE_INPUT_SYSTEM
        Keyboard keyboard = Keyboard.current;
        if (keyboard != null)
        {
            if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed) horizontal -= 1f;
            if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed) horizontal += 1f;
            launchPressed = keyboard.spaceKey.wasPressedThisFrame;
            restartPressed = keyboard.rKey.wasPressedThisFrame;
        }
#else
        horizontal = Input.GetAxisRaw("Horizontal");
        launchPressed = Input.GetKeyDown(KeyCode.Space);
        restartPressed = Input.GetKeyDown(KeyCode.R);
#endif

        Vector3 position = transform.position;
        position.x = Mathf.Clamp(position.x + horizontal * moveSpeed * Time.deltaTime, minX, maxX);
        transform.position = position;

        if (launchPressed)
        {
            LaunchBall();
            ScheduleAutomaticDrop(automaticDropInterval);
        }

        if (automaticDrop && Time.time >= nextAutomaticDropTime)
        {
            LaunchBall();
            ScheduleAutomaticDrop(automaticDropInterval);
        }

        if (restartPressed && gameManager != null)
        {
            gameManager.ResetGame();
        }
    }

    public bool LaunchBall()
    {
        if (ballPrefab == null)
        {
            ballPrefab = Resources.Load<PachinkoBall>("PachinkoBall");
        }

        if (gameManager == null || ballPrefab == null || spawnPoint == null)
        {
            Debug.LogError($"Pachinko launcher is not configured. Manager={gameManager != null}, Ball={ballPrefab != null}, Spawn={spawnPoint != null}");
            return false;
        }

        if (!gameManager.TryRegisterLaunch())
        {
            return false;
        }

        PachinkoBall ball = Instantiate(ballPrefab, spawnPoint.position, Quaternion.identity);
        ball.Initialize(gameManager);
        return true;
    }

    public void ResetLauncher()
    {
        if (initialPosition != Vector3.zero)
        {
            transform.position = initialPosition;
        }

        ScheduleAutomaticDrop(automaticStartDelay);
    }

    private void ScheduleAutomaticDrop(float delay)
    {
        nextAutomaticDropTime = Time.time + Mathf.Max(0.05f, delay);
    }
}
