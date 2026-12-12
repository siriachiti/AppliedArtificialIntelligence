namespace LanternHollow
{
    using UnityEngine;
    using UnityEngine.UI;

    public class SessionController : MonoBehaviour
    {
        [SerializeField] private Text _clockText;
        [SerializeField] private Image _customerPlaceholder;
        [SerializeField] private Image _patienceFill;
        [SerializeField] private GameObject _introPanel;
        [SerializeField] private Text _introText;
        [SerializeField] private string introText = "Hello, dear. My wife Eleanor and I danced to this record every anniversary. It was scratched during our move, but I couldn't bear to throw it away. Could you help me hear our song once more?";
        [SerializeField] private Button _startButton;
        [SerializeField] private GameObject _gamePanel;

        private readonly GameSession _session = new GameSession();
        public GameSession Session => _session;

        private void Awake()
        {
            _introText.text = introText;
            _startButton.onClick.AddListener(StartSession);
        }

        private void Update()
        {
            _session.Tick(Time.deltaTime);

            int minutes = Mathf.FloorToInt(_session.Elapsed / 60f);
            int seconds = Mathf.FloorToInt(_session.Elapsed % 60f);
            _clockText.text = string.Format("{0:00}:{1:00}", minutes, seconds);

            switch (_session.CustomerAction)
            {
                case CustomerAction.Wait:
                    _customerPlaceholder.color = new Color(0f, 0.5f, 0.5f);
                    break; // teal
                case CustomerAction.Impatient:
                    _customerPlaceholder.color = new Color(1f, 0.5f, 0f);
                    break; // orange
                case CustomerAction.Leave:
                    _customerPlaceholder.color = new Color(0.5f, 0.5f, 0.5f);
                    break; // grey
                case CustomerAction.Thank:
                    _customerPlaceholder.color = new Color(0f, 0.75f, 0f);
                    break; // green
            }

            RectTransform fillRect = _patienceFill.rectTransform;
            fillRect.sizeDelta = new Vector2(300f * _session.Patience / Tuning.MaxPatience, fillRect.sizeDelta.y);
        }

        public void StartSession()
        {
            _session.Start();
            _introPanel.SetActive(false);
            _gamePanel.SetActive(true);
        }
    }
}
