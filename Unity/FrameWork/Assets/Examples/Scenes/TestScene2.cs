using System.Collections;
using Framework.Core;
using UnityEngine;

public class TestScene2 : Scene {
    public override IEnumerator Enter() {
        yield return base.Enter();
        Log.Debug("enter test scene2");
    }

    public override void Update() {
        base.Update();
    }

    public override IEnumerator Leave() {
        Log.Debug("Leave test scene2");
        return base.Leave();
    }
}