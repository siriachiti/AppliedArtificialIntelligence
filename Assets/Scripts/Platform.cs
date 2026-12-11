using UnityEngine;

namespace LanternHollow
{
    /// <summary>
    /// Static platform. Pip can land on its top surface.
    /// </summary>
    public class Platform
    {
        public float Left { get; }
        public float Right { get; }
        public float Top { get; }
        public float Bottom { get; }

        public Platform(float left, float top)
        {
            Left = left;
            Right = left + Tuning.PlatformWidth;
            Top = top;
            Bottom = top - Tuning.PlatformHeight;
        }

        public bool Overlaps(float left, float right)
        {
            return right > Left && left < Right;
        }
    }
}
