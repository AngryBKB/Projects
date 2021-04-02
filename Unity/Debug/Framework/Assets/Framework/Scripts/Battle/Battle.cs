using System.Collections.Generic;
using Framework.Core;

namespace Framework.Battle
{
    public class Battle
    {
        public static int frame;
        public static readonly List<UnitBase> units = new List<UnitBase>();
        public static readonly Dictionary<int, List<int>> actions = new Dictionary<int, List<int>>();

        public static void Init(int id)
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

        public static void Update()
        {
            ++frame;
            Object.Update();
        }

        public static void Dispose()
        {
            Object.Clear();
            BattleUtil.Clear();
            units.Clear();
        }
    }
}