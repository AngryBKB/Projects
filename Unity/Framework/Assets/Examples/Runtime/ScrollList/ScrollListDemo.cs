using System.Collections;
using System.Collections.Generic;
using Framework.Core;
using Framework.Core.Game;
using Framework.Logger;
using UnityEngine;
using UnityEngine.UI;

namespace Examples
{
    public class ScrollListDemo : MonoBehaviour, IScrollListProvider
    {
        public ScrollList scrollList;
        public GameObject prefab1;
        public GameObject prefab2;

        [SerializeField]
        private int count = 50;
        
        [SerializeField]
        private int jump;

        private List<UIOperation> loadingUI = new List<UIOperation>();
        private OpenUIPipeline openUIPipeline = new OpenUIPipeline();
        
        private void Start()
        {
            scrollList.provider = this;
            scrollList.RefillItems(count, jump);

            StartCoroutine(LoadUI());
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Q))
            {
                //scrollList.ScrollTo(3);
                scrollList.RefillItems(20);
                scrollList.ScrollTo(scrollList.GetContent().anchoredPosition);
            }
            else if (Input.GetKeyDown(KeyCode.W))
            {
                var layoutType = scrollList.GetLayoutType();
                if (layoutType == ScrollList.LayoutType.Horizontal)
                {
                    scrollList.ScrollTo(new Vector2(2134, 0));
                }
                else if (layoutType == ScrollList.LayoutType.Vertical)
                {
                    scrollList.ScrollTo(new Vector2(0, 2134));
                }
                else if (layoutType == ScrollList.LayoutType.Grid)
                {
                    scrollList.ScrollTo(new Vector2(2134, 2134));
                }
            }
            else if (Input.GetKeyDown(KeyCode.A))
            {
                scrollList.SetItemPrefab(prefab1);
            }
            else if (Input.GetKeyDown(KeyCode.S))
            {
                scrollList.SetItemPrefab(prefab2);
            }
            else if (Input.GetKeyDown(KeyCode.I) && scrollList.GetLayoutType() != ScrollList.LayoutType.Horizontal)
            {
                var scrollRect = scrollList.GetScrollRect();
                scrollRect.horizontal = true;
                scrollRect.vertical = false;
                
                var content = scrollList.GetContent();
                content.anchorMin = Vector2.zero;
                content.anchorMax = Vector2.up;
                content.sizeDelta = Vector2.zero;
                content.anchoredPosition = Vector2.zero;
                
                scrollList.SetLayoutType(ScrollList.LayoutType.Horizontal);
            }
            else if (Input.GetKeyDown(KeyCode.O) && scrollList.GetLayoutType() != ScrollList.LayoutType.Vertical)
            {
                var scrollRect = scrollList.GetScrollRect();
                scrollRect.horizontal = false;
                scrollRect.vertical = true;
                
                var content = scrollList.GetContent();
                content.anchorMin = Vector2.up;
                content.anchorMax = Vector2.one;
                content.sizeDelta = Vector2.zero;
                content.anchoredPosition = Vector2.zero;

                scrollList.SetLayoutType(ScrollList.LayoutType.Vertical);
            }
            else if (Input.GetKeyDown(KeyCode.P) && scrollList.GetLayoutType() != ScrollList.LayoutType.Grid)
            {
                var scrollRect = scrollList.GetScrollRect();
                scrollRect.horizontal = false;
                scrollRect.vertical = true;
                
                var content = scrollList.GetContent();
                content.anchorMin = Vector2.up;
                content.anchorMax = Vector2.up;
                content.sizeDelta = Vector2.zero;
                content.anchoredPosition = Vector2.zero;

                scrollList.SetLayoutType(ScrollList.LayoutType.Grid);
            }

            if (Input.GetKeyDown(KeyCode.J))
            {
                loadingUI.Add(new UIOperation(null));
            }
        }

        private IEnumerator LoadUI()
        {
            while (true)
            {
                if (loadingUI.Count > 0)
                {
                    Debug.LogErrorFormat("loadingUI start:{0}", Time.frameCount);
                    var ui = loadingUI[loadingUI.Count - 1];
                    yield return openUIPipeline.Start(ui);
                    Debug.LogErrorFormat("loadingUI end:{0}", Time.frameCount);
                    
                    loadingUI.RemoveAt(loadingUI.Count - 1);
                }
                
                if (!enabled)
                {
                    yield break;
                }
                
                yield return null;
            }
        }

        private class OpenUIPipeline
        {
            private List<UIPipeline> pipelines = new List<UIPipeline>();

            public OpenUIPipeline()
            {
                pipelines.Add(new OpenUIPipeline_Prepar());
                pipelines.Add(new OpenUIPipeline_LoadAsset());
                pipelines.Add(new OpenUIPipeline_Finish());
            }
            
            public IEnumerator Start(UIOperation operation)
            {
                foreach (var pipeline in pipelines)
                {
                    var result = pipeline.Start(operation);
                    while (!pipeline.isDone)
                    {
                        yield return result;
                    }
                }
            }
        }

        private abstract class UIPipeline
        {
            public bool isDone = false;
            public virtual IEnumerator Start(UIOperation operation)
            {
                Log.ErrorFormat("{0} pipeline run", GetType().FullName);
                isDone = true;
                yield break;
            }
        }
        
        private class OpenUIPipeline_Prepar : UIPipeline
        {

        }
        
        private class OpenUIPipeline_LoadAsset : UIPipeline
        {
            // public override IEnumerator Start(UIOperation operation)
            // {
            //     Log.Error("111111111");
            //     yield return null;
            //     
            //     Log.Error("222222222");
            //     yield return null;
            //     
            //     Log.Error("333333");
            //     isDone = true;
            // }
        }
        
        private class OpenUIPipeline_Finish : UIPipeline
        {
            
        }

        public void OnItemUpdate(int index, Transform tran)
        {
            tran.Find("text").GetComponent<Text>().text = StringUtility.ToString(index);

            // if (count - i < 10)
            // {
            //     count += 50;
            //     scrollList.RefreshCount(count);
            // }
        }

        public void OnItemRemove(int index, Transform tran)
        {
            Log.DebugFormat("remove:{0}", index);
        }
    }
}