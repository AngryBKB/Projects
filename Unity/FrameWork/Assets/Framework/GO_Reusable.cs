using UnityEngine;

public class GO_Reusable : ReusableObject {
    public override void OnSpawn() {
        Debug.Log("spawn go");
    }

    public override void OnUnspawn() {
        Debug.Log("unspawn go");
    }
}