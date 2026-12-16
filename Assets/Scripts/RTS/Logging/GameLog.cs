using System;
using System.Collections.Generic;
using RTS.Events;
using TMPro;
using UnityEngine;

namespace RTS.Logging
{
    public class GameLog : MonoBehaviour
    {
        [SerializeField] private TMP_Text logText;
        [SerializeField, Min(1)] private int maxLines = 5;

        private readonly Queue<string> messages = new();
        
        private void OnEnable()
        {
            CombatEvents.OnDamageDealt += LogCombatEvent;
            GameLogEvents.OnMessageLogged += AddMessage;
        }

        private void OnDisable()
        {
            CombatEvents.OnDamageDealt -= LogCombatEvent;
            GameLogEvents.OnMessageLogged -= AddMessage;
        }

        private void Start()
        {
            if (logText != null)
                logText.text = "";
        }

        private void LogCombatEvent(CombatEventData data)
        {
            AddMessage($"{data.AttackerName} deals {data.Damage} damage to {data.TargetName}.");
            if (data.IsFatal)
                AddMessage($"{data.TargetName} is destroyed by {data.AttackerName}.");
        }

        private void AddMessage(string message)
        {
            if (logText == null)
                return;
            
            messages.Enqueue(message);
            while (messages.Count > maxLines)
                messages.Dequeue();
            
            logText.text = string.Join("\n", messages);
        }
    }
}