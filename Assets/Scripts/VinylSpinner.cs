namespace LanternHollow
{
    using UnityEngine;

    public class VinylSpinner : MonoBehaviour
    {
        private void OnEnable()
        {
            transform.localRotation = Quaternion.identity;
        }

        private void Update()
        {
            var rect = transform as RectTransform;
            if (rect != null)
            {
                rect.Rotate(0f, 0f, -Tuning.VinylSpinDegreesPerSecond * Time.deltaTime);
            }
        }
    }
}
