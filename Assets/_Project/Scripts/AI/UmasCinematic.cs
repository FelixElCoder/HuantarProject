using System;
using System.Collections;
using UnityEngine;
using Huantar.Player;

namespace Huantar.AI
{
    public class UmasCinematic : MonoBehaviour
    {
        [Header("Composición")]
        [SerializeField] Transform focusPoint;
        [SerializeField] float orbitRadius = 3f;
        [SerializeField] float orbitSpeed = 120f;

        [Header("Tiempos (segundos)")]
        [SerializeField] float lookUpTime = 1.2f;
        [SerializeField] float orbitTime = 2.0f;
        [SerializeField] float turnTime = 0.6f;
        [SerializeField] float screamHold = 1.0f;
        [SerializeField] float lookBackTime = 0.5f;

        [Header("Audio")]
        [SerializeField] AudioSource screamSource;

        public static bool IsPlaying { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => IsPlaying = false;

        float angle;

        public IEnumerator Play(FirstPersonController player, Transform cam, Transform[] umas, Action onFinished)
        {
            IsPlaying = true;
            player.SetInputLock(this, true);
            Vector3 startLook = cam.position + cam.forward * 10f;
            Vector3 focus = focusPoint.position;

            angle = 0f;
            foreach (Transform u in umas) u.gameObject.SetActive(true);
            PlaceInCircle(umas);

            // 1) Mirar al cielo mientras las umas giran
            yield return Phase(lookUpTime, p =>
            {
                player.FaceTowards(Vector3.Lerp(startLook, focus, Mathf.SmoothStep(0f, 1f, p)));
                Orbit(umas);
            });

            // 2) Solo giran
            yield return Phase(orbitTime, p => Orbit(umas));

            // 3) Se detienen y voltean hacia el jugador
            yield return Phase(turnTime, p =>
            {
                foreach (Transform u in umas)
                {
                    Quaternion target = Quaternion.LookRotation(cam.position - u.position);
                    u.rotation = Quaternion.Slerp(u.rotation, target, p);
                }
            });

            // 4) Grito
            if (screamSource != null) screamSource.Play();
            yield return new WaitForSeconds(screamHold);

            // 5) La cámara vuelve al frente
            yield return Phase(lookBackTime, p =>
                player.FaceTowards(Vector3.Lerp(focus, startLook, Mathf.SmoothStep(0f, 1f, p))));

            player.SetInputLock(this, false);
            IsPlaying = false;
            onFinished?.Invoke();
        }

        void Orbit(Transform[] umas)
        {
            angle += orbitSpeed * Time.deltaTime;
            PlaceInCircle(umas);
        }

        void PlaceInCircle(Transform[] umas)
        {
            Vector3 c = focusPoint.position;
            for (int i = 0; i < umas.Length; i++)
            {
                float a = (angle + i * 360f / umas.Length) * Mathf.Deg2Rad;
                Vector3 pos = c + new Vector3(Mathf.Cos(a), Mathf.Sin(a * 2f) * 0.3f, Mathf.Sin(a)) * orbitRadius;
                Vector3 tangent = new Vector3(-Mathf.Sin(a), 0f, Mathf.Cos(a));
                umas[i].SetPositionAndRotation(pos, Quaternion.LookRotation(tangent));
            }
        }

        static IEnumerator Phase(float duration, Action<float> step)
        {
            float t = 0f;
            while (t < duration)
            {
                t += Time.deltaTime;
                step(Mathf.Clamp01(t / duration));
                yield return null;
            }
        }
    }
}