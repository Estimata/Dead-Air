using UnityEngine;
using System;

public class GameState: MonoBehaviour
{
    public enum State
    {
        Standby,
        Playing,
        Stopped,
        Win,
        Lose
    }

    public static State CurrentState = State.Standby;

    public static event Action<State> StateChanged;
    
    public void SetState(State newState)
    {
        if (CurrentState == newState)
            return;

        CurrentState = newState;
        StateChanged?.Invoke(CurrentState);
    }

    public void ReturnStandby() => SetState(State.Standby);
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