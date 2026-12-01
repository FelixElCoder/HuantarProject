using UnityEngine;

namespace Huantar.Atmosphere
{
    [RequireComponent(typeof(AudioSource))]
    public class FootstepAudio : MonoBehaviour
    {
        [SerializeField] AudioClip[] clips;
        [SerializeField] float stepLength = 0.7f;
        [SerializeField] float minSpeed = 0.3f;
        [SerializeField] Vector2 pitchRange = new(0.9f, 1.1f);
        [SerializeField] Vector2 volumeRange = new(0.7f, 1f);

        AudioSource source;
        Vector3 lastPos;
        float distanceAcc;
        int lastIndex = -1;

        void Awake()
        {
            source = GetComponent<AudioSource>();
            lastPos = transform.position;
        }

        void Update()
        {
            Vector3 delta = transform.position - lastPos;
            delta.y = 0f;
            lastPos = transform.position;

            float moved = delta.magnitude;
            if (moved > 2f) { distanceAcc = 0f; return; }

            float speed = moved / Mathf.Max(Time.deltaTime, 0.0001f);
            if (speed < minSpeed) return;

            distanceAcc += moved;
            if (distanceAcc >= stepLength)
            {
                distanceAcc = 0f;
                PlayStep();
            }
        }

        void PlayStep()
        {
            if (clips.Length == 0) return;
            int i;
            do i = Random.Range(0, clips.Length);
            while (clips.Length > 1 && i == lastIndex);
            lastIndex = i;

            source.pitch = Random.Range(pitchRange.x, pitchRange.y);
            source.PlayOneShot(clips[i], Random.Range(volumeRange.x, volumeRange.y));
        }
    }
}