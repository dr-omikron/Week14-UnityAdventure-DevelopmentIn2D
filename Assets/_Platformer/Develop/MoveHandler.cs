using UnityEngine;

namespace _Platformer.Develop
{
    public class MoveHandler
    {
        private readonly Rigidbody2D _rigidbody;
        private readonly PlayerInput _playerInput;
        private readonly float _speed;

        public MoveHandler(Rigidbody2D rigidbody, PlayerInput playerInput, float speed)
        {
            _rigidbody = rigidbody;
            _playerInput = playerInput;
            _speed = speed;
        }

        public void Update()
        {
            HandleMove();
        }

        private void HandleMove()
        {
            float horizontalVelocity = _playerInput.XInput * _speed;
            SetXVelocity(horizontalVelocity);
        }

        private void SetXVelocity(float xVelocity) => _rigidbody.velocity = new Vector2(xVelocity, _rigidbody.velocity.y);
    }
}
