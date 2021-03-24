using System.Collections.Generic;
using Framework.Core;

namespace Framework.Battle
{
    public class Battle : Singleton<Battle>
    {
        public int frame;
        public readonly List<UnitBase> units = new List<UnitBase>();
        public readonly Dictionary<int, List<int>> actions = new Dictionary<int, List<int>>();

        private Battle()
        {
            
        }
        
        public void Create(int id)
        {
            Object.Init();
            BattleUtil.Init();
            var config = ConfigManager.Instance.GetConfigByID<BattleConfig>(id);
            foreach (var unitId in config.units)
            {
                var unit = BattleUtil.CreateUnit(unitId);
                units.Add(unit);
            }
        }

        public void Action()
        {
            
        }

        public void Update()
        {
            ++frame;
            Object.Update();
        }

        public override void Dispose()
        {
            Object.Clear();
            BattleUtil.Clear();
            units.Clear();
        }
    }
}