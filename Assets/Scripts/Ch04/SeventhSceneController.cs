using System.Collections;
using UnityEngine;

namespace Shiguang.Ch04
{
    public sealed class SeventhSceneController : MonoBehaviour
    {
        [SerializeField] private Transform acrylicBox;
        [SerializeField] private Renderer obstacleLight;
        [SerializeField] private Light keyLight;
        [SerializeField] private SeventhAudioController audio;
        private Color ambientInitial;
        private float keyInitial;

        private void Awake()
        {
            ambientInitial = RenderSettings.ambientLight;
            keyInitial = keyLight != null ? keyLight.intensity : 0.5f;
        }

        public void RestoreCourtyard()
        {
            if (acrylicBox != null)
                acrylicBox.localPosition += new Vector3(0.30f, 0.0f, 0.10f);
            audio.PlaySfx("sfx_acrylic_place");
            audio.PlaySfx("sfx_bind_paper");
            audio.PlayMusic("music_merge");
            audio.RestoreRain();
        }

        public void NewCourtyard()
        {
            if (acrylicBox != null)
                acrylicBox.localPosition += new Vector3(0.30f, 0.0f, 0.10f);
            audio.PlayMusic("music_merge");
            audio.RestoreRain();
        }

        public void Submitted()
        {
            audio.Submit();
            audio.PlaySfx("sfx_submit_ok");
            StartCoroutine(PauseObstacleLight());
        }

        public void EndChapter(string ending)
        {
            audio.EndChapter(ending);
            audio.PlaySfx("sfx_lights_on");
            StartCoroutine(BrightenHall());
        }

        private IEnumerator PauseObstacleLight()
        {
            if (obstacleLight == null) yield break;
            obstacleLight.enabled = false;
            yield return new WaitForSeconds(2.0f);
            obstacleLight.enabled = true;
        }

        private IEnumerator BrightenHall()
        {
            Color target = new Color(0.9f, 0.9f, 0.9f);
            float elapsed = 0.0f;
            while (elapsed < 3.0f)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.SmoothStep(0.0f, 1.0f, Mathf.Clamp01(elapsed / 3.0f));
                RenderSettings.ambientLight = Color.Lerp(ambientInitial, target, t);
                if (keyLight != null) keyLight.intensity = Mathf.Lerp(keyInitial, 1.0f, t);
                yield return null;
            }
        }
    }
}
