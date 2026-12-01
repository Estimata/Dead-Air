using UnityEngine;

public class Searchable : MonoBehaviour, IInteractable
{
    [SerializeField] private GameObject _floatingSign;
    [SerializeField] private InteractionProgressHandler _progressHandler;
    private Item _heldItem = Item.None;
    private GameObject _interactor;
    private bool _isInteractedWith = false;

    public void SetItem(Item item) {
        _heldItem = item;
    }

    void Update()
    {
        if (_isInteractedWith) return;
        if (_progressHandler.IsFinished()) PickItem();
    }

    public void Interact(GameObject interactor) {
        if (_isInteractedWith) return;
        _interactor = interactor;
        _progressHandler.StartProgressing();
    }

    public void StopInteraction(GameObject interactor) {
        _progressHandler.StopProgressing();
    }

    private void PickItem()
    {
        if (!_progressHandler.IsFinished()) return;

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
                if (_interactor.TryGetComponent<AntidoteInventory>(out var antidoteHandler)) {
                    if (!antidoteHandler.IsAntidoteFull()) {
                        antidoteHandler.AddAntidote();
                        
                        _isInteractedWith = true;

                        // notify they find antidote
                        Debug.Log("You got an Antidote");
                    } else {
                        StopInteraction(_interactor);

                        // notify they can't carry more antidotes
                        Debug.Log("You can't carry more Antidotes");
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
