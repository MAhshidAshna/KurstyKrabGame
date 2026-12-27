
using UnityEngine;

public class PlayerInteraction : MonoBehaviour
{
    public float interactionRadius = 1.2f;

    public FridgeUI fridgeUI;

    private StationInteractable nearestStation;
    private PlayerInventory inventory;

    void Start()
    {
        inventory = GetComponent<PlayerInventory>();

        if (inventory == null)
        {
            Debug.LogError("PlayerInventory is missing on Player!");
        }
    }

    void Update()
    {
        FindNearestStation();

        if (Input.GetKeyDown(KeyCode.E))
        {
            if (nearestStation == null || inventory == null)
                return;

            if (nearestStation.stationType ==
                StationInteractable.StationType.Fridge)
            {
                if (fridgeUI != null)
                {
                    fridgeUI.Open();
                }
                else
                {
                    Debug.LogError("Fridge UI is not connected!");
                }
            }
            else
            {
                nearestStation.Interact(inventory);
            }
        }
    }

    void FindNearestStation()
    {
        Collider2D[] nearbyObjects =
            Physics2D.OverlapCircleAll(
                transform.position,
                interactionRadius
            );

        nearestStation = null;

        float closestDistance = Mathf.Infinity;

        foreach (Collider2D obj in nearbyObjects)
        {
            StationInteractable station =
                obj.GetComponentInParent<StationInteractable>();

            if (station == null)
                continue;

            float distance = Vector2.Distance(
                transform.position,
                station.transform.position
            );

            if (distance < closestDistance)
            {
                closestDistance = distance;
                nearestStation = station;
            }
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;

        Gizmos.DrawWireSphere(
            transform.position,
            interactionRadius
        );
    }
}
