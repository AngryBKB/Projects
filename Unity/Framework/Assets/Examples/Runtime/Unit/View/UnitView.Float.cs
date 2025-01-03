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
            uiFloat.Setup();

            var text = uiFloat.transform.Find("XText").GetComponent<XText>();
            text.text = unit.userName;
        }
    }
}