using UnityEngine;
namespace LanternHollow
{
    /// <summary>
    /// Plain C# game logic for Pip. Not a MonoBehaviour; owned by PlayerController.
    /// Position is the feet: the box centre is BoxHeight / 2 above it.
    /// All numbers come from Tuning.cs; multiply by dt everywhere.
    /// </summary>
    public class Player
    {
        public const float BoxWidth = 0.32f;
        public const float BoxHeight = 0.48f;
        private const float BoxHalfWidth = BoxWidth * 0.5f;

        public Vector2 Position { get; private set; }
        public Vector2 Velocity { get; private set; }
        public bool IsGrounded { get; private set; }

        private readonly Platform[] _platforms;

        public Player(Vector2 startPosition, Platform[] platforms = null, bool isGrounded = true)
        {
            Position = startPosition;
            Velocity = Vector2.zero;
            _platforms = platforms;
            IsGrounded = isGrounded;
        }

        public void Move(float horizontalInput, float dt)
        {
            Position += new Vector2(horizontalInput * Tuning.MoveSpeed * dt, 0f);
        }

        public void Jump()
        {
            if (!IsGrounded)
            {
                return;
            }
            Velocity = new Vector2(Velocity.x, Tuning.JumpSpeed);
            IsGrounded = false;
        }

        public void Simulate(float dt)
        {
            // Remember last-frame feet position for the landing rule.
            float oldY = Position.y;
            float oldHeadY = oldY + BoxHeight;
            float left = Position.x - BoxHalfWidth;
            float right = Position.x + BoxHalfWidth;

            // Y axis first (move X and Y separately).
            if (!IsGrounded)
            {
                Velocity = new Vector2(Velocity.x, Velocity.y - Tuning.Gravity * dt);
            }

            float newY = oldY + Velocity.y * dt;

            // Platform landing / head-hit (AABB overlap).
            bool landed = false;
            if (_platforms != null)
            {
                foreach (var platform in _platforms)
                {
                    if (!platform.Overlaps(left, right))
                    {
                        continue;
                    }

                    // Land only when falling and feet were above the platform top last frame.
                    if (Velocity.y < 0f && oldY > platform.Top && newY <= platform.Top)
                    {
                        newY = platform.Top;
                        Velocity = new Vector2(Velocity.x, 0f);
                        IsGrounded = true;
                        landed = true;
                        break;
                    }

                    // Hit the underside when rising.
                    if (Velocity.y > 0f && oldHeadY < platform.Bottom && newY + BoxHeight >= platform.Bottom)
                    {
                        newY = platform.Bottom - BoxHeight;
                        Velocity = new Vector2(Velocity.x, 0f);
                        landed = true;
                        break;
                    }
                }
            }

            Position = new Vector2(Position.x, newY);

            // Floor top is at y = 0.
            if (!landed && Position.y <= 0f)
            {
                Position = new Vector2(Position.x, 0f);
                Velocity = new Vector2(Velocity.x, 0f);
                IsGrounded = true;
            }

            // X axis separately.
            Position += new Vector2(Velocity.x * dt, 0f);
        }
    }
}
