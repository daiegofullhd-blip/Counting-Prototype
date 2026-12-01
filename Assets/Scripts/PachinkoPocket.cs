using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public class PachinkoPocket : MonoBehaviour
{
    [SerializeField] private int points = 10;

    public int Points => points;

    public void Configure(int value)
    {
        points = value;
    }

    private void OnTriggerEnter(Collider other)
    {
        PachinkoBall ball = other.GetComponent<PachinkoBall>();
        if (ball != null)
        {
            ball.Resolve(points);
        }
    }
}
