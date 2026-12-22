using System;
using UnityEngine;
using UnityEngine.UI;
using SlotMachine.Animation;

namespace SlotMachine.Presentation
{
    /// <summary>
    /// Shared base for the two modal dialogs (win celebration and exit confirmation).
    /// Each one is a dimmed full screen backdrop plus the supplied popup panel, so it
    /// blocks clicks on the cabinet while it is open.
    /// </summary>
    public abstract class ModalDialog
    {
        protected readonly RectTransform Root;
        protected readonly RectTransform Panel;
        protected readonly SpriteLibrary Library;

        protected ModalDialog(Transform parent, SpriteLibrary library, string name)
        {
            Library = library;
            Root = UIFactory.CreateRect(name, parent);
            UIFactory.Stretch(Root);

            var backdrop = UIFactory.CreateImage("Backdrop", Root, library.White);
            UIFactory.Stretch(backdrop.rectTransform);
            backdrop.color = new Color(0f, 0f, 0f, 0.72f);
            backdrop.raycastTarget = true;

            var panelImage = UIFactory.CreateImage("Panel", Root, library.Load("Art/popup"));
            Panel = panelImage.rectTransform;
            UIFactory.Anchor(Panel, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), 840f, 424f, 0f, 0f);

            Root.gameObject.SetActive(false);
        }

        public bool IsOpen => Root.gameObject.activeSelf;

        public void Hide()
        {
            Root.gameObject.SetActive(false);
        }

        protected void ShowRoot()
        {
            Root.gameObject.SetActive(true);
            Root.SetAsLastSibling();
            Panel.localScale = Vector3.one * 0.85f;
            CoroutineHost.Instance.Run(Tween.Run(0.22f, t =>
            {
                if (Panel == null) return;
                Panel.localScale = Vector3.one * Mathf.LerpUnclamped(0.85f, 1f, Easing.OutBack(t, 1.4f));
            }));
        }

        /// <summary>Builds one of the YES / NO buttons from the supplied 2x3 button sheet.</summary>
        protected Button CreateYesNoButton(string name, float x, bool isYes, Action onClick)
        {
            int column = isYes ? 0 : 1;
            Sprite Frame(int row) => Library.LoadFrame("Art/yes_no", column, row, 2, 3);

            var rect = UIFactory.CreateRect(name, Panel);
            UIFactory.Anchor(rect, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), 250f, 112f, x, -140f);

            var image = rect.gameObject.AddComponent<Image>();
            image.sprite = Frame(0);
            image.raycastTarget = true;

            var button = rect.gameObject.AddComponent<Button>();
            button.targetGraphic = image;
            button.transition = Selectable.Transition.SpriteSwap;
            button.spriteState = new SpriteState
            {
                highlightedSprite = Frame(1),
                pressedSprite = Frame(2),
                disabledSprite = Frame(2)
            };
            button.onClick.AddListener(() => onClick());
            return button;
        }
    }

    /// <summary>Celebration popup shown after a paying spin.</summary>
    public sealed class WinPopupView : ModalDialog
    {
        private readonly Text _title;
        private readonly Text _amount;
        private readonly Text _detail;

        public WinPopupView(Transform parent, SpriteLibrary library) : base(parent, library, "WinPopup")
        {
            _title = UIFactory.CreateText("Title", Panel, "WIN", UITheme.FontTitle, UITheme.TextGold);
            UIFactory.Anchor(_title.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                720f, 60f, 0f, 108f);

            _amount = UIFactory.CreateText("Amount", Panel, "+0", UITheme.FontHuge, UITheme.TextWin);
            UIFactory.Anchor(_amount.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                720f, 110f, 0f, 10f);

            _detail = UIFactory.CreateText("Detail", Panel, string.Empty, UITheme.FontBody,
                UITheme.TextMuted);
            UIFactory.Anchor(_detail.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                720f, 50f, 0f, -58f);

            CreateYesNoButton("CollectButton", 0f, true, Hide);
        }

        public void Show(string title, int amount, string detail)
        {
            _title.text = title;
            _amount.text = "+" + amount;
            _detail.text = detail;
            ShowRoot();
        }
    }

    /// <summary>Exit confirmation, wired to the X button.</summary>
    public sealed class ConfirmDialogView : ModalDialog
    {
        private readonly Text _question;

        public ConfirmDialogView(Transform parent, SpriteLibrary library)
            : base(parent, library, "ConfirmDialog")
        {
            _question = UIFactory.CreateText("Question", Panel, "Leave the machine?", UITheme.FontTitle,
                UITheme.TextPrimary);
            UIFactory.Anchor(_question.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                720f, 120f, 0f, 60f);

            var note = UIFactory.CreateText("Note", Panel, "Your credits are kept for the next session.",
                UITheme.FontSmall, UITheme.TextMuted);
            UIFactory.Anchor(note.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                720f, 40f, 0f, 0f);

            CreateYesNoButton("YesButton", -150f, true, () =>
            {
                Hide();
                Application.Quit();
#if UNITY_EDITOR
                UnityEditor.EditorApplication.isPlaying = false;
#endif
            });

            CreateYesNoButton("NoButton", 150f, false, Hide);
        }

        public void Show(string question)
        {
            _question.text = question;
            ShowRoot();
        }
    }
}
