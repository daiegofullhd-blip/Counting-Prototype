using UnityEngine;

[RequireComponent(typeof(Rigidbody), typeof(SphereCollider))]
public class PachinkoBall : MonoBehaviour
{
    [SerializeField] private float maxLifetime = 20f;
    [SerializeField] private float lostY = -11f;

    private PachinkoGameManager gameManager;
    private float bornAt;
    private bool resolved;

    public bool IsResolved => resolved;

    private void Awake()
    {
        bornAt = Time.time;
    }

    public void Initialize(PachinkoGameManager manager)
    {
        gameManager = manager;
        bornAt = Time.time;
    }

    public bool TryMarkResolved()
    {
        if (resolved) return false;
        resolved = true;
        return true;
    }

    public void Resolve(int points)
    {
        if (gameManager != null)
        {
            gameManager.RegisterResult(this, points);
        }
    }

    private void Update()
    {
        if (!resolved && gameManager != null && (transform.position.y < lostY || Time.time - bornAt > maxLifetime))
        {
            Resolve(0);
        }
    }
}
