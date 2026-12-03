using UnityEngine;
using System;

public class Searchable : MonoBehaviour, IInteractable
{
    public event Action Searched;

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
                Searched?.Invoke();

                NotificationManager.Instance.CreateNotification("Kamu tidak menemukan apa-apa");

                break;

            case Item.Misc:
                _isInteractedWith = true;
                Searched?.Invoke();

                NotificationManager.Instance.CreateNotification("Kamu menemukan Item yang tidak berguna");

                break;

            case Item.Antidote:
                if (_interactor.TryGetComponent<AntidoteInventory>(out var antidoteHandler)) {
                    if (!antidoteHandler.IsAntidoteFull()) {
                        antidoteHandler.AddAntidote();
                        
                        _isInteractedWith = true;
                        Searched?.Invoke();

                        NotificationManager.Instance.CreateNotification("Kamu mendapatkan Antidot");
                    } else {
                        StopInteraction(_interactor);

                        NotificationManager.Instance.CreateNotification("Kamu tidak dapat membawa lebih banyak Antidot");
                    }
                }

                break;

            case Item.QuestItem:
                _isInteractedWith = true;
                if (_interactor.TryGetComponent<QuestItemHandler>(out var questItemHandler)) {
                    questItemHandler.ObtainQuestItem();
                }

                Searched?.Invoke();
                PopupManager.Instance.ShowPopup("Kamu menemukan Item yang bisa digunakan untuk membuka jalan keluar");

                break;
        }

        if (_isInteractedWith) Destroy(_floatingSign);
    }

    public bool IsHeldItemQuestItem() {
        return _heldItem == Item.QuestItem;
    }
}
