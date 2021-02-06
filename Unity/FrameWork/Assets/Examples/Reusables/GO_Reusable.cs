using Framework.Core;
using UnityEngine;
using SceneManager = UnityEngine.SceneManagement.SceneManager;

public class GO_Reusable : ReusableObject {
    protected override void OnSpawn(params object[] args) {
        //Debug.Log("spawn go " + args[0]);
        //transform.SetParent(UIManager.Instance.uiRoot.canvas.transform);
        transform.localScale = Vector3.one;
        transform.localPosition = (Vector3) args[0];
    }

    protected override void OnUnspawn() {
//        Debug.Log("unspawn go");
        SceneManager.LoadScene("1");
    }
}