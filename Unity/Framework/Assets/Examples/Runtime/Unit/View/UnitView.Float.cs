using Framework.Core.Game;

namespace Examples
{
    public partial class UnitView
    {
        public UIFloat uiFloat { get; private set; }

        public void SetUIFloat(UIFloat ui)
        {
            uiFloat = ui;
            uiFloat.SetTarget(cachedTransform.Find("Follow"));

            var text = uiFloat.transform.Find("XText").GetComponent<XTextMeshProUGUI>();
            text.text = unit.userName;
        }
    }
}