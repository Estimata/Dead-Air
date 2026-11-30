using UnityEngine;

public class Searchable : MonoBehaviour, IInteractable
{
    private Item _heldItem;

    public void SetItem(Item item) {
        _heldItem = item;
    }

    public void Interact(GameObject interactor) {
        switch (_heldItem) {
            case Item.None:
                // notify they find nothing
                Debug.Log("You got nothing");

                break;

            case Item.Misc:
                // notify they find something useless
                Debug.Log("You got a Miscellaneous Item");

                break;

            case Item.Antidote:
                if (interactor.TryGetComponent<AntidoteInventory>(out var antidoteHandler)) {
                    if (!antidoteHandler.IsAntidoteFull()) {
                        antidoteHandler.AddAntidote();

                        // notify they find antidote
                        Debug.Log("You got an Antidote");
                    } else {
                        // notify they can't bring anymore antitode
                        Debug.Log("You can't hold anymore Antidote");

                    }
                }

                break;

            case Item.QuestItem:
                // notify they find the quest item

                break;
        }
    }
}
