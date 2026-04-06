using UnityEngine;
using BashUnityFrameWork.ScriptableObjects;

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
        }
    }
}
