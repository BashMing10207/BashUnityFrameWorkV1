using UnityEngine;
using System.Collections.Generic;
using System.Collections;
using System.Linq;

namespace KineticKarma
{
    public enum TurnPhase
    {
        Upkeep,      // AP Recovery, Status Calculation
        Planning,    // Player Input / AI Decision
        Simulation,  // Initial Impulse Execution
        Settling,    // Observing Energy Dissipation
        Resolution   // Falling, Damage, Next Unit Transfer
    }

    public enum TurnOwner
    {
        Player,
        Enemy
    }

    public class TurnStateManager : MonoBehaviour
    {
        public static TurnStateManager Instance { get; private set; }

        [Header("References")]
        public CommanderController Commander;
        public List<KineticUnit> AllUnits = new List<KineticUnit>();
        public List<KineticUnit> PlayerUnits = new List<KineticUnit>();
        public List<KineticUnit> EnemyUnits = new List<KineticUnit>();

        [Header("Turn Config")]
        public float ForceSettleTimer = 10f; 
        public float SettleVelocityThreshold = 0.05f;
        
        public TurnPhase CurrentPhase { get; private set; }
        public TurnOwner CurrentOwner { get; private set; } = TurnOwner.Player;

        private int unitIndex = 0;
        private KineticUnit currentActiveUnit;

        private void Awake()
        {
            if (Instance == null) Instance = this;
            else Destroy(gameObject);
        }

        private void Start()
        {
            InitializeUnits();
            DetermineInitiative();
            SetPhase(TurnPhase.Upkeep);
        }

        private void InitializeUnits()
        {
            if (AllUnits.Count == 0)
            {
                AllUnits.AddRange(FindObjectsByType<KineticUnit>(FindObjectsSortMode.None));
            }
            
            PlayerUnits = AllUnits.Where(u => u.name.Contains("Player")).ToList();
            EnemyUnits = AllUnits.Where(u => !PlayerUnits.Contains(u)).ToList();
        }

        private void DetermineInitiative()
{
            // Initiative: DEX + d20
            AllUnits = AllUnits
                .OrderByDescending(u => u.GetModifiedDex() + Random.Range(1, 21))
                .ToList();

            if (TurnUIController.Instance != null)
            {
                TurnUIController.Instance.RefreshTurnOrder(AllUnits);
            }
        }

        public void SetPhase(TurnPhase nextPhase)
        {
            CurrentPhase = nextPhase;
            Debug.Log($"Turn Phase: {nextPhase} (Owner: {CurrentOwner})");

            if (BattleUIManager.Instance != null)
            {
                BattleUIManager.Instance.UpdateTurnDisplay(CurrentOwner, nextPhase);
            }

            // Camera Transitions
            UpdateCinematicCamera(nextPhase);

            switch (nextPhase)
            {
                case TurnPhase.Upkeep:
                    OnUpkeepPhase();
                    break;
                case TurnPhase.Planning:
                    OnPlanningPhase();
                    break;
                case TurnPhase.Simulation:
                    OnSimulationPhase();
                    break;
                case TurnPhase.Settling:
                    OnSettlingPhase();
                    break;
                case TurnPhase.Resolution:
                    OnResolutionPhase();
                    break;
            }
        }

        private void UpdateCinematicCamera(TurnPhase phase)
        {
            if (CinematicCameraManager.Instance == null) return;

            switch (phase)
            {
                case TurnPhase.Planning:
                    if (currentActiveUnit != null) CinematicCameraManager.Instance.ActivateActionFollow(currentActiveUnit.transform);
                    break;
                case TurnPhase.Simulation:
                    if (currentActiveUnit != null) CinematicCameraManager.Instance.ActivateActionFollow(currentActiveUnit.transform);
                    break;
                case TurnPhase.Settling:
                    CinematicCameraManager.Instance.ActivateOverview();
                    break;
            }
        }

        private void OnUpkeepPhase()
        {
            // Logic: In initiative-based system, we just take the next unit in AllUnits
            if (unitIndex >= AllUnits.Count)
            {
                unitIndex = 0;
                // Maybe re-roll initiative every "Round"?
                DetermineInitiative();
            }

            currentActiveUnit = AllUnits[unitIndex];
            CurrentOwner = currentActiveUnit.name.Contains("Player") ? TurnOwner.Player : TurnOwner.Enemy;

            // AP Recovery
            currentActiveUnit.CurrentAP = currentActiveUnit.MaxAP + currentActiveUnit.NextTurnAPModifier;
            currentActiveUnit.NextTurnAPModifier = 0; 
            
            var statusManager = currentActiveUnit.GetComponent<StatusManager>();
            if (statusManager != null) statusManager.Tick();

            SetPhase(TurnPhase.Planning);
        }

