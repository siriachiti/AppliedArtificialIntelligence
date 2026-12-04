using UnityEngine;

namespace LanternHollow
{
    /// <summary>
    /// MonoBehaviour that drives a Player: reads input, moves the transform.
    /// The transform position is the box centre, which sits BoxHeight / 2
    /// above the player's feet position.
    /// </summary>
    public class PlayerController : MonoBehaviour
    {
        private Player _player;

        private void Awake()
        {
            // Feet start on the floor (y = 0); the box centre is 0.24 above.
            _player = new Player(Vector2.zero);
            transform.position = _player.Position + new Vector2(0f, Player.BoxHeight * 0.5f);
        }

        private void Update()
        {
            float dt = Time.deltaTime;

            float horizontal = Input.GetAxisRaw("Horizontal"); // arrow keys
            _player.Move(horizontal, dt);

            if (Input.GetKeyDown(KeyCode.Space))
            {
                _player.Jump();
            }

            _player.Simulate(dt);

            transform.position = _player.Position + new Vector2(0f, Player.BoxHeight * 0.5f);
        }
    }
}
