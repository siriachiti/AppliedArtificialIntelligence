using UnityEngine;
using UnityEngine.UI;

namespace LanternHollow
{
    public class DefectSpot : MonoBehaviour
    {
        [SerializeField] private Target _target;
        [SerializeField] private RestorationController _controller;

        public Target Target => _target;

        private void Awake()
        {
            GetComponent<Button>().onClick.AddListener(OnClicked);
        }

        private void OnClicked()
        {
            _controller?.OnDefectClicked(this);
        }
    }
}