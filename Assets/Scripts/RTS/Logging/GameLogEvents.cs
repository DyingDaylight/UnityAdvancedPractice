using System;

public class GameLogEvents
{
    public static event Action<string> OnMessageLogged;

    public static void RaiseMessageLogged(string message)
    {
        OnMessageLogged?.Invoke(message);
    }
}