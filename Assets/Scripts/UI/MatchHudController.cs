using UnityEngine;
using UnityEngine.UI;

namespace WorldCricket
{
    /// <summary>Runtime score overlay. Assign a MatchManager; UI can be replaced by authored prefabs later.</summary>
    public sealed class MatchHudController : MonoBehaviour
    {
        [SerializeField] private MatchManager matchManager;
        [SerializeField] private string teamAName = "HOME";
        [SerializeField] private string teamBName = "AWAY";
        [SerializeField] private Canvas targetCanvas;

        private Text scoreText;
        private Text oversText;
        private Text targetText;
        private Text stateText;
        private Image panel;

        private void Awake()
        {
            BuildHudIfRequired();
        }

        private void OnEnable()
        {
            if (matchManager == null) return;
            matchManager.ScoreChanged += OnScoreChanged;
            matchManager.StateChanged += OnStateChanged;
            matchManager.TargetChanged += OnTargetChanged;
            matchManager.MatchResult += OnMatchResult;
            Refresh();
        }

        private void OnDisable()
        {
            if (matchManager == null) return;
            matchManager.ScoreChanged -= OnScoreChanged;
            matchManager.StateChanged -= OnStateChanged;
            matchManager.TargetChanged -= OnTargetChanged;
            matchManager.MatchResult -= OnMatchResult;
        }

        private void BuildHudIfRequired()
        {
            if (targetCanvas == null)
            {
                GameObject canvasObject = new GameObject("Match HUD Canvas", typeof(RectTransform),
                    typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
                targetCanvas = canvasObject.GetComponent<Canvas>();
                targetCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
                CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
                scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
                scaler.referenceResolution = new Vector2(1920f, 1080f);
                scaler.matchWidthOrHeight = 0.5f;
            }

            if (scoreText != null) return;
            GameObject panelObject = new GameObject("Score Panel", typeof(RectTransform), typeof(Image));
            panelObject.transform.SetParent(targetCanvas.transform, false);
            RectTransform panelRect = panelObject.GetComponent<RectTransform>();
            panelRect.anchorMin = new Vector2(0.5f, 1f);
            panelRect.anchorMax = new Vector2(0.5f, 1f);
            panelRect.pivot = new Vector2(0.5f, 1f);
            panelRect.anchoredPosition = new Vector2(0f, -24f);
            panelRect.sizeDelta = new Vector2(780f, 112f);
            panel = panelObject.GetComponent<Image>();
            panel.color = new Color(0.025f, 0.045f, 0.075f, 0.88f);

            scoreText = CreateText(panelRect, "Score", new Vector2(0f, -10f),
                new Vector2(760f, 48f), 34, FontStyle.Bold, TextAnchor.MiddleCenter);
            oversText = CreateText(panelRect, "Overs", new Vector2(0f, -57f),
                new Vector2(250f, 32f), 22, FontStyle.Normal, TextAnchor.MiddleCenter);
            targetText = CreateText(panelRect, "Target", new Vector2(0f, -57f),
                new Vector2(250f, 32f), 22, FontStyle.Bold, TextAnchor.MiddleRight);
            stateText = CreateText(panelRect, "State", new Vector2(0f, -57f),
                new Vector2(250f, 32f), 18, FontStyle.Normal, TextAnchor.MiddleLeft);
            SetHorizontalAnchors(oversText.rectTransform, 0.5f, 0.5f, new Vector2(-255f, 0f));
            SetHorizontalAnchors(targetText.rectTransform, 0.5f, 0.5f, new Vector2(255f, 0f));
            SetHorizontalAnchors(stateText.rectTransform, 0.5f, 0.5f, new Vector2(-255f, 0f));
        }

        private static Text CreateText(RectTransform parent, string objectName, Vector2 position,
            Vector2 size, int fontSize, FontStyle style, TextAnchor alignment)
        {
            GameObject textObject = new GameObject(objectName, typeof(RectTransform), typeof(Text));
            textObject.transform.SetParent(parent, false);
            RectTransform rect = textObject.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.5f, 1f);
            rect.anchorMax = new Vector2(0.5f, 1f);
            rect.pivot = new Vector2(0.5f, 1f);
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
            Text text = textObject.GetComponent<Text>();
            text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            text.fontSize = fontSize;
            text.fontStyle = style;
            text.alignment = alignment;
            text.color = Color.white;
            text.raycastTarget = false;
            return text;
        }

        private static void SetHorizontalAnchors(RectTransform rect, float min, float max, Vector2 position)
        {
            rect.anchorMin = new Vector2(min, 1f);
            rect.anchorMax = new Vector2(max, 1f);
            rect.anchoredPosition = position;
        }

        private void Refresh()
        {
            if (matchManager == null || scoreText == null) return;
            OnScoreChanged(matchManager.Runs, matchManager.Wickets, matchManager.LegalBalls);
            OnStateChanged(matchManager.State);
            OnTargetChanged(matchManager.Target);
        }

        private void OnScoreChanged(int runs, int wickets, int balls)
        {
            if (scoreText == null || matchManager == null) return;
            string battingTeam = matchManager.BattingTeamIndex == 0 ? teamAName : teamBName;
            scoreText.text = battingTeam + "   " + runs + "/" + wickets;
            oversText.text = "OVERS  " + matchManager.OversText;
        }

        private void OnTargetChanged(int target)
        {
            if (targetText != null)
                targetText.text = target > 0 ? "TARGET  " + target : string.Empty;
        }

        private void OnStateChanged(MatchState state)
        {
            if (stateText != null) stateText.text = state.ToString().ToUpperInvariant();
        }

        private void OnMatchResult(int result)
        {
            if (stateText == null) return;
            stateText.text = result == -2 ? "MATCH DRAWN" :
                result == -1 ? "MATCH TIED" :
                (result == 0 ? teamAName : teamBName) + " WIN";
        }
    }
}