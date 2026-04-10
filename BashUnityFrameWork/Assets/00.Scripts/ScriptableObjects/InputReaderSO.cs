using UnityEngine;
using UnityEngine.Events;

namespace BashUnityFrameWork.ScriptableObjects
{
    [CreateAssetMenu(fileName = "InputReaderSO", menuName = "Framework/Input/InputReaderSO")]
    public class InputReaderSO : ScriptableObject
    {
        [System.Serializable]
        public class Vector3Event : UnityEvent<Vector3> { }
        [System.Serializable]
        public class Vector2Event : UnityEvent<Vector2> { }

        // Existing FPS events (keeping for compatibility if needed, though mostly ignored)
        public Vector3Event OnMove = new Vector3Event();
        public UnityEvent OnJump = new UnityEvent();
        public UnityEvent OnAttack = new UnityEvent();

        // New Commander/Flick events
        [Header("Commander Events")]
        public UnityEvent OnClickDown = new UnityEvent();
        public UnityEvent OnClickUp = new UnityEvent();
        public Vector2Event OnPointerPosition = new Vector2Event(); // Screen space pointer pos
    }
}
