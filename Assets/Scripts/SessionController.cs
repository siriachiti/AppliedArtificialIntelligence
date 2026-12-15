namespace LanternHollow
{
    using System.Collections;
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

        [SerializeField] private GameObject _turntableView;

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
                StopAllCoroutines();
                _turntableView.SetActive(false);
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
                StopAllCoroutines();
                _turntableView.SetActive(false);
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
                StopAllCoroutines();
                _turntableView.SetActive(false);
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

        _customerPlaceholder.sprite = _arthurWait;
        _customerPlaceholder.color = new Color(1f, 1f, 1f);
        _lastAction = CustomerAction.Wait;
    }

        [SerializeField] private Sprite _arthurWait;
        [SerializeField] private Sprite _arthurImpatient;
        [SerializeField] private Sprite _arthurLeave;
        [SerializeField] private Sprite _arthurThank;

        private CustomerAction _lastAction;


private void Update()
    {
        _session.Tick(Time.deltaTime);

        int minutes = Mathf.FloorToInt(_session.Elapsed / 60f);
        int seconds = Mathf.FloorToInt(_session.Elapsed % 60f);
        _clockText.text = string.Format("{0:00}:{1:00}", minutes, seconds);

        var action = _session.CustomerAction;
        if (action != _lastAction)
        {
            _lastAction = action;
            switch (action)
            {
                case CustomerAction.Wait:
                    _customerPlaceholder.sprite = _arthurWait;
                    break;
                case CustomerAction.Impatient:
                    _customerPlaceholder.sprite = _arthurImpatient;
                    break;
                case CustomerAction.Leave:
                    _customerPlaceholder.sprite = _arthurLeave;
                    break;
                case CustomerAction.Thank:
                    _customerPlaceholder.sprite = _arthurThank;
                    break;
            }
            _customerPlaceholder.color = new Color(1f, 1f, 1f);
        }

        RectTransform fillRect = _patienceFill.rectTransform;
        fillRect.sizeDelta = new Vector2(300f * _session.Patience / Tuning.MaxPatience, fillRect.sizeDelta.y);

        if (_session.Phase == GamePhase.Won || _session.Phase == GamePhase.Lost)
        {
            if (_lastPhase != _session.Phase)
            {
                _lastPhase = _session.Phase;
                _gamePanel.SetActive(false);

                if (_session.Phase == GamePhase.Won)
                {
                    _turntableView.SetActive(true);
                    StartCoroutine(ShowResultAfterSpin());
                }
                else
                {
                    _resultPanel.SetActive(true);
                    if (_resultHeadline != null)
                    {
                        _resultHeadline.text = "The customer left";
                    }
                    if (_resultDialogue != null)
                    {
                        _resultDialogue.text = leaveText;
                    }
                    if (_memoryImage != null)
                    {
                        _memoryImage.SetActive(false);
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

        private IEnumerator ShowResultAfterSpin()
        {
            yield return new WaitForSeconds(Tuning.TurntableSpinSeconds);
            _turntableView.SetActive(false);
            _resultPanel.SetActive(true);
            if (_resultHeadline != null)
            {
                _resultHeadline.text = "Restored!";
            }
            if (_resultDialogue != null)
            {
                _resultDialogue.text = thankText;
            }
            if (_memoryImage != null)
            {
                _memoryImage.SetActive(true);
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