using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace WorldCricket
{
    /// <summary>Landscape title-to-match onboarding: title, format, teams, XI, then gameplay.</summary>
    public sealed class CricketFrontEndFlow : MonoBehaviour
    {
        [SerializeField] private MatchModeSelectionController modeSelection;
        [SerializeField] private CricketPracticeMatchFlow practiceFlow;
        [SerializeField] private RectTransform root;
        private readonly string[] teams = { "INDIA", "AUSTRALIA", "ENGLAND", "PAKISTAN", "NEW ZEALAND", "SOUTH AFRICA" };
        private readonly string[] roles = { "WK", "BAT", "BAT", "BAT", "AR", "AR", "BOWL", "BOWL", "BOWL", "BOWL", "BOWL" };
        private readonly string[] names = { "A. Keeper", "R. Sharma", "V. Kohli", "S. Iyer", "H. Pandya", "R. Jadeja", "J. Bumrah", "M. Shami", "K. Yadav", "M. Siraj", "A. Singh" };
        private readonly List<Button> lineupButtons = new List<Button>();\n        private readonly List<GameObject> gameplayUi = new List<GameObject>();
        private readonly bool[] selected = { true, true, true, true, true, true, true, true, true, true, true };
        private GameObject titlePanel, modePanel, teamPanel, squadPanel;
        private Text subtitle;
        private int mode;
        private int homeTeam;
        private int awayTeam = 1;

        private void Start()
        {
            if (root == null) root = GetComponentInChildren<Canvas>().GetComponent<RectTransform>();
            BuildPanels();
            Show(titlePanel);
        }

        private void BuildPanels()
        {
            titlePanel = Panel("TITLE");
            Label(titlePanel.transform, "WORLD CRICKET", 64, new Vector2(0, 175), new Vector2(1200, 110));
            Label(titlePanel.transform, "THE GAME IS YOURS", 24, new Vector2(0, 105), new Vector2(700, 55));
            ButtonUI(titlePanel.transform, "TAP TO START", new Vector2(0, -90), new Vector2(420, 82), () => Show(modePanel));

            modePanel = Panel("SELECT GAME MODE");
            Header(modePanel, "SELECT GAME MODE", "Choose your format");
            ButtonUI(modePanel.transform, "QUICK MATCH  •  T20", new Vector2(0, 85), new Vector2(560, 76), () => { mode = 0; Show(teamPanel); });
            ButtonUI(modePanel.transform, "ONE DAY INTERNATIONAL", new Vector2(0, -5), new Vector2(560, 76), () => { mode = 1; Show(teamPanel); });
            ButtonUI(modePanel.transform, "TEST MATCH", new Vector2(0, -95), new Vector2(560, 76), () => { mode = 2; Show(teamPanel); });
            ButtonUI(modePanel.transform, "BACK", new Vector2(-500, -390), new Vector2(180, 58), () => Show(titlePanel));

            teamPanel = Panel("TEAM SELECT");
            Header(teamPanel, "CHOOSE YOUR TEAMS", "Select your team and your opponent");
            subtitle = Label(teamPanel.transform, "", 30, new Vector2(0, 80), new Vector2(900, 55));
            ButtonUI(teamPanel.transform, "◀ YOUR TEAM ▶", new Vector2(-250, -25), new Vector2(360, 90), () => { homeTeam = (homeTeam + 1) % teams.Length; UpdateTeams(); });
            ButtonUI(teamPanel.transform, "◀ OPPONENT ▶", new Vector2(250, -25), new Vector2(360, 90), () => { awayTeam = (awayTeam + 1) % teams.Length; if (awayTeam == homeTeam) awayTeam = (awayTeam + 1) % teams.Length; UpdateTeams(); });
            ButtonUI(teamPanel.transform, "CONTINUE TO SQUAD", new Vector2(0, -160), new Vector2(430, 76), () => { BuildSquadRows(); Show(squadPanel); });
            ButtonUI(teamPanel.transform, "BACK", new Vector2(-500, -390), new Vector2(180, 58), () => Show(modePanel));

            squadPanel = Panel("SQUAD SELECT");
            Header(squadPanel, "MATCH SQUAD", "Select your playing XI • tap a player to include or leave out");
            ButtonUI(squadPanel.transform, "BACK", new Vector2(-500, -390), new Vector2(180, 58), () => Show(teamPanel));
            ButtonUI(squadPanel.transform, "START MATCH", new Vector2(420, -390), new Vector2(300, 64), StartMatch);
        }

        private void BuildSquadRows()
        {
            foreach (Transform child in squadPanel.transform)
                if (child.name.StartsWith("PlayerRow")) Destroy(child.gameObject);
            lineupButtons.Clear();
            for (int i = 0; i < names.Length; i++)
            {
                int index = i;
                float y = 145 - i * 42;
                Button b = ButtonUI(squadPanel.transform, "", new Vector2(0, y), new Vector2(680, 38),
                    () => { selected[index] = !selected[index]; UpdateLineupButton(index); });
                b.name = "PlayerRow" + i;
                lineupButtons.Add(b);
                UpdateLineupButton(i);
            }
        }

        private void UpdateLineupButton(int index)
        {
            if (index < 0 || index >= lineupButtons.Count) return;
            Text t = lineupButtons[index].GetComponentInChildren<Text>();
            if (t != null) t.text = (selected[index] ? "✓  " : "＋  ") + names[index] + "     •     " + roles[index];
        }

        private void StartMatch()
        {
            int count = 0;
            for (int i = 0; i < selected.Length; i++) if (selected[i]) count++;
            if (count != 11) { Header(squadPanel, "SELECT EXACTLY 11 PLAYERS", "Your playing XI currently has " + count + " players"); return; }
            if (modeSelection != null)
            {
                if (mode == 0) modeSelection.SelectT20();
                else if (mode == 1) modeSelection.SelectODI();
                else modeSelection.SelectTest();
            }
            Show(null);
        }

        private void UpdateTeams()
        {
            if (subtitle != null) subtitle.text = teams[homeTeam] + "     VS     " + teams[awayTeam];
        }

        private void Show(GameObject panel)
        {
            titlePanel.SetActive(panel == titlePanel);
            modePanel.SetActive(panel == modePanel);
            teamPanel.SetActive(panel == teamPanel);
            squadPanel.SetActive(panel == squadPanel);
            if (panel == teamPanel) UpdateTeams();
        }

        private GameObject Panel(string name)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(root, false);
            RectTransform r = go.GetComponent<RectTransform>();
            r.anchorMin = Vector2.zero; r.anchorMax = Vector2.one; r.offsetMin = Vector2.zero; r.offsetMax = Vector2.zero;
            Image bg = go.GetComponent<Image>(); bg.color = new Color(0.025f, 0.07f, 0.09f, 0.96f);
            return go;
        }

        private void Header(GameObject panel, string title, string hint)
        {
            foreach (Transform child in panel.transform)
                if (child.name == "ScreenHeader") Destroy(child.gameObject);
            GameObject group = new GameObject("ScreenHeader", typeof(RectTransform));
            group.transform.SetParent(panel.transform, false);
            Label(group.transform, title, 42, new Vector2(0, 205), new Vector2(1100, 72));
            Label(group.transform, hint, 20, new Vector2(0, 158), new Vector2(1100, 44));
        }

        private Text Label(Transform parent, string value, int size, Vector2 position, Vector2 dimensions)
        {
            GameObject go = new GameObject("Label", typeof(RectTransform), typeof(Text));
            go.transform.SetParent(parent, false);
            Text t = go.GetComponent<Text>(); t.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            t.text = value; t.fontSize = size; t.color = Color.white; t.alignment = TextAnchor.MiddleCenter;
            RectTransform r = t.rectTransform; r.anchorMin = r.anchorMax = new Vector2(.5f, .5f); r.anchoredPosition = position; r.sizeDelta = dimensions;
            return t;
        }

        private Button ButtonUI(Transform parent, string value, Vector2 position, Vector2 dimensions, UnityEngine.Events.UnityAction action)
        {
            GameObject go = new GameObject("MenuButton", typeof(RectTransform), typeof(Image), typeof(Button));
            go.transform.SetParent(parent, false);
            Image image = go.GetComponent<Image>(); image.color = new Color(.12f, .31f, .29f, 1f);
            Button button = go.GetComponent<Button>(); button.onClick.AddListener(action);
            RectTransform r = go.GetComponent<RectTransform>(); r.anchorMin = r.anchorMax = new Vector2(.5f, .5f); r.anchoredPosition = position; r.sizeDelta = dimensions;
            Text text = Label(go.transform, value, 22, Vector2.zero, dimensions - new Vector2(20, 8));
            text.fontStyle = FontStyle.Bold;
            return button;
        }
    }
}