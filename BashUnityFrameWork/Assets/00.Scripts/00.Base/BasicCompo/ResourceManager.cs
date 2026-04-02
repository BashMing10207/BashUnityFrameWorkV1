using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using Bash.Framework.Core;

namespace Bash.Framework.Managers
{
    public class ResourceManager : ActorCompo
    {
        // 진행 중이거나 완료된 핸들 전체를 캐싱 (Race condition 방지)
        private Dictionary<string, AsyncOperationHandle<GameObject>> _handles
            = new Dictionary<string, AsyncOperationHandle<GameObject>>();

        public async Task<GameObject> LoadModelAsync(string addressID)
        {
            if (string.IsNullOrEmpty(addressID)) return null;

            AsyncOperationHandle<GameObject> handle;

            // 1. 이미 로드 중이거나 로드된 핸들이 있으면 그걸 재사용
            if (_handles.TryGetValue(addressID, out handle))
            {
                await handle.Task;
                return handle.Status == AsyncOperationStatus.Succeeded ? handle.Result : null;
            }

            // 2. 새 핸들 생성 및 즉시 캐싱
            handle = Addressables.LoadAssetAsync<GameObject>(addressID);
            _handles.Add(addressID, handle);

            await handle.Task;

            if (handle.Status == AsyncOperationStatus.Succeeded)
            {
                return handle.Result;
            }

            Debug.LogError($"[Resource] Failed load: {addressID}");
            _handles.Remove(addressID); // 실패 시 캐시에서 제거
            return null;
        }

        public void ReleaseAll()
        {
            foreach (var handle in _handles.Values) 
            {
                if (handle.IsValid()) Addressables.Release(handle);
            }
            _handles.Clear();
        }

        protected override void OnDestroy() { base.OnDestroy(); ReleaseAll(); }
    }
}