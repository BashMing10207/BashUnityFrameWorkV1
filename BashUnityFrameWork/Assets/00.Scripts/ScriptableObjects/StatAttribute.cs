using UnityEngine;
using UnityEngine.Events;

namespace BashUnityFrameWork.ScriptableObjects
{
    [CreateAssetMenu(fileName = "StatAttribute", menuName = "Framework/Stats/StatAttribute")]
    public class StatAttribute : ScriptableObject
    {
        public float MaxValue = 100f;
        [SerializeField]
        private float currentValue = 100f;
        public float RegenPerSecond = 0f;

        public UnityEvent<float> OnValueChanged = new UnityEvent<float>();

        public float Current
        {
            get => currentValue;
            set
            {
                float clamped = Mathf.Clamp(value, 0f, MaxValue);
                if (Mathf.Approximately(clamped, currentValue) == false)
                {
                    currentValue = clamped;
                    OnValueChanged?.Invoke(currentValue);
                }
            }
        }

        public void Modify(float delta)
        {
            Current += delta;
        }

        public void ResetValue()
        {
            Current = MaxValue;
        }
    }
}
