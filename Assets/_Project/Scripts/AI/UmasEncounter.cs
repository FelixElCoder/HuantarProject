using UnityEngine;
using Huantar.Core;
using Huantar.Player;

namespace Huantar.AI
{
    [RequireComponent(typeof(Collider))]
    public class UmasEncounter : MonoBehaviour
    {
        [SerializeField] UmaAI[] umas;
        [SerializeField] Transform[] spawnPoints;
        [SerializeField] AudioSource alertSource;

        [SerializeField] UmasCinematic cinematic;
        bool cinematicPlayed;

        FirstPersonController player;
        bool triggered;

        void Reset() => GetComponent<Collider>().isTrigger = true;

        void OnEnable() => GameEvents.PlayerRespawned += ResetEncounter;
        void OnDisable() => GameEvents.PlayerRespawned -= ResetEncounter;

        void Start()
        {
            foreach (UmaAI u in umas) u.Deactivate();
        }

        void OnTriggerEnter(Collider other)
        {
            if (triggered || !other.CompareTag("Player")) return;
            triggered = true;

            player = other.GetComponent<FirstPersonController>();

            if (cinematic != null && !cinematicPlayed)
            {
                cinematicPlayed = true;

                Transform[] umaTransforms = new Transform[umas.Length];
                for (int i = 0; i < umas.Length; i++) umaTransforms[i] = umas[i].transform;

                StartCoroutine(cinematic.Play(player, Camera.main.transform, umaTransforms,
                    () => StartChase(true)));
            }
            else
            {
                StartChase(false);
            }
        }

        void StartChase(bool fromCurrentPosition)
        {
            player.Adrenaline = true;

            for (int i = 0; i < umas.Length; i++)
            {
                Vector3 start = fromCurrentPosition
                    ? umas[i].transform.position
                    : spawnPoints[i % spawnPoints.Length].position;
                umas[i].Activate(player.transform, start);
            }

            if (!fromCurrentPosition && alertSource != null) alertSource.Play();
        }

        public void EndEncounter()
        {
            foreach (UmaAI u in umas) u.Deactivate();
            if (player != null) player.Adrenaline = false;
        }

        void ResetEncounter()
        {
            EndEncounter();
            triggered = false;
        }
    }
}