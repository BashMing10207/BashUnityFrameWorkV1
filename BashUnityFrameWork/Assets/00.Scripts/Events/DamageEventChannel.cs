using UnityEngine;
using UnityEngine.Events;
using BashUnityFrameWork.Combat;

namespace BashUnityFrameWork.Events
{
    [CreateAssetMenu(fileName = "DamageEventChannel", menuName = "Framework/Events/DamageEventChannel")]
    public class DamageEventChannel : ScriptableObject
    {
        [System.Serializable]
        public class DamageUnityEvent : UnityEvent<DamageInfo> { }

        public DamageUnityEvent OnRaised = new DamageUnityEvent();

        public void Raise(DamageInfo info)
        {
            OnRaised?.Invoke(info);
        }
    }
}
