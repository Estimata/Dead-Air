using UnityEngine;

public class Searchable : MonoBehaviour, IInteractable
{
    [SerializeField] private GameObject _floatingSign;
    private Item _heldItem = Item.None;
    private bool _isInteractedWith = false;

    public void SetItem(Item item) {
        _heldItem = item;
    }

    public void Interact(GameObject interactor) {
        if (_isInteractedWith) return;

        switch (_heldItem) {
            case Item.None:
                _isInteractedWith = true;

                // notify they find nothing
                Debug.Log("You got nothing");

                break;

            case Item.Misc:
                _isInteractedWith = true;

                // notify they find something useless
                Debug.Log("You got a Miscellaneous Item");

                break;

            case Item.Antidote:
                if (interactor.TryGetComponent<AntidoteInventory>(out var antidoteHandler)) {
                    if (!antidoteHandler.IsAntidoteFull()) {
                        antidoteHandler.AddAntidote();
                        
                        _isInteractedWith = true;

                        // notify they find antidote
                        Debug.Log("You got an Antidote");
                    } else {
                        // notify they can't bring anymore antitode
                        Debug.Log("You can't hold anymore Antidote");

                    }
                }

                break;

            case Item.QuestItem:
                _isInteractedWith = true;

                // notify they find the quest item
                Debug.Log("You got a Quest Item");
                break;
        }

        if (_isInteractedWith) Destroy(_floatingSign);
    }
}
