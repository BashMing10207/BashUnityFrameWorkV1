using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using System.Linq;

namespace KineticKarma
{
    public class TurnUIController : MonoBehaviour
    {
        public static TurnUIController Instance { get; private set; }

        [Header("UI References")]
        public Transform TurnOrderRoot;
        public GameObject UnitIconPrefab;

        private void Awake()
        {
            if (Instance == null) Instance = this;
            else Destroy(gameObject);
        }

        public void RefreshTurnOrder(List<KineticUnit> units)
        {
            foreach (Transform child in TurnOrderRoot) Destroy(child.gameObject);

            // Initiative Logic: DEX + d20
            var sorted = units
                .Select(u => new { Unit = u, Roll = u.GetModifiedDex() + Random.Range(1, 21) })
                .OrderByDescending(x => x.Roll)
                .ToList();

            foreach (var item in sorted)
            {
                var iconGo = Instantiate(UnitIconPrefab, TurnOrderRoot);
                var text = iconGo.GetComponentInChildren<Text>();
                if (text != null)
                {
                    text.text = item.Unit.name[0].ToString(); // Simple initial
                }
                var img = iconGo.GetComponent<Image>();
                if (img != null)
                {
                    img.color = item.Unit.name.Contains("Player") ? Color.blue : Color.red;
                }
            }
        }
    }
}
