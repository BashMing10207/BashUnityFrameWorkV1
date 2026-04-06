using System.Threading.Tasks;

namespace BashUnityFrameWork.Utils.Async
{
    public static class AsyncHelpers
    {
        // Simple task-based wait compatible with Unity (does not resume on main thread).
        public static Task DelaySeconds(float seconds)
        {
            int ms = (int)(seconds * 1000f);
            if (ms < 0) ms = 0;
            return Task.Delay(ms);
        }

        // Wait for approximate frames (not tied to Unity frame timing, best-effort)
        public static Task DelayFrames(int frames)
        {
            int ms = frames * 16; // ~60fps approximation
            if (ms < 0) ms = 0;
            return Task.Delay(ms);
        }
    }
}
