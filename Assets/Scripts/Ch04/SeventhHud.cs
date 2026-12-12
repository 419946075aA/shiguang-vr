using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Shiguang.Ch04
{
    /// <summary>
    /// Small always-visible HUD above the two workstation monitors.  Keeps the
    /// chapter objective, the latest hint and the 23:40 night clock in view while
    /// the player works on either screen, so the game no longer depends on the
    /// tiny phone subtitle for feedback.
    /// </summary>
    public sealed class SeventhHud : MonoBehaviour
    {
        [SerializeField] private TMP_Text objective;
        [SerializeField] private TMP_Text hint;
        [SerializeField] private TMP_Text clock;
        [SerializeField] private Image progressFill;

        private float startSeconds = 23.0f * 3600.0f + 40.0f * 60.0f;
        private int displayedMinute = -1;

        public void RestoreTime(int playSeconds)
        {
            startSeconds = 23 * 3600 + 40 * 60 + playSeconds - Time.time;
            UpdateClock();
        }

        public void Configure(TMP_Text objectiveText, TMP_Text hintText, TMP_Text clockText, Image fill)
        {
            objective = objectiveText;
            hint = hintText;
            clock = clockText;
            progressFill = fill;
            UpdateClock();
        }

        public void SetObjective(string value)
        {
            if (objective != null)
                objective.text = value ?? string.Empty;
        }

        public void SetHint(string value)
        {
            if (hint != null)
                hint.text = string.IsNullOrEmpty(value) ? "看向桌面，开始今晚的最后一版。" : value;
        }

        public void SetProgress(int done, int total)
        {
            if (progressFill != null)
                progressFill.fillAmount = total <= 0 ? 0.0f : Mathf.Clamp01((float)done / total);
        }

        private void Update()
        {
            UpdateClock();
        }

        private void UpdateClock()
        {
            if (clock == null)
                return;
            int total = Mathf.FloorToInt(startSeconds + Time.time);
            if (displayedMinute == total / 60) return;
            displayedMinute = total / 60;
            int hour = total / 3600 % 24;
            int minute = total / 60 % 60;
            clock.text = hour.ToString("00") + ":" + minute.ToString("00");
        }
    }
}
