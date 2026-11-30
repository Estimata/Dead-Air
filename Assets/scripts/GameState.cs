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

    public static State Current = State.Standby;

    public static event Action<State> OnStateChanged;

    public static void SetState(State newState)
    {
        if (Current == newState)
            return;

        Current = newState;
        OnStateChanged?.Invoke(Current);
    }
}