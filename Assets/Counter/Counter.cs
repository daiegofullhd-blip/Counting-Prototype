using UnityEngine;
using UnityEngine.UI;

public class Counter : MonoBehaviour
{
    public Text CounterText;

    private int count;

    public int Count => count;

    private void Start()
    {
        count = 0;
        RefreshText();
    }

    private void OnTriggerEnter(Collider other)
    {
        // The supplied exercise counts the falling rigidbody spheres that
        // actually enter the box, not static walls or unrelated triggers.
        if (other.attachedRigidbody == null)
        {
            return;
        }

        count++;
        RefreshText();
    }

    private void RefreshText()
    {
        if (CounterText != null)
        {
            CounterText.text = "Count : " + count;
        }
    }
}
