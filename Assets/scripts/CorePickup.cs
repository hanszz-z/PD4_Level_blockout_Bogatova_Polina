using UnityEngine;

public class CorePickup : MonoBehaviour
{
    public float pickupDistance = 3f;
    public Camera playerCamera;

    private PlayerInventory inventory;

    void Start()
    {
        inventory = FindObjectOfType<PlayerInventory>();

        if (playerCamera == null)
            Debug.LogError("Player Camera is not assigned!");

        if (inventory == null)
            Debug.LogError("PlayerInventory not found!");
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            TryPickup();
        }
    }

    void TryPickup()
    {
        if (playerCamera == null || inventory == null)
            return;

        Collider[] nearbyObjects = Physics.OverlapSphere(
            playerCamera.transform.position,
            pickupDistance
        );

        foreach (Collider col in nearbyObjects)
        {
            CorePickup core = col.GetComponentInParent<CorePickup>();

            if (core != this)
                continue;

            Vector3 direction =
                col.bounds.center - playerCamera.transform.position;

            if (direction.sqrMagnitude > 0.001f)
            {
                float angle = Vector3.Angle(
                    playerCamera.transform.forward,
                    direction
                );

                if (angle > 35f)
                    continue;
            }

            inventory.CoresCollected++;

            Debug.Log("Cores: " + inventory.CoresCollected
                + "/" + inventory.CoresNeeded);

            gameObject.SetActive(false);

            return;
        }
    }
}