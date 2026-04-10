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

        protected override IEnumerator Start()
        {
            yield return base.Start();
        }

        protected override IEnumerator StartGame()
        {
#if !UNITY_EDITOR
            AssemblyLoader.Load(patches);
#endif

            DOTween.Init();
            yield return GameApplication.Instance.StartGame();
        }
    }
}