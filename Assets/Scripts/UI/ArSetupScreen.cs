using System;
using UnityEngine;
using UnityEngine.UI;
using RealityStrike.AR;

namespace RealityStrike.UI
{
    /// <summary>Shows the camera permission / ARCore check result and lets the player retry.</summary>
    public sealed class ArSetupScreen : UiScreen
    {
        public event Action RetryRequested;
        public event Action BackRequested;

        private LocalizedLabel statusLabel;
        private Button retryButton;

        protected override void Build(RectTransform content)
        {
            RectTransform column = UiFactory.CreateVertical("Column", content, UiTheme.Spacing, UiTheme.Padding, TextAnchor.MiddleCenter);
            UiFactory.Stretch(column);

            UiFactory.CreateLabel(column, "setup_title", UiTheme.FontHeader, UiTheme.Cyan, false);
            UiFactory.CreateSpacer(column, 1f);

            statusLabel = UiFactory.CreateLabel(column, "setup_checking", UiTheme.FontBody, UiTheme.TextPrimary, false);
            UiFactory.SetSize(statusLabel.gameObject, -1f, 220f, -1f, -1f);

            UiFactory.CreateSpacer(column, 1f);
            retryButton = UiFactory.CreateButton(column, "setup_retry", () =>
            {
                if (RetryRequested != null)
                {
                    RetryRequested();
                }
            }, UiTheme.Green, UiTheme.ButtonHeight);
            retryButton.gameObject.SetActive(false);

            UiFactory.CreateButton(column, "common_back", () =>
            {
                if (BackRequested != null)
                {
                    BackRequested();
                }
            }, UiTheme.Orange, UiTheme.ButtonHeight);
        }

        /// <summary>Updates the message and retry button for the given check result.</summary>
        public void ShowReadiness(ArReadiness readiness)
        {
            string key;
            bool canRetry;
            switch (readiness)
            {
                case ArReadiness.PermissionDenied:
                    key = "ar_permission";
                    canRetry = true;
                    break;
                case ArReadiness.Unsupported:
                    key = "ar_unsupported";
                    canRetry = false;
                    break;
                case ArReadiness.NeedsInstall:
                    key = "setup_needs_install";
                    canRetry = true;
                    break;
                default:
                    key = "setup_checking";
                    canRetry = false;
                    break;
            }

            statusLabel.SetKey(key);
            retryButton.gameObject.SetActive(canRetry);
        }
    }
}
