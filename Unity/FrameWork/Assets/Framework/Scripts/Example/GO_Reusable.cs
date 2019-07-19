using UnityEngine;

public class GO_Reusable : ReusableObject {
    protected override void OnSpawn(params object[] args) {
        Debug.Log("spawn go");
        transform.SetParent(GameObject.Find("GameObject").transform);
    }

    protected override void OnUnspawn() {
        Debug.Log("unspawn go");
    }
}