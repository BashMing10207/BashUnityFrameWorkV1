using UnityEngine;
using Unity.Cinemachine;
using System.Collections.Generic;

namespace KineticKarma
{
    public class CinematicCameraManager : MonoBehaviour
    {
        public static CinematicCameraManager Instance { get; private set; }

        [Header("Virtual Cameras")]
        public CinemachineCamera MainOverviewCam;
        public CinemachineCamera ActionFollowCam;
        public CinemachineCamera ImpactCam;

        [Header("Shake Settings")]
        public float ImpactShakeIntensity = 2.0f;
        public float ImpactShakeTime = 0.5f;

        private void Awake()
        {
            if (Instance == null) Instance = this;
            else Destroy(gameObject);
        }

        public void SetTarget(Transform target)
        {
            if (ActionFollowCam != null)
            {
                ActionFollowCam.Follow = target;
                ActionFollowCam.LookAt = target;
            }
        }

        public void ActivateOverview()
        {
            SetPriority(MainOverviewCam);
        }

        public void ActivateActionFollow(Transform target)
        {
            SetTarget(target);
            SetPriority(ActionFollowCam);
        }

        public void TriggerImpact(Vector3 position)
        {
            if (ImpactCam != null)
            {
                ImpactCam.transform.position = position + new Vector3(0, 5, -5);
                SetPriority(ImpactCam);
            }
        }

        private void SetPriority(CinemachineCamera targetCam)
        {
            if (MainOverviewCam != null) MainOverviewCam.Priority = 10;
            if (ActionFollowCam != null) ActionFollowCam.Priority = 10;
            if (ImpactCam != null) ImpactCam.Priority = 10;

            if (targetCam != null) targetCam.Priority = 20;
        }
    }
}
