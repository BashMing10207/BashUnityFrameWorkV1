using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

namespace KineticKarma
{
    public class BattleUIManager : MonoBehaviour
    {
        public static BattleUIManager Instance { get; private set; }

        [Header("Turn Display")]
        public Text TurnStatusText;
        public GameObject TurnPanel;

        [Header("Unit Info")]
        public GameObject UnitInfoPanel;
        public Text UnitNameText;
        public Text HpText;
        public Text ApText;
        public Text CurrentSkillText;

        [Header("Skill Buttons")]
        public Transform SkillButtonRoot;
        public GameObject SkillButtonPrefab;
        private List<Button> instantiatedSkillButtons = new List<Button>();
        private List<SkillBase> currentSkills = new List<SkillBase>();

        [Header("Turn Controls")]
        public Button EndTurnButton;

        [Header("Interaction Menu")]
        public GameObject RadialMenuPanel;
        public Transform RadialButtonRoot;
        public GameObject RadialButtonPrefab;

        private void Awake()
        {
            if (Instance == null) Instance = this;
            else Destroy(gameObject);

            if (EndTurnButton != null)
            {
                EndTurnButton.onClick.AddListener(OnEndTurnClicked);
            }
        }

        private void OnEndTurnClicked()
        {
            if (TurnStateManager.Instance != null)
            {
                TurnStateManager.Instance.EndTurn();
            }
        }

        private void Start()
        {
            if (UnitInfoPanel != null) UnitInfoPanel.SetActive(false);
            if (TurnPanel != null) TurnPanel.SetActive(true);
            if (RadialMenuPanel != null) RadialMenuPanel.SetActive(false);
        }

        public void UpdateTurnDisplay(TurnOwner owner, TurnPhase phase = TurnPhase.Planning)
        {
            if (TurnStatusText != null)
            {
                string stateStr = "";
                switch (phase)
                {
                    case TurnPhase.Upkeep: stateStr = "INITIALIZING..."; break;
                    case TurnPhase.Planning: stateStr = owner == TurnOwner.Player ? "YOUR TURN" : "ENEMY THINKING..."; break;
                    case TurnPhase.Simulation: stateStr = "EXECUTING..."; break;
                    case TurnPhase.Settling: stateStr = "SIMULATING..."; break;
                    case TurnPhase.Resolution: stateStr = "RESOLVING..."; break;
                }

                TurnStatusText.text = stateStr;
                TurnStatusText.color = owner == TurnOwner.Player ? Color.cyan : Color.red;
            }

            if (EndTurnButton != null)
            {
                EndTurnButton.gameObject.SetActive(owner == TurnOwner.Player && phase == TurnPhase.Planning);
            }
        }

        public void ShowRadialMenu(KineticUnit actor, KineticUnit target, List<InteractionCommand> commands)
        {
            if (RadialMenuPanel == null) return;

            RadialMenuPanel.SetActive(true);
            RadialMenuPanel.transform.position = Camera.main.WorldToScreenPoint(target.transform.position + Vector3.up * 1f);

            foreach (Transform child in RadialButtonRoot) Destroy(child.gameObject);

            foreach (var cmd in commands)
            {
                var btnObj = Instantiate(RadialButtonPrefab, RadialButtonRoot);
                var btn = btnObj.GetComponent<Button>();
                var text = btnObj.GetComponentInChildren<Text>();
                if (text != null) text.text = cmd.CommandName;

                btn.onClick.AddListener(() =>
                {
                    InteractionManager.Instance.ExecuteCommand(cmd, actor, target);
                    RadialMenuPanel.SetActive(false);
                });
            }
        }

        public void ShowUnitInfo(KineticUnit unit)
        {
            if (unit == null)
            {
                if (UnitInfoPanel != null) UnitInfoPanel.SetActive(false);
                return;
            }

            if (UnitInfoPanel != null) UnitInfoPanel.SetActive(true);
            if (UnitNameText != null) UnitNameText.text = unit.name;
            UpdateUnitStats(unit);
            
            if (SkillButtonRoot != null && SkillButtonPrefab != null)
            {
                foreach (Transform child in SkillButtonRoot) Destroy(child.gameObject);
                instantiatedSkillButtons.Clear();
                currentSkills.Clear();
                
                var skillModule = unit.GetComponent<SkillModule>();
                if (skillModule != null)
                {
                    foreach (var skill in skillModule.Skills)
                    {
                        var btnObj = Instantiate(SkillButtonPrefab, SkillButtonRoot);
                        var btn = btnObj.GetComponent<Button>();
                        var text = btnObj.GetComponentInChildren<Text>();
                        if (text != null) text.text = $"{skill.SkillName} ({skill.APCost})";
                        
                        instantiatedSkillButtons.Add(btn);
                        currentSkills.Add(skill);

                        btn.onClick.AddListener(() => {
                            if (TurnStateManager.Instance != null && TurnStateManager.Instance.Commander != null)
                            {
                                TurnStateManager.Instance.Commander.SelectSkill(skill);
                                UpdateSkillSelectionUI(skill);
                            }
                        });
                    }
                }
                
                if (ActionCoordinator.Instance != null)
                {
                    UpdateSkillSelectionUI(ActionCoordinator.Instance.SelectedSkill);
                }
            }
        }

        public void UpdateSkillSelectionUI(SkillBase selectedSkill)
        {
            if (CurrentSkillText != null)
            {
                CurrentSkillText.text = $"Selected: {selectedSkill?.SkillName ?? "None"}";
            }

            for (int i = 0; i < instantiatedSkillButtons.Count; i++)
            {
                var colors = instantiatedSkillButtons[i].colors;
                if (currentSkills[i] == selectedSkill)
                {
                    colors.normalColor = Color.yellow;
                    colors.selectedColor = Color.yellow;
                    colors.highlightedColor = Color.yellow;
                    colors.pressedColor = Color.yellow;
                }
                else
                {
                    colors.normalColor = Color.white;
                    colors.selectedColor = Color.white;
                    colors.highlightedColor = Color.gray;
                    colors.pressedColor = Color.white;
                }
                instantiatedSkillButtons[i].colors = colors;
            }
        }

        public void UpdateUnitStats(KineticUnit unit)
        {
            if (unit == null) return;
            if (HpText != null) HpText.text = $"HP: {unit.HpStat?.Current.ToString("F0") ?? "0"}";
            if (ApText != null) ApText.text = $"AP: {unit.CurrentAP:F1} / {unit.MaxAP:F1}";
        }

        public void HideUnitInfo()
        {
            if (UnitInfoPanel != null) UnitInfoPanel.SetActive(false);
        }
    }
}
