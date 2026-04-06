using UnityEngine;
using UnityEngine.Events;

namespace BashUnityFrameWork.ScriptableObjects
{
    [CreateAssetMenu(fileName = "InputReaderSO", menuName = "Framework/Input/InputReaderSO")]
    public class InputReaderSO : ScriptableObject
    {
        [System.Serializable]
        public class Vector3Event : UnityEvent<Vector3> { }

        public Vector3Event OnMove = new Vector3Event();
        public UnityEvent OnJump = new UnityEvent();
        public UnityEvent OnAttack = new UnityEvent();
    }
}
