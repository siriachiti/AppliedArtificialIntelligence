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
            _session.ApplyTool(Tool.Play, Target.Turntable);
            RefreshStatus();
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
                button.targetGraphic.color = selected ? new Color(1f, 0.9f, 0.4f) : Color.white;
            }
        }
    }
}