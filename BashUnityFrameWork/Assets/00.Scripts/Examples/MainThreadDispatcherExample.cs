using System.Collections;
using System.Threading.Tasks;
using UnityEngine;
using BashUnityFrameWork.Utils;

namespace BashUnityFrameWork.Examples
{
    [AddComponentMenu("Framework/Examples/MainThreadDispatcherExample")]
    public class MainThreadDispatcherExample : MonoBehaviour
    {
        public MainThreadDispatcherSO DispatcherSO;

        async void Start()
        {
            if (DispatcherSO == null || DispatcherSO.Dispatcher == null)
            {
                Debug.LogWarning("MainThreadDispatcherExample: DispatcherSO or Dispatcher not assigned.");
                return;
            }

            Debug.Log("Example: running background work then marshaling result to main thread...");

            // simulate background work
            int result = await Task.Run(() =>
            {
                System.Threading.Thread.Sleep(200);
                return 42;
            });

            // marshal to main thread and log result
            await DispatcherSO.Dispatcher.InvokeAsync(() =>
            {
                Debug.Log($"Marshaled to main thread: result={result}");
            });

            // run a coroutine on the main thread but await it as a Task
            await DispatcherSO.Dispatcher.StartCoroutineAsTask(ExampleCoroutine());
            Debug.Log("Example: coroutine finished (awaited via dispatcher)");
        }

        private IEnumerator ExampleCoroutine()
        {
            Debug.Log("ExampleCoroutine: waiting 1s on main thread...");
            yield return new WaitForSeconds(1f);
            Debug.Log("ExampleCoroutine: done");
        }
    }
}
