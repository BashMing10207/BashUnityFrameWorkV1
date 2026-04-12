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

    [RequireComponent(typeof(Rigidbody2D))]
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

        [Header("3D Mapping")]
        public float DefaultVisualY = 0.5f;
        private float visualY;
        public bool IsFalling { get; private set; }

        private Rigidbody2D rb2d;
        private KineticInventory inventory;
        private PersonaModule persona;
        private StatusManager statusManager;
        private GameObject selectionRing;
        private KineticUnitWorldUI worldUI;
        public Rigidbody2D Rigidbody2D => rb2d;

        public bool IsPossessed { get; private set; }
        public bool IsSettled => rb2d != null && rb2d.linearVelocity.sqrMagnitude < (SleepThreshold * SleepThreshold);
        public KineticUnitWorldUI WorldUI => worldUI;

        private void Awake()
        {
            rb2d = GetComponent<Rigidbody2D>();
            inventory = GetComponent<KineticInventory>();
            persona = GetComponent<PersonaModule>();
            statusManager = GetComponent<StatusManager>() ?? gameObject.AddComponent<StatusManager>();
            visualY = DefaultVisualY;
            Configure2DPhysics();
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

        private void Configure2DPhysics()
        {
            rb2d.gravityScale = 0; 
            rb2d.constraints = RigidbodyConstraints2D.FreezeRotation;
            rb2d.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            rb2d.interpolation = RigidbodyInterpolation2D.Interpolate;

            ApplyKineticPhysicMaterial();
        }

        private void ApplyKineticPhysicMaterial()
        {
            var mat = new PhysicsMaterial2D("KineticStoneMaterial2D")
            {
                friction = 0.4f,
                bounciness = 0.4f
            };
            
            GetComponent<Collider2D>().sharedMaterial = mat;
        }

        public float CalculateAPCost(float force)
        {
            float m = rb2d.mass;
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
                rb2d.linearDamping = 10f; 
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

        public void ApplyFlick(Vector2 direction, float forceMagnitude)
        {
            if (CurrentState != UnitState.Normal) return;

            float conditionMult = persona != null ? persona.GetConditionFactor() : 1.0f;
            float strMult = GetModifiedStr() / 10.0f; 
            float finalForce = forceMagnitude * conditionMult * strMult;

            Vector2 impulse = direction.normalized * finalForce;
            rb2d.AddForce(impulse, ForceMode2D.Impulse);
        }

        public void ForceStop()
        {
            rb2d.linearVelocity = Vector2.zero;
            rb2d.angularVelocity = 0;
        }

        public void StartFalling()
        {
            if (IsFalling) return;
            IsFalling = true;
            rb2d.linearVelocity *= 0.1f; 
            rb2d.simulated = false; 
            Debug.Log($"{name} is falling!");
        }

        public void Land(float newY)
        {
            IsFalling = false;
            visualY = newY;
            rb2d.simulated = true;
            rb2d.position = new Vector2(transform.position.x, transform.position.z);
            ForceStop();
        }

        private void Update()
        {
            if (IsFalling)
            {
                visualY -= 9.81f * Time.deltaTime * 2f; 
            }
            SyncVisuals();
        }

        private void SyncVisuals()
        {
            if (!IsFalling)
            {
                transform.position = new Vector3(rb2d.position.x, visualY, rb2d.position.y);
            }
            else
            {
                transform.position = new Vector3(transform.position.x, visualY, transform.position.z);
            }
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
            rb2d.mass = GetModifiedMass();

            if (rb2d.linearVelocity.sqrMagnitude > 0.01f)
            {
                float dexMultiplier = GetModifiedDex();
                float conditionMult = persona != null ? persona.GetConditionFactor() : 1.0f;
                
                float baseDrag = (CurrentState == UnitState.Downed) ? 5.0f : DefaultBrakeStrength;
                rb2d.linearDamping = baseDrag * (dexMultiplier * conditionMult);
            }
            else
            {
                rb2d.linearDamping = 0f;
            }
        }
    }
}
