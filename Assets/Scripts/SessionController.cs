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

        [SerializeField] private RestorationController _restorationController;
        [SerializeField] private string thankText = "Oh, bless you... it sounds just as sweet as the evening we danced in the sunlit garden.";
        [SerializeField] private string leaveText = "Never mind... Thank you for trying anyway.";

        [SerializeField] private GameObject _resultPanel;
        [SerializeField] private GameObject _titlePanel;

        [SerializeField] private Button _titlePlayButton;
        [SerializeField] private Button _restartButton;
        [SerializeField] private Button _mainMenuButton;
        [SerializeField] private Button _nextCustomerButton;

        [SerializeField] private Text _resultHeadline;
        [SerializeField] private Text _resultDialogue;
        [SerializeField] private GameObject _memoryImage;

        private readonly GameSession _session = new GameSession();
        public GameSession Session => _session;

        private GamePhase _lastPhase;

        public void Awake()
        {
            _introText.text = introText;
            _startButton.onClick.AddListener(StartSession);

            if (_titlePlayButton != null)
            {
                _titlePlayButton.onClick.AddListener(() =>
                {
                    Session.Restart();
                    _restorationController.ResetView();
                    _titlePanel.SetActive(false);
                    _introPanel.SetActive(true);
                });
            }

            if (_restartButton != null)
            {
                _restartButton.onClick.AddListener(() =>
                {
                    Session.Restart();
                    _restorationController.ResetView();
                    _resultPanel.SetActive(false);
                    _introPanel.SetActive(true);
                });
            }

            if (_mainMenuButton != null)
            {
                _mainMenuButton.onClick.AddListener(() =>
                {
                    Session.Restart();
                    _restorationController.ResetView();
                    _resultPanel.SetActive(false);
                    _titlePanel.SetActive(true);
                });
            }

            if (_nextCustomerButton != null)
            {
                _nextCustomerButton.interactable = false;
                _nextCustomerButton.onClick.AddListener(() =>
                {
                    // Next customer button is disabled
                });
            }

            _titlePanel.SetActive(true);
            _introPanel.SetActive(false);
            _gamePanel.SetActive(false);

            _resultPanel.SetActive(false);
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
                    break;
                case CustomerAction.Impatient:
                    _customerPlaceholder.color = new Color(1f, 0.5f, 0f);
                    break;
                case CustomerAction.Leave:
                    _customerPlaceholder.color = new Color(0.5f, 0.5f, 0.5f);
                    break;
                case CustomerAction.Thank:
                    _customerPlaceholder.color = new Color(0f, 0.75f, 0f);
                    break;
            }

            RectTransform fillRect = _patienceFill.rectTransform;
            fillRect.sizeDelta = new Vector2(300f * _session.Patience / Tuning.MaxPatience, fillRect.sizeDelta.y);

            if (_session.Phase == GamePhase.Won || _session.Phase == GamePhase.Lost)
            {
                if (_lastPhase != _session.Phase)
                {
                    _lastPhase = _session.Phase;
                    _gamePanel.SetActive(false);
                    _resultPanel.SetActive(true);
                    if (_resultHeadline != null)
                    {
                        switch (_session.Phase)
                        {
                            case GamePhase.Won:
                                _resultHeadline.text = "Restored!";
                                break;
                            case GamePhase.Lost:
                                _resultHeadline.text = "The customer left";
                                break;
                        }
                    }
                    if (_resultDialogue != null)
                    {
                        switch (_session.Phase)
                        {
                            case GamePhase.Won:
                                _resultDialogue.text = thankText;
                                break;
                            case GamePhase.Lost:
                                _resultDialogue.text = leaveText;
                                break;
                        }
                    }
                    if (_memoryImage != null)
                    {
                        switch (_session.Phase)
                        {
                            case GamePhase.Won:
                                _memoryImage.SetActive(true);
                                break;
                            case GamePhase.Lost:
                                _memoryImage.SetActive(false);
                                break;
                        }
                    }
                }
            }
            else
            {
                if (_lastPhase != _session.Phase)
                {
                    _lastPhase = _session.Phase;
                    _resultPanel.SetActive(false);
                }
            }
        }

        public void StartSession()
        {
            _session.Start();
            _introPanel.SetActive(false);
            _gamePanel.SetActive(true);
        }
    }
}