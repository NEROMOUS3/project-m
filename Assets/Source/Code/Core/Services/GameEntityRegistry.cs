using System;
using System.Collections.Generic;
using Source.Code.Core.Components;
using UnityEngine;

namespace Source.Code.Core.Services
{
    public static class GameEntityRegistry
    {
        private static readonly Dictionary<Guid, GameEntity> _objectsByGuid = new();
        private static readonly Dictionary<string, GameEntity> _objectsByCustomId = new();

        public static void Register(GameEntity instance)
        {
            if (instance == null)
                return;

            if (!_objectsByGuid.TryAdd(instance.EntityId, instance))
            {
                Debug.LogWarning(
                    $"Object with ID {instance.EntityId} is already registered."
                );
            }
        }

        public static bool RegisterByCustomId(GameEntity instance)
        {
            if (instance == null || instance.CustomID == null)
                return false;

            if (_objectsByCustomId.TryAdd(instance.CustomID, instance)) return true;
            Debug.LogWarning(
                $"Object with Custom ID {instance.CustomID} is already registered."
            );
            return false;
        }

        public static void Unregister(GameEntity instance)
        {
            if (instance == null)
                return;

            if (_objectsByGuid.TryGetValue(instance.EntityId, out var registeredObject)
                && registeredObject == instance)
            {
                _objectsByGuid.Remove(instance.EntityId);
            }
        }

        public static void UnregisterByCustomId(GameEntity instance)
        {
            if (instance == null || instance.CustomID == null)
                return;
            
            if (_objectsByCustomId.TryGetValue(instance.CustomID, out var registeredObject)
                && registeredObject == instance)
            {
                _objectsByCustomId.Remove(instance.CustomID);
            }
        }

        public static bool TryGet(Guid id, out GameEntity instance)
        {
            return _objectsByGuid.TryGetValue(id, out instance)
                   && instance != null;
        }

        public static bool TryGet(string id, out GameEntity instance)
        {
            if (id != null) 
                return _objectsByCustomId.TryGetValue(id, out instance) && instance != null;
            
            instance = null;
            return false;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Reset()
        {
            _objectsByGuid.Clear();
            _objectsByCustomId.Clear();
        }
    }
}