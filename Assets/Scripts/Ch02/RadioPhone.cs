using Shiguang.Interaction;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.XR;

namespace Shiguang.Ch02
{
    public sealed class RadioPhone : MonoBehaviour, IVRPointerTarget
    {
        [SerializeField] private AudioSource ringSource;
        public UnityEvent onAnswer = new UnityEvent();
        private bool ringing;
        public bool IsRinging => ringing;

        public void StartRinging()
        {
            ringing = true;
            if (ringSource != null)
            {
                ringSource.loop = true;
                ringSource.Play();
            }
        }

        public void StopRinging()
        {
            ringing = false;
            if (ringSource != null)
                ringSource.Stop();
        }

        private void Update()
        {
            if (ringing && Camera.main != null && Vector3.Distance(transform.position, Camera.main.transform.position) < 0.25f)
                Answer();
        }

        public void OnPointerClick(XRNode node)
        {
            Answer();
        }

        public void OnPointerEnter(XRNode node) { }
        public void OnPointerExit(XRNode node) { }

        private void Answer()
        {
            if (!ringing)
                return;
            StopRinging();
            onAnswer?.Invoke();
        }
    }
}
