using System.Collections;
using DG.Tweening;
using Framework.Core;
using UnityEngine;

namespace Examples.Launcher
{
    public class ExampleLauncher : Framework.Core.Launcher
    {
#pragma warning disable CS0414
        [SerializeField]
        private string patches = "Patches/AssemblyContainer.asset";
#pragma warning restore CS0414

        [SerializeField]
        private string entry = "Prefabs/GameEntry.prefab";

        protected override IEnumerator Start()
        {
            DOTween.Init();
            yield return base.Start();
        }

        protected override IEnumerator StartGame()
        {
#if !UNITY_EDITOR
            AssemblyHotHelper.LoadHot(patches);
#endif

            var asset = Assets.current.LoadAsset<GameObject>(entry);
            asset.Instantiate();
            asset.Release();
            yield break;
        }
    }
}