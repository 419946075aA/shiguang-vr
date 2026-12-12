using UnityEngine;

namespace Shiguang.Core
{
    public sealed class PerformanceMonitor : MonoBehaviour
    {
        private float elapsed;
        private int frames;

        private void Start()
        {
            Debug.Log("SHIGUANG_RUNTIME_START " + Application.productName + " " + Application.version);
        }

        private void Update()
        {
            elapsed += Time.unscaledDeltaTime;
            frames++;
            if (elapsed < 5.0f)
                return;
            float fps = frames / elapsed;
            Debug.Log("SHIGUANG_FPS " + fps.ToString("0.0") + " SCENE " + UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
            elapsed = 0.0f;
            frames = 0;
        }
    }
}
