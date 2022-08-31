using System.Collections;
using DG.Tweening;

namespace Framework.Core
{
    public class SceneOperation : Operation
    {
        public Scene current { get; private set; }
        public Scene scene { get; private set; }

        public SceneOperation(Scene current, Scene scene)
        {
            this.current = current;
            this.scene = scene;
        }

        internal IEnumerator Load()
        {
            if (current != null)
            {
                yield return current.Leave();
            }

            DOTween.KillAll();
            yield return GameEntry.resource.UnloadUnusedAssets();

            yield return scene.Enter();
            isDone = true;
        }
    }
}