using UnityEngine;

namespace BashUnityFrameWork.Interfaces
{
    public interface IMovementProvider
    {
        Vector3 Movement { get; }
        bool Jump { get; }
        bool Attack { get; }
    }
}
