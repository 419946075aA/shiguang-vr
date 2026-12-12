using DG.Tweening;
using UnityEngine;

namespace Shiguang.Interaction
{
    public sealed class HoloIntroController : MonoBehaviour
    {
        [SerializeField] private HoloStoryController story;
        [SerializeField] private HoloSceneDirector director;
        [SerializeField] private HoloWindowController windowsController;
        [SerializeField] private HoloEvidenceController evidence;
        [SerializeField] private CanvasGroup group;
        [SerializeField] private CanvasGroup[] sections;
        [SerializeField] private HoloWindow[] windows;
        [SerializeField] private HoloEnergyCore energy;

        private Sequence sequence;
        private bool visible;

        public bool IsVisible => visible;

        public void Configure(HoloStoryController flow, HoloSceneDirector sceneDirector, HoloWindowController owner, HoloEvidenceController evidenceSystem, CanvasGroup canvasGroup, CanvasGroup[] introSections, HoloWindow[] chapterWindows, HoloEnergyCore core)
        {
            story = flow;
            director = sceneDirector;
            windowsController = owner;
            evidence = evidenceSystem;
            group = canvasGroup;
            sections = introSections;
            windows = chapterWindows;
            energy = core;
        }

        private void Start()
        {
            if (evidence != null) evidence.EnsureLoaded();
            if (evidence != null && (evidence.State.act != 0 || evidence.State.prologueChoice >= 0))
            {
                gameObject.SetActive(false);
                return;
            }
            ShowIntro();
        }

        private void ShowIntro()
        {
            visible = true;
            gameObject.SetActive(true);
            if (story != null) story.SetPaused(true);
            if (director != null) director.SetPaused(true);
            if (windowsController != null) windowsController.enabled = false;
            if (windowsController != null)
                foreach (HoloEvidenceChip chip in windowsController.ActiveChips) chip.gameObject.SetActive(false);
            if (windows != null)
                foreach (HoloWindow window in windows) window.gameObject.SetActive(false);
            group.alpha = 0.0f;
            transform.localScale *= 0.985f;
            foreach (CanvasGroup section in sections) section.alpha = 0.0f;
            sequence?.Kill();
            sequence = DOTween.Sequence();
            sequence.Append(group.DOFade(1.0f, 1.0f).SetEase(Ease.OutQuad));
            sequence.Join(transform.DOScale(transform.localScale / 0.985f, 1.35f).SetEase(Ease.OutCubic));
            for (int i = 0; i < sections.Length; i++)
                sequence.Insert(0.35f + i * 0.24f, sections[i].DOFade(1.0f, 0.85f).SetEase(Ease.OutCubic));
            Debug.Log("SHIGUANG_HOLO_INTRO_READY");
        }

        public void PreviewIntro()
        {
            if (group != null) group.alpha = 1.0f;
            if (sections != null)
                foreach (CanvasGroup section in sections) section.alpha = 1.0f;
        }

        public void BeginReview()
        {
            if (!visible) return;
            visible = false;
            sequence?.Kill();
            Collider collider = GetComponent<Collider>();
            if (collider != null) collider.enabled = false;
            sequence = DOTween.Sequence();
            sequence.Append(group.DOFade(0.0f, 0.72f).SetEase(Ease.InOutSine));
            sequence.Join(transform.DOScale(transform.localScale * 1.015f, 0.82f).SetEase(Ease.InOutSine));
            sequence.AppendCallback(() => Restore(true));
            Debug.Log("SHIGUANG_HOLO_INTRO_BEGIN");
        }

        public void SkipForPreview()
        {
            visible = false;
            sequence?.Kill();
            Restore(false);
        }

        private void Restore(bool animate)
        {
            if (story != null) story.SetPaused(false);
            if (director != null) director.SetPaused(false);
            if (windowsController != null) windowsController.enabled = true;
            if (animate && energy != null) energy.PlayOpening();
            if (windows != null)
            {
                for (int i = 0; i < windows.Length; i++)
                {
                    if (animate) windows[i].PlayEntrance(i * 0.14f);
                    else windows[i].ShowImmediately();
                }
            }
            gameObject.SetActive(false);
            Debug.Log("SHIGUANG_HOLO_INTRO_COMPLETE");
        }

        private void OnDestroy()
        {
            sequence?.Kill();
        }
    }
}
