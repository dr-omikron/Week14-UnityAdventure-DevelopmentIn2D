using UnityEngine;

namespace _Platformer.Develop
{
    public class JumpHandler
    {
        private readonly Rigidbody2D _rigidbody;
        private readonly PlayerInput _playerInput;
        private readonly GravityHandler _gravityHandler;
        private readonly float _jumpVelocity;

        private bool _isWallJumped;

        public JumpHandler(Rigidbody2D rigidbody, PlayerInput playerInput, GravityHandler gravityHandler, float jumpVelocity)
        {
            _rigidbody = rigidbody;
            _playerInput = playerInput;
            _gravityHandler = gravityHandler;
            _jumpVelocity = jumpVelocity;
        }

        public void Update()
        {
            if (_playerInput.JumpPressed && _gravityHandler.IsGrounded)
                SetYVelocity(_jumpVelocity);

            if (_playerInput.JumpPressed && _gravityHandler.IsOnlyWallTouched && _isWallJumped == false)
            {
                SetYVelocity(_jumpVelocity);
                _isWallJumped = true;
            }

            if(_gravityHandler.IsWallTouched == false || _gravityHandler.IsGrounded)
                _isWallJumped = false;

            _gravityHandler.SetIsWallJumped(_isWallJumped);
        }

        private void SetYVelocity(float yVelocity) => _rigidbody.velocity = new Vector2(_rigidbody.velocity.x, yVelocity);
    }
}
