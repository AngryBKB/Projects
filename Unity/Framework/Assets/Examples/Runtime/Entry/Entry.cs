using System.Collections;
using Framework.Core;
using UnityEngine;

namespace Examples
{
    public class Entry : MonoBehaviour
    {
        private IEnumerator Start()
        {
            yield return Game.Instance.StartGame();
            yield return GameEntry.procedure.Change<InitProcedure>();
        }
    }
}