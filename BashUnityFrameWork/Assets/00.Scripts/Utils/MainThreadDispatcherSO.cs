using UnityEngine;

namespace BashUnityFrameWork.Utils
{
    [CreateAssetMenu(fileName = "MainThreadDispatcherSO", menuName = "Framework/Utils/MainThreadDispatcherSO")]
    public class MainThreadDispatcherSO : ScriptableObject
    {
        [Tooltip("Scene MainThreadDispatcher instance to use for invoking actions on the main thread")]
        public MainThreadDispatcher Dispatcher;
    }
}
