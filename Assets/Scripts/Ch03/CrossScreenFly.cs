using System;
using System.Collections;
using UnityEngine;

namespace Shiguang.Ch03
{
    public sealed class CrossScreenFly : MonoBehaviour
    {
        public static void Fly(RectTransform card, Vector3 target, Action completed)
        {
            if (card == null)
            {
                completed?.Invoke();
                return;
            }
            CrossScreenFly fly = card.gameObject.AddComponent<CrossScreenFly>();
            fly.StartCoroutine(fly.Move(target, completed));
        }

        private IEnumerator Move(Vector3 target, Action completed)
        {
            Vector3 start = transform.position;
            Vector3 control = (start + target) * 0.5f + Vector3.up * 0.18f;
            float elapsed = 0.0f;
            while (elapsed < 0.52f)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.SmoothStep(0.0f, 1.0f, Mathf.Clamp01(elapsed / 0.52f));
                float inverse = 1.0f - t;
                transform.position = inverse * inverse * start + 2.0f * inverse * t * control + t * t * target;
                if (Camera.main != null)
                    transform.rotation = Quaternion.LookRotation(transform.position - Camera.main.transform.position);
                yield return null;
            }
            completed?.Invoke();
            Destroy(gameObject);
        }
    }
}
