using UnityEngine;
using BashUnityFrameWork.ScriptableObjects;
using UnityEngine.Events;

namespace KineticKarma
{
    public enum UnitState
    {
        Normal,
        Downed, // Near-death or after a fall
        Dead
    }

    [RequireComponent(typeof(Rigidbody))]
    [RequireComponent(typeof(SkillModule))]
    public class KineticUnit : MonoBehaviour
    {
        [Header("Stats")]
        public StatAttribute StrStat;
        public StatAttribute DexStat;
        public StatAttribute HpStat;
        public StatAttribute MassStat; 

        [Header("Physics Config")]
        public float SleepThreshold = 0.05f;
        public float DefaultBrakeStrength = 0.5f;

        [Header("Action Points")]
        public float MaxAP = 3f;
        public float CurrentAP = 3f;
        public float NextTurnAPModifier = 0f;
        public float APCostAlpha = 0.1f;
        public float APCostBase = 1.0f;

        [Header("Conservation Stats")]
        public float ConservationDexBonusPerAP = 0.5f;
        private float currentConservationBonus = 0f;

        [Header("Status")]
        public UnitState CurrentState = UnitState.Normal;
        public UnityEvent<UnitState> OnStateChanged;

        private Rigidbody rb;
        private KineticInventory inventory;
        private PersonaModule persona;
        private StatusManager statusManager;
        private GameObject selectionRing;
        private KineticUnitWorldUI worldUI;
        public Rigidbody Rigidbody => rb;

        public bool IsPossessed { get; private set; }
        public bool IsSettled => rb != null && rb.linearVelocity.sqrMagnitude < (SleepThreshold * SleepThreshold);
        public KineticUnitWorldUI WorldUI => worldUI;

        private void Awake()
        {
            rb = GetComponent<Rigidbody>();
            inventory = GetComponent<KineticInventory>();
            persona = GetComponent<PersonaModule>();
            statusManager = GetComponent<StatusManager>() ?? gameObject.AddComponent<StatusManager>();
            ConfigureXZPhysics();
            CreateSelectionRing();
            SetupWorldUI();
        }

        private void SetupWorldUI()
        {
            worldUI = GetComponentInChildren<KineticUnitWorldUI>();
            if (worldUI != null) worldUI.Initialize(this);
        }

        private void CreateSelectionRing()
        {
            selectionRing = new GameObject("SelectionRing");
            selectionRing.transform.SetParent(this.transform);
            selectionRing.transform.localPosition = new Vector3(0, 0.05f, 0); 
            selectionRing.transform.localRotation = Quaternion.Euler(90, 0, 0);
            
            var sr = selectionRing.AddComponent<SpriteRenderer>();
            sr.color = new Color(0, 1, 1, 0.5f); 
            selectionRing.SetActive(false);
        }

        public void SetSelectionRingActive(bool active)
        {
            if (selectionRing != null) selectionRing.SetActive(active);
        }

        private void ConfigureXZPhysics()
        {
            rb.constraints = RigidbodyConstraints.FreezePositionY | 
                             RigidbodyConstraints.FreezeRotationX | 
                             RigidbodyConstraints.FreezeRotationZ;

            rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
            rb.interpolation = RigidbodyInterpolation.Interpolate;

            ApplyKineticPhysicMaterial();
        }

        private void ApplyKineticPhysicMaterial()
        {
            var mat = new PhysicsMaterial("KineticStoneMaterial")
            {
                staticFriction = 0.1f,
                dynamicFriction = 0.05f,
                bounciness = 0.4f,
                frictionCombine = PhysicsMaterialCombine.Minimum,
                bounceCombine = PhysicsMaterialCombine.Maximum
            };
            
            GetComponent<Collider>().material = mat;
        }

        public float CalculateAPCost(float force)
        {
            float m = rb.mass;
            if (m < 0.1f) m = 0.1f;
            return (APCostAlpha / m) * force + APCostBase;
        }

