using UnityEngine;

namespace Huantar.Atmosphere
{
    [RequireComponent(typeof(Collider))]
    public class FogZone : MonoBehaviour
    {
        [SerializeField] float zoneDensity = 0.045f;
        [SerializeField] float changePerSecond = 0.02f;

        Collider zone;
        Transform player;
        float defaultDensity;

        void Start()
        {
            zone = GetComponent<Collider>();
            GameObject p = GameObject.FindWithTag("Player");
            if (p != null) player = p.transform;
            defaultDensity = RenderSettings.fogDensity;
        }

        void Update()
        {
            if (player == null) return;
            bool inside = zone.bounds.Contains(player.position);
            float target = inside ? zoneDensity : defaultDensity;
            RenderSettings.fogDensity = Mathf.MoveTowards(
                RenderSettings.fogDensity, target, changePerSecond * Time.deltaTime);
        }

        void OnDisable()
        {
            RenderSettings.fogDensity = defaultDensity;
        }
    }
}