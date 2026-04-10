using BashUnityFrameWork.ScriptableObjects;
using UnityEngine;

namespace BashUnityFrameWork.Input
{
    [AddComponentMenu("Framework/Input/InputReader")]
    public class InputReader : MonoBehaviour
    {
        public InputReaderSO InputChannel;

        void Update()
        {
            if (InputChannel == null) return;

            var move = new Vector3(UnityEngine.Input.GetAxisRaw("Horizontal"), 0f, UnityEngine.Input.GetAxisRaw("Vertical"));
            if (move.sqrMagnitude > 0f) InputChannel.OnMove.Invoke(move);

            if (UnityEngine.Input.GetButtonDown("Jump")) InputChannel.OnJump.Invoke();
            if (UnityEngine.Input.GetButtonDown("Fire1")) InputChannel.OnAttack.Invoke();

        if(UnityEngine.Input.GetMouseButtonDown(0))
                InputChannel.OnClickDown.Invoke();
        if(UnityEngine.Input.GetMouseButtonUp(0))
                InputChannel.OnClickUp.Invoke();
        
        InputChannel.OnPointerPosition.Invoke(UnityEngine.Input.mousePosition); // Screen space pointer pos
    }
    }
}
