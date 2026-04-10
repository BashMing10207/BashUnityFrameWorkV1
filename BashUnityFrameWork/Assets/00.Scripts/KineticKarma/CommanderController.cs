using UnityEngine;
using BashUnityFrameWork.ScriptableObjects;
using System.Collections.Generic;

namespace KineticKarma
{
    /// <summary>
    /// UE5-style Controller that "possesses" a KineticUnit and sends input commands.
    /// Handles selection and flick-aiming logic.
    /// </summary>
    public class CommanderController : MonoBehaviour
    {
        [Header("References")]
        public InputReaderSO InputReader;
        public Camera MainCamera;
        public TurnStateManager TurnManager;
        public LineRenderer AimLine;

        [Header("Settings")]
        public LayerMask UnitLayer;
        public LayerMask GroundLayer;
        public float MaxFlickForce = 20f;
        public float DragToForceRatio = 0.5f;
        public float AimNoiseScale = 0.5f;

        [Header("Skills")]
        public List<SkillBase> AvailableSkills = new List<SkillBase>();

        [Header("Camera Focus Settings")]
        public float CamSmoothSpeed = 5.0f;
        public Vector3 CamOffset = new Vector3(0, 10, -5);

        // Current possessed/selected unit
        private KineticUnit possessedUnit;
        
        // Flick aiming state
        private bool isAiming;
        private Vector3 dragStartPos; 
        private Vector2 currentPointerPos;

        private void OnEnable()
        {
            if (InputReader == null) return;
            InputReader.OnClickDown.AddListener(HandleClickDown);
            InputReader.OnClickUp.AddListener(HandleClickUp);
            InputReader.OnPointerPosition.AddListener(HandlePointerPos);
        }

        private void OnDisable()
        {
            if (InputReader == null) return;
            InputReader.OnClickDown.RemoveListener(HandleClickDown);
            InputReader.OnClickUp.RemoveListener(HandleClickUp);
            InputReader.OnPointerPosition.RemoveListener(HandlePointerPos);
        }

        private void HandlePointerPos(Vector2 pos)
        {
            currentPointerPos = pos;
        }

        private void HandleClickDown()
        {
            if (TurnManager != null && TurnManager.CurrentPhase != TurnPhase.Planning) return;

            if (possessedUnit == null)
            {
                TrySelectUnit();
            }
            else
            {
                StartAiming();
            }
        }

        private void HandleClickUp()
        {
            if (isAiming)
            {
                FinalizeAction();
            }
        }

        private void TrySelectUnit()
        {
            Ray ray = MainCamera.ScreenPointToRay(currentPointerPos);
            if (Physics.Raycast(ray, out RaycastHit hit, 100f, UnitLayer))
            {
                var unit = hit.collider.GetComponent<KineticUnit>();
                if (unit != null)
                {
                    Possess(unit);
                }
            }
        }

        public void Possess(KineticUnit unit)
        {
            if (possessedUnit != null) possessedUnit.OnUnpossess();
            possessedUnit = unit;
            possessedUnit.OnPossess();
            
            if (ActionCoordinator.Instance != null)
            {
                ActionCoordinator.Instance.SetUnit(unit);
            }

            if (BattleUIManager.Instance != null)
            {
                BattleUIManager.Instance.ShowUnitInfo(unit);
            }
            
            Debug.Log($"Possessed unit: {unit.name}");
        }

        public void Unpossess()
        {
            if (possessedUnit != null) possessedUnit.OnUnpossess();
            possessedUnit = null;

            if (ActionCoordinator.Instance != null)
            {
                ActionCoordinator.Instance.SetUnit(null);
            }

            if (BattleUIManager.Instance != null)
            {
                BattleUIManager.Instance.HideUnitInfo();
            }
        }

        private void StartAiming()
        {
            if (possessedUnit == null) return;
            
            Ray ray = MainCamera.ScreenPointToRay(currentPointerPos);
            if (Physics.Raycast(ray, out RaycastHit hit, 100f, GroundLayer))
            {
                dragStartPos = hit.point;
                isAiming = true;
                if (AimLine != null) AimLine.enabled = true;
            }
        }

