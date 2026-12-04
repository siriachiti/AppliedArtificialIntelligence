using NUnit.Framework;
using UnityEngine;

namespace LanternHollow.Tests
{
    public class PlayerTests
    {
        [Test]
        public void Jump_Peaks_Around_0_96_Units()
        {
            // Fails outright if JumpSpeed has been changed from its tuned value.
            Assert.That(Tuning.JumpSpeed, Is.EqualTo(5.88f));

            var player = new Player(Vector2.zero);
            player.Jump();

            float peakY = player.Position.y;
            const float dt = 1f / 60f;

            for (int i = 0; i < 90; i++)
            {
                player.Simulate(dt);
                if (player.Position.y > peakY)
                {
                    peakY = player.Position.y;
                }
            }

            // Analytic peak is JumpSpeed^2 / (2 * Gravity) ≈ 0.96 u.
            Assert.That(peakY, Is.InRange(0.85f, 1.05f));
        }
    }
}
