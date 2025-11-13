using Colossal.Entities;
using Colossal.Logging;
using Colossal.Serialization.Entities;
using Game;
using Game.Common;
using Game.Prefabs;
using Unity.Collections;
using Unity.Entities;

namespace GottaGoFast
{
    public partial class CitizenSpeedSystem : GameSystemBase
    {
        private static ILog log;
        private EntityQuery _citizenPrefabQuery;

        private PrefabSystem _prefabSystem;
        public static CitizenSpeedSystem Instance { get; private set; }
        
        /// <summary>
        /// Creates entity queries and prepares the system.
        /// </summary>
        protected override void OnCreate()
        {
            base.OnCreate();
            Instance = this;
            log = Mod.log;
            Enabled = true;
            
            _citizenPrefabQuery = SystemAPI
                .QueryBuilder()
                .WithAll<HumanData>()
                .Build();
            
            _prefabSystem = World.GetOrCreateSystemManaged<PrefabSystem>();
            log.Info("CitizenSpeedSystem created.");
        }

        protected override void OnGameLoadingComplete(Purpose purpose, GameMode mode)
        {
            base.OnGameLoadingComplete(purpose, mode);
            if (mode == GameMode.Game)
            {
                UpdateCitizenSpeed();
            }
        }

        public void UpdateCitizenSpeed()
        {
            var prefabs = _citizenPrefabQuery.ToEntityArray(Allocator.Temp);
            int prefabsUpdated = 0;
            foreach (var entity in prefabs)
            {
                if (EntityManager.TryGetComponent(entity, out HumanData humanData))
                {
                    if (Setting.Instance.Enable)
                    {
                        humanData.m_WalkSpeed = 16.666667f;
                        humanData.m_RunSpeed = 50f;
                    }
                    else
                    {
                        humanData.m_WalkSpeed = 1.6666667f;
                        humanData.m_RunSpeed = 5f;
                    }

                    EntityManager.SetComponentData(entity, humanData);
                    EntityManager.AddComponent<Updated>(entity);
                    log.Debug(
                        $"Updated citizen prefab {_prefabSystem.GetPrefabName(entity)} speed");
                    prefabsUpdated++;
                }
            }
            if (prefabsUpdated > 0)
                log.Info($"Updated speeds for {prefabsUpdated} citizen prefabs.");
        }

        private static string FormatSpeedLimit(float value)
        {
            // return first value with 2 decimal places, second value in km/h with no decimal places
            return $"{value:0.##} m/s ({value * 3.6:0} km/h)";
        }

        protected override void OnUpdate()
        {
            
        }
    }
}