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

        [Test]
        public void Pip_Lands_On_Platform1_Top()
        {
            var platforms = new[]
            {
                new Platform(Tuning.Platform1Left, Tuning.Platform1Top),
                new Platform(Tuning.Platform2Left, Tuning.Platform2Top),
                new Platform(Tuning.Platform3Left, Tuning.Platform3Top),
            };

            var player = new Player(new Vector2(3.6f, 2.5f), platforms, isGrounded: false);
            const float dt = 1f / 60f;

            bool stood = false;
            for (int i = 0; i < 300; i++)
            {
                player.Simulate(dt);
                if (player.IsGrounded && player.Position.y == Tuning.Platform1Top)
                {
                    stood = true;
                    break;
                }
            }

            Assert.That(stood, Is.True);
            Assert.That(player.Position.y, Is.EqualTo(Tuning.Platform1Top));
            Assert.That(player.IsGrounded, Is.True);
            Assert.That(player.Position.x, Is.InRange(Tuning.Platform1Left, Tuning.Platform1Left + Tuning.PlatformWidth));
        }

        [Test]
        public void Pip_Hits_Underside_And_Stays_Off_Platform1()
        {
            var platforms = new[]
            {
                new Platform(Tuning.Platform1Left, Tuning.Platform1Top),
                new Platform(Tuning.Platform2Left, Tuning.Platform2Top),
                new Platform(Tuning.Platform3Left, Tuning.Platform3Top),
            };

            var player = new Player(new Vector2(3.6f, 0f), platforms, isGrounded: true);
            const float dt = 1f / 60f;

            player.Jump();

            bool onTop = false;
            for (int i = 0; i < 300; i++)
            {
                player.Simulate(dt);
                if (player.IsGrounded && player.Position.y == Tuning.Platform1Top)
                {
                    onTop = true;
                    break;
                }
            }

            Assert.That(onTop, Is.False);
            Assert.That(player.Position.y, Is.EqualTo(0f));
            Assert.That(player.IsGrounded, Is.True);
        }
    }
}
