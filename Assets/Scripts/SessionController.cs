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

        [SerializeField] private GameObject _resultPanel;        [SerializeField] private GameObject _titlePanel;
        private readonly GameSession _session = new GameSession();
        public GameSession Session => _session;

public void Awake()
        {
            _introText.text = introText;
            _startButton.onClick.AddListener(StartSession);

            // Wire up TitlePanel Play button

            // Set initial panel states
            _titlePanel.SetActive(true);
            _introPanel.SetActive(false);
            _gamePanel.SetActive(false);

            // Set title text
            var titleText = _titlePanel.GetComponentInChildren<Text>();
            if (titleText != null)
            {
                titleText.text = "The Vintage Shop: Restoring Memories";
                // Try to use legacy font
                var font = Resources.Load<Font>("LegacyRuntime");
                if (font != null) titleText.font = font;
            }            _resultPanel.SetActive(false);            var titlePlayButton = _titlePanel.GetComponentInChildren<Button>();
            if (titlePlayButton != null)
            {
                titlePlayButton.onClick.AddListener(() =>
                {
                    Session.Restart();
                    _restorationController.ResetView();
                    _titlePanel.SetActive(false);
                    _introPanel.SetActive(true);
                });

            // Wire up ResultPanel buttons
            var resultRestartButton = _resultPanel.GetComponentInChildren<Button>();
            if (resultRestartButton != null)
            {
                resultRestartButton.onClick.AddListener(() =>
                {
                    Session.Restart();
                    _restorationController.ResetView();
                    _resultPanel.SetActive(false);
                    _introPanel.SetActive(true);
                });
            }
            var resultMainMenuButton = _resultPanel.GetComponentInChildren<Button>();
            if (resultMainMenuButton != null)
            {
                resultMainMenuButton.onClick.AddListener(() =>
                {
                    Session.Restart();
                    _restorationController.ResetView();
                    _resultPanel.SetActive(false);
                    _titlePanel.SetActive(true);
                });
            }
            var resultNextCustomerButton = _resultPanel.GetComponentInChildren<Button>();
            if (resultNextCustomerButton != null)
            {
                resultNextCustomerButton.interactable = false;
                resultNextCustomerButton.onClick.AddListener(() =>
                {
                    // Next customer button is disabled
                });
            }            }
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

            // Show ResultPanel when game is won or lost
            if (_session.Phase == GamePhase.Won)
            {
                _resultPanel.SetActive(true);
                // Set headline and dialogue
                var headlineText = _resultPanel.GetComponentInChildren<Text>();
                if (headlineText != null)
                {
                    headlineText.text = "Restored!";
                }
                var dialogueText = _resultPanel.GetComponentInChildren<Text>();
                if (dialogueText != null)
                {
                    dialogueText.text = thankText;
                }
                var memoryImage = _resultPanel.GetComponentInChildren<Image>();
                if (memoryImage != null) memoryImage.gameObject.SetActive(true);
            }
            else if (_session.Phase == GamePhase.Lost)
            {
                _resultPanel.SetActive(true);
                // Set headline and dialogue
                var headlineText = _resultPanel.GetComponentInChildren<Text>();
                if (headlineText != null)
                {
                    headlineText.text = "The customer left";
                }
                var dialogueText = _resultPanel.GetComponentInChildren<Text>();
                if (dialogueText != null)
                {
                    dialogueText.text = leaveText;
                }
                var memoryImage = _resultPanel.GetComponentInChildren<Image>();
                if (memoryImage != null) memoryImage.gameObject.SetActive(false);
            }
            else
            {
                _resultPanel.SetActive(false);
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
