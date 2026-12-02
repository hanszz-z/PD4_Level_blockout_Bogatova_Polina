using UnityEngine;

public class DeliveryZone : MonoBehaviour
{
    public GameObject winText;

    private bool completed = false;

    void Start()
    {
        if (winText != null)
        {
            winText.SetActive(false);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (completed) return;

        PlayerInventory inventory =
            other.GetComponentInParent<PlayerInventory>();

        if (inventory == null) return;

        if (inventory.CoresCollected >= inventory.CoresNeeded)
        {
            completed = true;

            if (winText != null)
            {
                winText.SetActive(true);
            }
        }
        else
        {
            Debug.Log("You need more energy cores!");
        }
    }
}