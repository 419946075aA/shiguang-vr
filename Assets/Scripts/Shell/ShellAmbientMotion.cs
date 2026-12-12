using UnityEngine;

namespace Shiguang.Shell
{
    public sealed class ShellAmbientMotion : MonoBehaviour
    {
        public Transform[] rings;
        public Transform core;
        public float coreSize = 0.32f;
        public Transform spin;
        public float spinSpeed = 6.0f;
        public Transform drift;
        public float driftSpeed = 2.0f;
        public Light[] breathing;
        public float[] breathingBase;

        private void Update()
        {
            if (rings != null)
                for (int index = 0; index < rings.Length; index++)
                    if (rings[index] != null) rings[index].Rotate(0, (5 + index * 3) * Time.deltaTime, 0, Space.Self);
            if (spin != null)
                spin.Rotate(0, spinSpeed * Time.deltaTime, 0, Space.Self);
            if (drift != null)
                drift.Rotate(0, driftSpeed * Time.deltaTime, 0, Space.Self);
            if (core != null)
            {
                float scale = 1 + Mathf.Sin(Time.unscaledTime * 1.3f) * 0.06f;
                core.localScale = Vector3.one * (coreSize * scale);
            }
            // The hall lights drift by a few percent so the stone never looks frozen.
            if (breathing != null)
                for (int index = 0; index < breathing.Length; index++)
                {
                    Light light = breathing[index];
                    if (light == null) continue;
                    float rest = breathingBase != null && index < breathingBase.Length ? breathingBase[index] : light.intensity;
                    light.intensity = rest * (1.0f + 0.06f * Mathf.Sin(Time.unscaledTime * 0.7f + index * 1.9f));
                }
        }
    }
}
