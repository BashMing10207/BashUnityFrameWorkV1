using System;
using System.Collections.Concurrent;
using System.Collections;
using System.Threading.Tasks;
using UnityEngine;

namespace BashUnityFrameWork.Utils
{
    [AddComponentMenu("Framework/Utils/MainThreadDispatcher")]
    public class MainThreadDispatcher : MonoBehaviour
    {
        private static MainThreadDispatcher instance;
        private readonly ConcurrentQueue<Action> queue = new ConcurrentQueue<Action>();

        void Awake()
        {
            instance = this;
        }

        void OnDestroy()
        {
            if (instance == this) instance = null;
        }

        void Update()
        {
            while (queue.TryDequeue(out var action))
            {
                try { action(); } catch (Exception e) { Debug.LogException(e); }
            }
        }

        public void Enqueue(Action action)
        {
            if (action == null) return;
            queue.Enqueue(action);
        }

        public Task InvokeAsync(Action action)
        {
            var tcs = new TaskCompletionSource<bool>();
            Enqueue(() =>
            {
                try { action(); tcs.SetResult(true); }
                catch (Exception e) { tcs.SetException(e); }
            });
            return tcs.Task;
        }

        public Task<T> InvokeAsync<T>(Func<T> func)
        {
            var tcs = new TaskCompletionSource<T>();
            Enqueue(() =>
            {
                try { tcs.SetResult(func()); }
                catch (Exception e) { tcs.SetException(e); }
            });
            return tcs.Task;
        }

        // Start a coroutine on the main thread and return Task that completes when it ends.
        public Task StartCoroutineAsTask(IEnumerator routine)
        {
            var tcs = new TaskCompletionSource<bool>();
            Enqueue(() => StartCoroutine(Run(routine, tcs)));
            return tcs.Task;
        }

        private IEnumerator Run(IEnumerator routine, TaskCompletionSource<bool> tcs)
        {
            // yield return the provided routine directly so it runs on the main thread
            yield return routine;
            tcs.SetResult(true);
        }

        // static helpers to access the active dispatcher instance via scene reference.
        public static MainThreadDispatcher Instance => instance;
    }
}
