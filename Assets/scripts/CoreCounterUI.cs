using UnityEngine;
using TMPro;

public class CoreCounterUI : MonoBehaviour
{
    public PlayerInventory inventory;
    public TMP_Text counterText;

    void Update()
    {
        if (inventory != null && counterText != null)
        {
            counterText.text =
                "ENERGY CORES: " +
                inventory.CoresCollected +
                "/" +
                inventory.CoresNeeded;
        }
    }
}