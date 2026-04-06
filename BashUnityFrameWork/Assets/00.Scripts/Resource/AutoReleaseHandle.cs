using UnityEngine;

namespace BashUnityFrameWork.Resource
{
    [AddComponentMenu("Framework/Resource/AutoReleaseHandle")]
    public class AutoReleaseHandle : MonoBehaviour
    {
        [HideInInspector]
        public ResourceManager Manager;
        [HideInInspector]
        public string Key;

        void OnDestroy()
        {
            if (Manager != null)
            {
                Manager.ReleaseInstance(gameObject);
            }
        }
    }
}
