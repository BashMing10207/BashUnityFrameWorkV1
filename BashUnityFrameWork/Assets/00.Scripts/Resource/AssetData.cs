using UnityEngine;
using UnityEngine.AddressableAssets;

namespace BashUnityFrameWork.Resource
{
    [CreateAssetMenu(fileName = "AssetData", menuName = "Framework/Resource/AssetData")]
    public class AssetData : ScriptableObject
    {
        [Tooltip("High-level key for this asset")]
        public string Key;

        [Tooltip("Addressables asset reference (GameObject)")]
        public AssetReferenceGameObject Reference;
    }
}
