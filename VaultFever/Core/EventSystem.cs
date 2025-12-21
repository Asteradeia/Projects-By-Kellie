using System;
using System.Collections.Generic;

namespace VaultFever.Core
{
    /// <summary>
    /// Types of events that can occur in the game.
    /// </summary>
    public enum GameEventType
    {
        CombatStart,
        CombatEnd,
        RoomEntered,
        PuzzleSolved,
        ItemCollected,
        StoryTrigger,
        DialogueStart,
        DialogueEnd,
        PlayerDeath,
        GameSaved,
        GameLoaded
    }

    /// <summary>
    /// Event data container for game events.
    /// </summary>
    public class GameEvent
    {
        public GameEventType Type { get; set; }
        public object? Data { get; set; }
        public DateTime Timestamp { get; set; }

        public GameEvent(GameEventType type, object? data = null)
        {
            Type = type;
            Data = data;
            Timestamp = DateTime.Now;
        }
    }

    /// <summary>
    /// Centralized event system using the Observer pattern.
    /// Allows different game systems to communicate without tight coupling.
    /// </summary>
    public class EventSystem
    {
        private static EventSystem? _instance;
        private readonly Dictionary<GameEventType, List<Action<GameEvent>>> _listeners;
        private readonly Queue<GameEvent> _eventQueue;

        /// <summary>
        /// Singleton instance of the EventSystem.
        /// </summary>
        public static EventSystem Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new EventSystem();
                }
                return _instance;
            }
        }

        private EventSystem()
        {
            _listeners = new Dictionary<GameEventType, List<Action<GameEvent>>>();
            _eventQueue = new Queue<GameEvent>();
            
            // Initialize listener lists for all event types
            foreach (GameEventType eventType in Enum.GetValues(typeof(GameEventType)))
            {
                _listeners[eventType] = new List<Action<GameEvent>>();
            }
        }

        /// <summary>
        /// Subscribe to a specific event type.
        /// </summary>
        /// <param name="eventType">The type of event to listen for</param>
        /// <param name="listener">Callback function to invoke when event occurs</param>
        public void Subscribe(GameEventType eventType, Action<GameEvent> listener)
        {
            if (!_listeners[eventType].Contains(listener))
            {
                _listeners[eventType].Add(listener);
            }
        }

        /// <summary>
        /// Unsubscribe from a specific event type.
        /// </summary>
        /// <param name="eventType">The type of event to stop listening for</param>
        /// <param name="listener">The callback function to remove</param>
        public void Unsubscribe(GameEventType eventType, Action<GameEvent> listener)
        {
            if (_listeners[eventType].Contains(listener))
            {
                _listeners[eventType].Remove(listener);
            }
        }

        /// <summary>
        /// Trigger an event immediately, notifying all subscribers.
        /// </summary>
        /// <param name="gameEvent">The event to trigger</param>
        public void TriggerEvent(GameEvent gameEvent)
        {
            if (_listeners.ContainsKey(gameEvent.Type))
            {
                foreach (var listener in _listeners[gameEvent.Type])
                {
                    listener?.Invoke(gameEvent);
                }
            }
        }

        /// <summary>
        /// Queue an event to be processed later.
        /// </summary>
        /// <param name="gameEvent">The event to queue</param>
        public void QueueEvent(GameEvent gameEvent)
        {
            _eventQueue.Enqueue(gameEvent);
        }

        /// <summary>
        /// Process all queued events.
        /// Call this once per game update/frame.
        /// </summary>
        public void ProcessEvents()
        {
            while (_eventQueue.Count > 0)
            {
                var gameEvent = _eventQueue.Dequeue();
                TriggerEvent(gameEvent);
            }
        }

        /// <summary>
        /// Clear all event listeners. Useful for testing or resetting the game.
        /// </summary>
        public void ClearAllListeners()
        {
            foreach (var eventType in _listeners.Keys)
            {
                _listeners[eventType].Clear();
            }
        }

        /// <summary>
        /// Reset the event system singleton. Useful for testing.
        /// </summary>
        public static void Reset()
        {
            _instance = null;
        }
    }
}
