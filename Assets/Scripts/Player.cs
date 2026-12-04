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

        public Vector2 Position { get; private set; }
        public Vector2 Velocity { get; private set; }
        public bool IsGrounded { get; private set; }

        public Player(Vector2 startPosition)
        {
            Position = startPosition;
            Velocity = Vector2.zero;
            IsGrounded = true;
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
            // Apply gravity first, then integrate position (semi-implicit Euler).
            Velocity = new Vector2(Velocity.x, Velocity.y - Tuning.Gravity * dt);
            Position += Velocity * dt;

            // Floor top is at y = 0.
            if (Position.y <= 0f)
            {
                Position = new Vector2(Position.x, 0f);
                Velocity = new Vector2(Velocity.x, 0f);
                IsGrounded = true;
            }
        }
    }
}
