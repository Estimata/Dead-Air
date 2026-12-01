using UnityEngine;
using System;

public class GameState: MonoBehaviour
{
    public enum State
    {
        Standby,
        Playing,
        Stopped,
        GameOver
    }

    public State Current = State.Standby;

    public static event Action<State> StateChanged;

    public void SetState(State newState)
    {
        if (Current == newState)
            return;

        Current = newState;
        StateChanged?.Invoke(Current);
    }

    private void OnPopupOpened() => SetState(State.Stopped);
    private void OnPopupClosed() => SetState(State.Playing);

    void OnEnable()
    {
        PopupManager.Instance.PopupOpened += OnPopupOpened;
        PopupManager.Instance.PopupClosed += OnPopupClosed;
    }

    void OnDisable()
    {
        PopupManager.Instance.PopupOpened -= OnPopupOpened;
        PopupManager.Instance.PopupClosed -= OnPopupClosed;
    }
}