        public bool CanExecuteAction(float apCost)
        {
            return CurrentAP > 0; 
        }

        public void SpendAP(float apCost)
        {
            CurrentAP -= apCost;
            if (CurrentAP < 0)
            {
                NextTurnAPModifier += CurrentAP; 
                Debug.Log($"{name} in OVERDRIVE. Next turn penalty: {CurrentAP}");
                
                if (HpStat != null)
                {
                    HpStat.Current -= Mathf.Abs(CurrentAP) * 10f;
                }
            }
        }

        public void ProcessConservation()
        {
            if (CurrentAP > 0)
            {
                currentConservationBonus = CurrentAP * ConservationDexBonusPerAP;
                Debug.Log($"{name} CONSERVATION: DEX Bonus {currentConservationBonus}");
            }
            else
            {
                currentConservationBonus = 0;
            }
        }

        public float GetModifiedDex()
        {
            float baseDex = (DexStat != null) ? DexStat.Current : 1.0f;
            float result = baseDex + currentConservationBonus;
            if (statusManager != null) result = statusManager.ProcessStat(result);
            return result;
        }

        public float GetModifiedStr()
        {
            float baseStr = (StrStat != null) ? StrStat.Current : 10.0f;
            float result = baseStr;
            if (statusManager != null) result = statusManager.ProcessStat(result);
            return result;
        }

        public float GetModifiedMass()
        {
            float baseMass = (MassStat != null) ? MassStat.Current : 1.0f;
            if (inventory != null) baseMass = inventory.GetTotalMass();
            
            float result = baseMass;
            if (statusManager != null) result = statusManager.ProcessStat(result);
            return result;
        }

        public void SetState(UnitState newState)
        {
            if (CurrentState == newState) return;
            CurrentState = newState;
            
            if (newState == UnitState.Downed || newState == UnitState.Dead)
            {
                rb.linearDamping = 10f; 
            }

            OnStateChanged?.Invoke(newState);
            Debug.Log($"{gameObject.name} state changed to {newState}");
        }

        public void OnPossess()
        {
            IsPossessed = true;
            SetSelectionRingActive(true);
        }

        public void OnUnpossess()
        {
            IsPossessed = false;
            SetSelectionRingActive(false);
        }

        public void ApplyFlick(Vector3 direction, float forceMagnitude, Vector3 localContactPoint)
        {
            if (CurrentState != UnitState.Normal) return;

            float conditionMult = persona != null ? persona.GetConditionFactor() : 1.0f;
            float strMult = GetModifiedStr() / 10.0f; 
            float finalForce = forceMagnitude * conditionMult * strMult;

            Vector3 impulse = new Vector3(direction.x, 0, direction.z).normalized * finalForce;
            Vector3 worldContactPoint = transform.TransformPoint(localContactPoint);
            rb.AddForceAtPosition(impulse, worldContactPoint, ForceMode.Impulse);
        }

        public void ForceStop()
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }

        private void FixedUpdate()
        {
            SyncStatsToPhysics();
            
            if (HpStat != null && HpStat.Current <= 0 && CurrentState == UnitState.Normal)
            {
                SetState(UnitState.Downed);
            }
        }

        private void SyncStatsToPhysics()
        {
            rb.mass = GetModifiedMass();
            if (inventory != null) rb.centerOfMass = inventory.GetCenterOfMassOffset();

            if (rb.linearVelocity.sqrMagnitude > 0.01f)
            {
                float dexMultiplier = GetModifiedDex();
                float conditionMult = persona != null ? persona.GetConditionFactor() : 1.0f;
                
                float baseDrag = (CurrentState == UnitState.Downed) ? 5.0f : DefaultBrakeStrength;
                rb.linearDamping = baseDrag * (dexMultiplier * conditionMult);
            }
            else
            {
                rb.linearDamping = 0f;
            }
        }
    }
}
