using System.Collections.Generic;

namespace Framework.Battle
{
    public class ProjectileManager : Singleton<ProjectileManager>
    {
        private readonly List<ProjectileData> datas = new List<ProjectileData>();

        public void CreateLinearProjectile()
        {
            var data = new ProjectileData {mode = ProjectileMode.Linear};
            data.Init();
            datas.Add(data);
        }

        public void CreateTrackingProjectile()
        {
            var data = new ProjectileData {mode = ProjectileMode.Tracking};
            data.Init();
            datas.Add(data);
        }

        protected override void OnUpdate()
        {
            for (int i = 0; i < datas.Count; i++)
            {
                var data = datas[i];
                data.Update();
                if (data.isDestroyed)
                {
                    data.Destory();
                    datas.RemoveAt(i);
                    --i;
                }
            }
        }

        protected override void OnDestroy()
        {
            datas.Clear();
            base.OnDestroy();
        }
    }
}