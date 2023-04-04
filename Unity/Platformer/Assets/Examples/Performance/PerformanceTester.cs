using UnityEngine;

namespace Platformer.Example.Performance
{
    public class PerformanceTester : MonoBehaviour
    {
        [Range(0, 5000)]
        public int spawnCount = 1000;

        public CharacterMovement characterPrefab;

        private void Start()
        {
            var charsPerRow = Mathf.CeilToInt(Mathf.Sqrt(spawnCount));
            var firstPos = charsPerRow * 2f * 0.5f * -Vector3.one;
            firstPos.y = 0f;

            for (var i = 0; i < spawnCount; i++)
            {
                var row = i / charsPerRow;
                var col = i % charsPerRow;

                var pos = firstPos + Vector3.right * row * 2f + Vector3.forward * col * 2f;

                var newChar = GameHelper.Instantiate(characterPrefab);
                newChar.SetPosition(pos);
            }
        }
    }
}