        private void OnPlanningPhase()
        {
            if (CurrentOwner == TurnOwner.Player)
            {
                Commander.enabled = true;
                Commander.Possess(currentActiveUnit);
            }
            else
            {
                Commander.enabled = false;
                StartCoroutine(EnemyAITurnRoutine());
            }
        }

        private void OnSimulationPhase()
        {
            Commander.enabled = false;
            SetPhase(TurnPhase.Settling);
        }

        private void OnSettlingPhase()
        {
            StartCoroutine(WaitForSettlement());
        }

        private void OnResolutionPhase()
        {
            Debug.Log("Settled. Processing Resolution...");
            
            if (currentActiveUnit != null)
            {
                currentActiveUnit.ProcessConservation();
            }

            if (VerticalLevelDirector.Instance != null)
            {
                VerticalLevelDirector.Instance.CheckForFalls();
            }

            // Cleanup dead units
            AllUnits.RemoveAll(u => u == null || u.CurrentState == UnitState.Dead);
            PlayerUnits.RemoveAll(u => u == null || u.CurrentState == UnitState.Dead);
            EnemyUnits.RemoveAll(u => u == null || u.CurrentState == UnitState.Dead);

            // Turn Transfer
            unitIndex++;
            var currentUnitList = (CurrentOwner == TurnOwner.Player) ? PlayerUnits : EnemyUnits;
            
            if (unitIndex >= currentUnitList.Count)
            {
                SwitchOwner();
            }

            SetPhase(TurnPhase.Upkeep);
        }

        private void SwitchOwner()
        {
            CurrentOwner = (CurrentOwner == TurnOwner.Player) ? TurnOwner.Enemy : TurnOwner.Player;
            unitIndex = 0;
        }

        private IEnumerator WaitForSettlement()
        {
            yield return new WaitForSeconds(0.2f); 

            float timer = 0f;
            while (timer < ForceSettleTimer)
            {
                bool anyMoving = AllUnits.Any(u => u != null && u.Rigidbody2D.linearVelocity.sqrMagnitude > SettleVelocityThreshold * SettleVelocityThreshold);
                if (!anyMoving) break;

                timer += Time.deltaTime;
                yield return null;
            }

            if (timer >= ForceSettleTimer)
            {
                foreach (var unit in AllUnits) if (unit != null) unit.ForceStop();
            }

            SetPhase(TurnPhase.Resolution);
        }

        private IEnumerator EnemyAITurnRoutine()
        {
            yield return new WaitForSeconds(1.0f);
            
            if (currentActiveUnit != null && currentActiveUnit.CurrentState == UnitState.Normal)
            {
                var targetPlayer = PlayerUnits
                    .Where(p => p != null && p.CurrentState == UnitState.Normal)
                    .OrderBy(p => Vector3.Distance(currentActiveUnit.transform.position, p.transform.position))
                    .FirstOrDefault();

                if (targetPlayer != null)
                {
                    Vector3 dir3D = (targetPlayer.transform.position - currentActiveUnit.transform.position).normalized;
                    Vector2 dir2D = new Vector2(dir3D.x, dir3D.z);
                    yield return new WaitForSeconds(0.5f);
                    
                    var module = currentActiveUnit.GetComponent<SkillModule>();
                    if (module != null && module.Skills.Count > 0)
                    {
                        var flick = module.Skills.Find(s => s is FlickSkill) ?? module.Skills[0];
                        TargetData data = new TargetData { Direction = dir2D, Power = 15f, TargetUnit = targetPlayer };
                        module.ExecuteSkill(flick, data);
                    }
                    else
                    {
                        currentActiveUnit.ApplyFlick(dir2D, 15f);
                    }
                    NotifyFlickExecuted();
                    yield break;
                }
            }
            SetPhase(TurnPhase.Resolution);
        }

        public void EndTurn()
        {
            if (CurrentPhase == TurnPhase.Planning)
            {
                SetPhase(TurnPhase.Resolution);
            }
        }

        public void NotifyFlickExecuted()
{
            if (CurrentPhase == TurnPhase.Planning)
            {
                SetPhase(TurnPhase.Simulation);
            }
        }
    }
}
