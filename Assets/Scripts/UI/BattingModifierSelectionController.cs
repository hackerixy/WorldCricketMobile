using UnityEngine;
using UnityEngine.UI;

namespace WorldCricket
{
    public sealed class BattingModifierSelectionController : MonoBehaviour
    {
        [SerializeField] private BattingInputController battingInput;
        [SerializeField] private Button groundedButton;
        [SerializeField] private Button loftedButton;
        [SerializeField] private Button advanceButton;
        [SerializeField] private Button defensiveButton;

        private void OnEnable()
        {
            if (groundedButton != null) groundedButton.onClick.AddListener(SelectGrounded);
            if (loftedButton != null) loftedButton.onClick.AddListener(SelectLofted);
            if (advanceButton != null) advanceButton.onClick.AddListener(SelectAdvance);
            if (defensiveButton != null) defensiveButton.onClick.AddListener(SelectDefensive);
        }

        private void OnDisable()
        {
            if (groundedButton != null) groundedButton.onClick.RemoveListener(SelectGrounded);
            if (loftedButton != null) loftedButton.onClick.RemoveListener(SelectLofted);
            if (advanceButton != null) advanceButton.onClick.RemoveListener(SelectAdvance);
            if (defensiveButton != null) defensiveButton.onClick.RemoveListener(SelectDefensive);
        }

        public void SelectGrounded() { SetModifier(BattingModifier.Grounded); }
        public void SelectLofted() { SetModifier(BattingModifier.Lofted); }
        public void SelectAdvance() { SetModifier(BattingModifier.Advance); }
        public void SelectDefensive() { SetModifier(BattingModifier.Defensive); }

        private void SetModifier(BattingModifier modifier)
        {
            if (battingInput != null) battingInput.SetModifier(modifier);
        }
    }
}