        private void FinalizeAction()
        {
            isAiming = false;
            if (AimLine != null) AimLine.enabled = false;

            if (possessedUnit == null) return;

            // Hide force gauge on release
            if (possessedUnit.WorldUI != null) possessedUnit.WorldUI.SetForce(0);

            Ray ray = MainCamera.ScreenPointToRay(currentPointerPos);
            if (Physics.Raycast(ray, out RaycastHit hit, 100f, GroundLayer))
            {
                Vector3 dragEndPos = hit.point;
                Vector3 dragVector = dragStartPos - dragEndPos; 
                
                float force = dragVector.magnitude * DragToForceRatio;
                force = Mathf.Min(force, MaxFlickForce);

                TargetData data = new TargetData();
data.Direction = dragVector.normalized;
                data.Power = force;
                data.TargetPoint = dragEndPos;

                if (ActionCoordinator.Instance != null)
                {
                    ActionCoordinator.Instance.Execute(data);
                }

                Debug.Log($"Executed action coordinator command for {possessedUnit.name}");
            }
        }

        private void Update()
        {
            if (isAiming && possessedUnit != null)
            {
                DrawAimPreview();
            }

            HandleCameraFocus();
        }

        private void HandleCameraFocus()
        {
            if (possessedUnit == null || MainCamera == null) return;

            Vector3 targetPos = possessedUnit.transform.position + CamOffset;
            MainCamera.transform.position = Vector3.Lerp(MainCamera.transform.position, targetPos, Time.deltaTime * CamSmoothSpeed);
        }

        private void DrawAimPreview()
        {
            if (AimLine == null || possessedUnit == null) return;

            Ray ray = MainCamera.ScreenPointToRay(currentPointerPos);
            if (Physics.Raycast(ray, out RaycastHit hit, 100f, GroundLayer))
            {
                Vector3 dragEndPos = hit.point;
                Vector3 dragVector = dragStartPos - dragEndPos;
                
                Vector3 start = possessedUnit.transform.position;
                float force = dragVector.magnitude * DragToForceRatio;
                float str = possessedUnit.GetModifiedStr() / 10.0f; 
                float finalMagnitude = Mathf.Min(force * str, MaxFlickForce);
                
                Vector3 direction = dragVector.normalized;
                
                // Trajectory with segments
                int segments = 25;
                AimLine.positionCount = segments;
                
                // WIS-based noise: higher WIS = lower noise intensity
                float wis = 10f; // Placeholder for WIS stat if not present
                float noiseIntensity = Mathf.Max(0.1f, (20f - wis) * 0.05f); 
                
                var persona = possessedUnit.GetComponent<PersonaModule>();
                if (persona != null) noiseIntensity += persona.GetAimNoiseIntensity();

                for (int i = 0; i < segments; i++)
                {
                    float t = (float)i / (segments - 1);
                    Vector3 pos = start + direction * (finalMagnitude * t);
                    
                    // Uncertainty Visual: Wiggle the trajectory
                    float nX = (Mathf.PerlinNoise(Time.time * 8f, i * 0.3f) - 0.5f) * noiseIntensity * t;
                    float nZ = (Mathf.PerlinNoise(i * 0.3f, Time.time * 8f) - 0.5f) * noiseIntensity * t;
                    pos += new Vector3(nX, 0, nZ);
                    
                    AimLine.SetPosition(i, pos);
                }

                float forcePct = finalMagnitude / MaxFlickForce;
                // Color mapping: Blue (Contact) to Red (Strike)
                AimLine.startColor = Color.Lerp(Color.cyan, Color.red, forcePct);
                AimLine.endColor = new Color(AimLine.startColor.r, AimLine.startColor.g, AimLine.startColor.b, 0);

                if (possessedUnit.WorldUI != null) possessedUnit.WorldUI.SetForce(forcePct);

                // Contextual Check: If range is close and we are aiming lightly, highlight interaction
                CheckForContactInteraction(dragEndPos);
            }
        }

        private void CheckForContactInteraction(Vector3 aimTarget)
        {
            // Simple check: if aimTarget is very close to another unit
            if (Physics.Raycast(MainCamera.ScreenPointToRay(currentPointerPos), out RaycastHit hit, 100f, UnitLayer))
            {
                var targetUnit = hit.collider.GetComponent<KineticUnit>();
                if (targetUnit != null && targetUnit != possessedUnit)
                {
                    float dist = Vector3.Distance(possessedUnit.transform.position, targetUnit.transform.position);
                    if (dist < 2.5f)
                    {
                        // Signal Contact Mode (Blue highlight or something)
                        AimLine.startColor = Color.blue;
                    }
                }
            }
        }

        public void SelectSkill(SkillBase skill)
        {
            if (ActionCoordinator.Instance != null)
            {
                ActionCoordinator.Instance.SelectSkill(skill);
            }
        }
}
}
