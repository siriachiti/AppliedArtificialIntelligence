using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace LanternHollow
{
    public class RestorationController : MonoBehaviour
    {
        [SerializeField] private Text _statusText;
        [SerializeField] private Button _spongeButton;
        [SerializeField] private Button _glueButton;
        [SerializeField] private Button _sprayButton;
        [SerializeField] private Button _playButton;
        [SerializeField] private SessionController _sessionController;

        [SerializeField] private DefectSpot[] _defectSpots;
        [SerializeField] private Color _defaultButtonColor = new Color(1f, 1f, 1f);
        private GameSession _session;
        private Tool? _selectedTool;

        private void Awake()
        {
            _session = _sessionController.Session;

            _spongeButton.onClick.AddListener(OnSpongeClicked);
            _glueButton.onClick.AddListener(OnGlueClicked);
            _sprayButton.onClick.AddListener(OnSprayClicked);
            _playButton.onClick.AddListener(OnPlayClicked);

            RefreshStatus();
            HighlightSelectedTool();
        }

        public void SelectTool(Tool tool)
        {
            _selectedTool = tool;
            HighlightSelectedTool();
        }

        public void OnDefectClicked(DefectSpot spot)
        {
            if (_selectedTool == null)
            {
                return;
            }

            bool applied = _session.ApplyTool(_selectedTool.Value, spot.Target);
            if (applied)
            {
                spot.gameObject.SetActive(false);
            }

            RefreshStatus();
        }

        public void OnPlayClicked()
        {
            bool applied = _session.ApplyTool(Tool.Play, Target.Turntable);
            if (applied)
            {
                var playImage = _playButton.GetComponent<Image>();
                if (playImage != null) playImage.color = new Color(0.2f, 0.7f, 0.3f);
            }
            else
            {
                StartCoroutine(FlashPlayButtonRed());
            }
            RefreshStatus();
        }

        private IEnumerator FlashPlayButtonRed()
        {
            var playImage = _playButton.GetComponent<Image>();
            if (playImage != null) playImage.color = new Color(0.8f, 0.2f, 0.2f);
            yield return new WaitForSeconds(Tuning.PlayFlashSeconds);
            if (playImage != null) playImage.color = new Color(1f, 1f, 1f);
        }

        private void OnSpongeClicked()
        {
            SelectTool(Tool.Sponge);
        }

        private void OnGlueClicked()
        {
            SelectTool(Tool.Glue);
        }

        private void OnSprayClicked()
        {
            SelectTool(Tool.Spray);
        }

        private void RefreshStatus()
        {
            int percent = Mathf.RoundToInt(_session.Job.Progress * 100f);
            _statusText.text = $"Step: {_session.Job.Step} | Mistakes: {_session.Job.Mistakes} | Progress: {percent}%";
        }

        private void HighlightSelectedTool()
        {
            SetHighlight(_spongeButton, _selectedTool == Tool.Sponge);
            SetHighlight(_glueButton, _selectedTool == Tool.Glue);
            SetHighlight(_sprayButton, _selectedTool == Tool.Spray);
        }

        private static void SetHighlight(Button button, bool selected)
    {
        if (button.targetGraphic != null)
        {
            var rect = button.targetGraphic.transform as RectTransform;
            if (selected)
            {
                button.targetGraphic.color = new Color(1f, 0.85f, 0.55f);
                if (rect != null) rect.localScale = new Vector3(1.15f, 1.15f, 1f);
            }
            else
            {
                button.targetGraphic.color = new Color(1f, 1f, 1f);
                if (rect != null) rect.localScale = Vector3.one;
            }
        }
    }

        public void ResetView()
        {
            StopAllCoroutines();
            foreach (var spot in _defectSpots)
            {
                if (spot != null) spot.gameObject.SetActive(true);
            }
            _selectedTool = null;
            SetHighlight(_spongeButton, false);
            SetHighlight(_glueButton, false);
            SetHighlight(_sprayButton, false);
            if (_playButton.image != null) _playButton.image.color = _defaultButtonColor;
            RefreshStatus();
        }
    }
}