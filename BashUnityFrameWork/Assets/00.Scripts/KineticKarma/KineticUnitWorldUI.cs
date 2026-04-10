using UnityEngine;
using UnityEngine.UI;

namespace KineticKarma
{
    public class KineticUnitWorldUI : MonoBehaviour
    {
        public Text HPText;
        public Text MassText;
        public Image APFill;
        public Image ForceFill;
        public GameObject TagRoot;

        private KineticUnit unit;
        private Camera mainCam;
        private float currentForcePct = 0f;

        public void Initialize(KineticUnit unit)
        {
            this.unit = unit;
            mainCam = Camera.main;
            if (ForceFill != null) ForceFill.transform.parent.gameObject.SetActive(false);
        }

        public void SetForce(float pct)
        {
            currentForcePct = pct;
            if (ForceFill != null)
            {
                ForceFill.fillAmount = pct;
                ForceFill.transform.parent.gameObject.SetActive(pct > 0.01f);
            }
        }

        private void Update()
        {
            if (unit == null || mainCam == null) return;

            // Face camera (Billboarding)
            transform.LookAt(transform.position + mainCam.transform.forward);

            // Update stats
            if (HPText != null) HPText.text = $"HP: {unit.HpStat?.Current ?? 0}";
            if (MassText != null) 
            {
                float mass = unit.Rigidbody.mass;
                MassText.text = $"{mass:F1}kg";
                // Mass-based scaling (requested: "무게가 무거울수록 글씨가 크게")
                MassText.transform.localScale = Vector3.one * (0.5f + (mass * 0.1f));
            }
            
            if (APFill != null) APFill.fillAmount = (float)unit.CurrentAP / unit.MaxAP;
        }
    }
}
