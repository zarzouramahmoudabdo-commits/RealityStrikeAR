using UnityEngine;

namespace RealityStrike.UI
{
    /// <summary>Title screen shown while the game starts.</summary>
    public sealed class SplashScreen : UiScreen
    {
        protected override void Build(RectTransform content)
        {
            RectTransform column = UiFactory.CreateVertical("Column", content, 30f, 60, TextAnchor.MiddleCenter);
            UiFactory.Stretch(column);
            UiFactory.CreateLabel(column, "app_title", UiTheme.FontTitle, UiTheme.Cyan, false);
            UiFactory.CreateLabel(column, "app_tagline", UiTheme.FontBody, UiTheme.TextDim, false);
        }
    }
}
