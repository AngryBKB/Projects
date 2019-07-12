using UnityEngine;

public class GO_Reusable : ReusableObject {
    public override void OnSpawn() {
        Debug.Log("spawn go");
        transform.SetParent(GameObject.Find("GameObject").transform);
    }

    public override void OnUnspawn() {
        Debug.Log("unspawn go");
    }
}