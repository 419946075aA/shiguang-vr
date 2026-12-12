using System.Collections;
using UnityEngine;

namespace Shiguang.Ch02
{
    [RequireComponent(typeof(CanvasGroup))]
    public sealed class TitleCardFade : MonoBehaviour
    {
        private IEnumerator Start()
        {
            CanvasGroup group = GetComponent<CanvasGroup>();
            group.alpha = 0.0f;
            float elapsed = 0.0f;
            while (elapsed < 0.6f)
            {
                elapsed += Time.deltaTime;
                group.alpha = Mathf.Clamp01(elapsed / 0.6f);
                yield return null;
            }
            yield return new WaitForSeconds(0.9f);
            elapsed = 0.0f;
            while (elapsed < 0.6f)
            {
                elapsed += Time.deltaTime;
                group.alpha = 1.0f - Mathf.Clamp01(elapsed / 0.6f);
                yield return null;
            }
            gameObject.SetActive(false);
        }
    }
}
