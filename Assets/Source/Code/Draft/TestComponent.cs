using Source.Code.Core.Attributes;
using Source.Code.Core.Components;
using Source.Code.Core.Console;
using Source.Code.Core.Services;
using UnityEngine;

namespace Source.Code.Draft
{
    public class TestComponent: GameEntity
    {
        [ConsoleField("testField")] [ReadOnlyField] [SerializeField] private int _testField = 10;
        
        protected override void Awake()
        {
            //EntityLifecycleTest();
            Debug.Log("Before console command = "+_testField);
            ConsolePrivateFieldChange();
            Debug.Log("After console command = "+_testField);
            
        }

        private void EntityLifecycleTest()
        {
            GameEntity testEntity = new GameObject().AddComponent<GameEntity>();
            Debug.Log("[TEST_1] Create first instance");
            testEntity.CustomID = "";
            var customIdForTest = "test_id";
            testEntity.CustomID = customIdForTest;
            Debug.Log($"Entity with name ${testEntity.transform.name} id = {testEntity.EntityId} ");
            Debug.Log($"Entity with name ${testEntity.transform.name} CustomId = {testEntity.CustomID} ");
            
            Debug.Log("[TEST_2] Create second instance");
            GameEntity testEntity2 = new GameObject().AddComponent<GameEntity>();
            testEntity2.CustomID = customIdForTest;
            testEntity2.DestroyEntity();
            
            Debug.Log("[TEST_3] Parsing instance");
            GameEntityRegistry.TryGet(customIdForTest, out var searchInstanceByCustomId);
            Debug.Log($"Entity with customId ${customIdForTest} id = {searchInstanceByCustomId.EntityId} ");
            var guid = searchInstanceByCustomId.EntityId;
            GameEntityRegistry.TryGet(guid, out var searchInstanceById);
            Debug.Log($"Entity with Id ${guid} customId = {searchInstanceById.CustomID} ");
            testEntity.DestroyEntity();
            Debug.Log("is alive = " + testEntity.IsAlive);
            Debug.Log(GameEntityRegistry.TryGet(customIdForTest, out var  bds_1).ToString());
            Debug.Log(GameEntityRegistry.TryGet(guid, out var bds_2).ToString());
        }

        private void ConsolePrivateFieldChange()
        {
            var customId = "consoleTestEntity";
            var consoleField = "testField";
            this.CustomID = customId;
            if(GameEntityRegistry.TryGet(customId, out var entity))
            {
                var resolver = new ConsoleFieldResolver();
                resolver.TrySetField(entity, consoleField, "12");
            }
        }
    }
}
