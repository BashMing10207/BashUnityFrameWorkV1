using UnityEngine;

namespace KineticKarma
{
    [RequireComponent(typeof(Collider2D))]
    public class EnvironmentalTile : MonoBehaviour
    {
        public float Integrity = 100f;
        public float MaxIntegrity = 100f;
        public PhysicsMaterial2D DefaultMaterial;
        public PhysicsMaterial2D OilMaterial;
        public PhysicsMaterial2D SwampMaterial;

        [Header("Visual Sync")]
        public float ZDepth = 0.1f; // Slightly behind units (Z > 0)

        private Collider2D col;
        private SpriteRenderer sr;

        private void Awake()
        {
            col = GetComponent<Collider2D>();
            sr = GetComponent<SpriteRenderer>();
            Integrity = MaxIntegrity;
            
            // Set static Z-depth
            Vector3 pos = transform.position;
            transform.position = new Vector3(pos.x, pos.y, ZDepth);
        }

        public void ApplyDamage(float damage)
        {
            Integrity -= damage;
            if (Integrity <= 0)
            {
                DestroyTile();
            }
        }

        private void DestroyTile()
        {
            col.enabled = false;
            if (sr != null) sr.color = Color.black;
            Debug.Log($"Tile {gameObject.name} destroyed. Abyss created!");
        }

        public void ApplyEffect(string effect)
        {
            switch (effect)
            {
                case "Oil":
                    col.sharedMaterial = OilMaterial;
                    break;
                case "Swamp":
                    col.sharedMaterial = SwampMaterial;
                    break;
                default:
                    col.sharedMaterial = DefaultMaterial;
                    break;
            }
        }
    }
}
