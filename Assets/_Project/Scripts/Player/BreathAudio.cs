using UnityEngine;
using Huantar.Player;

namespace Huantar.Atmosphere
{
    public class BreathAudio : MonoBehaviour
    {
        [SerializeField] FirstPersonController player;
        [SerializeField] AudioSource breathLoop;
        [SerializeField] float maxVolume = 0.8f;
        [SerializeField] float fadeSpeed = 1f;

        void Update()
        {
            float tired = 1f - player.Stamina01;
            float target = player.IsExhausted ? maxVolume : tired * tired * maxVolume;
            breathLoop.volume = Mathf.MoveTowards(breathLoop.volume, target, fadeSpeed * Time.deltaTime);
        }
    }
}