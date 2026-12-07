using UnityEngine;
using UnityEngine.UI;

namespace WorldCricket
{
    /// <summary>Lets the practice scene switch between T20, ODI and Test rules.</summary>
    public sealed class MatchModeSelectionController : MonoBehaviour
    {
        [SerializeField] private CricketPracticeMatchFlow practiceFlow;
        [SerializeField] private MatchRulesProfile t20Rules;
        [SerializeField] private MatchRulesProfile odiRules;
        [SerializeField] private MatchRulesProfile testRules;
        [SerializeField] private Button t20Button;
        [SerializeField] private Button odiButton;
        [SerializeField] private Button testButton;

        private void OnEnable()
        {
            if (t20Button != null) t20Button.onClick.AddListener(SelectT20);
            if (odiButton != null) odiButton.onClick.AddListener(SelectODI);
            if (testButton != null) testButton.onClick.AddListener(SelectTest);
        }

        private void OnDisable()
        {
            if (t20Button != null) t20Button.onClick.RemoveListener(SelectT20);
            if (odiButton != null) odiButton.onClick.RemoveListener(SelectODI);
            if (testButton != null) testButton.onClick.RemoveListener(SelectTest);
        }

        public void SelectT20() { Select(t20Rules); }
        public void SelectODI() { Select(odiRules); }
        public void SelectTest() { Select(testRules); }

        private void Select(MatchRulesProfile rules)
        {
            if (practiceFlow != null && rules != null)
                practiceFlow.SelectMatchFormat(rules);
        }
    }
}