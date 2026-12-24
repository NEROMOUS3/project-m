using System;
using Source.Code.Core.Attributes;
using Source.Code.Core.Services;
using UnityEngine;
using static System.String;

namespace Source.Code.Core.Components
{
    public class GameEntity : MonoBehaviour
    {
        [ReadOnlyField] [SerializeField] private string _currentGuid;
        [ReadOnlyField] [SerializeField] private string _currentCustomID;
        private string _customId;
        private bool _isDestroyByManualCall;

        public Guid EntityId { get; private set; }

        public string CustomID
        {
            get => _customId;
            set => SetCustomId(value);
        }

        public bool IsAlive { get; private set; }

        protected virtual void Awake()
        {
            RegisterNewEntity();
        }

        private void RegisterNewEntity()
        {
            EntityId = Guid.NewGuid();
            _currentGuid = EntityId.ToString();
            GameEntityRegistry.Register(this);
            IsAlive = true;
        }

        protected void OnDestroy()
        {
            if (_isDestroyByManualCall) return;
            HandleDestroy();
        }

        public virtual void DestroyEntity()
        {
            _isDestroyByManualCall = true;
            HandleDestroy();
            Destroy(gameObject);
        }

        protected virtual void HandleDestroy()
        {
            IsAlive = false;
            UnregisterEntity();
        }

        private void UnregisterEntity()
        {
            Debug.Log("UNREGISTER");
            GameEntityRegistry.Unregister(this);
            if (!ValidateLine(CustomID)) return;
            GameEntityRegistry.UnregisterByCustomId(this);
        }

        private void SetCustomId(string customId)
        {
            if (!ValidateLine(customId))
            {
                Debug.Log($"Custom id = {customId} is not valid!");
                return;
            }

            if (string.Equals(CustomID, customId))
            {
                return;
            }

            if (GameEntityRegistry.TryGet(customId, out var registeredInstance))
            {
                Debug.Log(
                    $"Custom id = {customId} already registered on object with name = {registeredInstance.transform.name} and id ={registeredInstance.EntityId}");
            }

            if (GameEntityRegistry.TryGet(CustomID, out var entity))
            {
                GameEntityRegistry.UnregisterByCustomId(entity);
            }

            _customId = customId;
            _currentCustomID = CustomID;
            GameEntityRegistry.RegisterByCustomId(this);
        }

        private bool ValidateLine(string line)
        {
            return !(IsNullOrWhiteSpace(line) || IsNullOrEmpty(line));
        }
    }
}