using UnityEngine;

public class LoadingPanel : Panel {
    private XText text;

    protected override void OnInit() {
        text = transform.Find("Text").GetComponent<XText>();
        StartCoroutine(Zip.Decompress(@"F:\Projects\Unity\FrameWork\AssetBundles\AssetBundles.zip",
            Application.persistentDataPath + "/AssetBundle",
            (unzipSize, totalSize) => {
                float progress = (float) unzipSize / totalSize * 100;
                text.text = progress.ToString("00.00") + "%";

                if (unzipSize == totalSize) {
                    UIManager.Instance.CloseUI(UIType.Loading);
                    SceneManager.Instance.LoadScene(new TestScene());
                }
            }));
    }
}