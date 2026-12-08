using UnityEngine;
using UnityEngine.Events;

public class InteractableItem : MonoBehaviour
{
    [Header("Item Settings")]
    public string itemName = "Aktivoitava kohde";
    public AudioClip interactSound;
    public bool destroyOnInteract = true;
    public bool destroyParent = false; // Uusi valinta Inspectoriin
    public InventoryItemData itemData;

    [Header("Activation Events")]
    public UnityEvent onInteractAction;

    private bool isAlreadyInteracted = false;

    public void Interact(Player player)
    {
        if (destroyOnInteract && isAlreadyInteracted) return;
        isAlreadyInteracted = true;

        if (interactSound != null)
        {
            AudioSource.PlayClipAtPoint(interactSound, transform.position, 1f);
        }

        if (itemData != null && player != null)
        {
            player.AddItemToInventory(itemData);
        }

        if (onInteractAction != null)
        {
            onInteractAction.Invoke();
        }

        if (destroyOnInteract)
        {
            // Jos destroyParent on valittu ja parent löytyy, tuhotaan se
            if (destroyParent && transform.parent != null)
            {
                Destroy(transform.parent.gameObject);
            }
            else
            {
                Destroy(gameObject);
            }
        }
    }
}
