using UnityEngine;

namespace _Platformer.Develop
{
    public class GravityHandler
    {
        private readonly Rigidbody2D _rigidbody;

        private readonly ObstacleChecker _groundChecker;
        private readonly ObstacleChecker _wallCheckerRight;
        private readonly ObstacleChecker _wallCheckerLeft;

        private readonly float _gravity;
        private readonly float _wallGravity;

        private bool _isWallJumped;

        public GravityHandler(
            Rigidbody2D rigidbody, 
            ObstacleChecker groundChecker, 
            ObstacleChecker wallCheckerRight, 
            ObstacleChecker wallCheckerLeft, 
            float gravity, 
            float wallGravity)
        {
            _groundChecker = groundChecker;
            _wallCheckerRight = wallCheckerRight;
            _wallCheckerLeft = wallCheckerLeft;
            _gravity = gravity;
            _wallGravity = wallGravity;
            _rigidbody = rigidbody;
        }

        public bool IsGrounded => _groundChecker.IsTouched();
        public bool IsOnlyWallTouched => IsWallTouched && IsGrounded == false;
        public bool IsWallTouched => _wallCheckerRight.IsTouched() || _wallCheckerLeft.IsTouched();
        private float VelocityY => _rigidbody.velocity.y;

        public void Update()
        {
            if(IsGrounded && VelocityY <= 0)
                _rigidbody.velocity = new Vector2(_rigidbody.velocity.x, 0);

            if(IsGrounded == false && IsWallTouched == false || IsOnlyWallTouched && VelocityY > 0 || _isWallJumped)
                HandleGravity(_gravity);

            if(IsOnlyWallTouched && VelocityY <= 0 && _isWallJumped == false)
                HandleGravity(_wallGravity);
        }

        public void SetIsWallJumped(bool isJumped) => _isWallJumped = isJumped;

        private void HandleGravity(float gravity)
        {
            float velocity = gravity * Time.deltaTime;
            AddGravity(velocity);
        }

        private void AddGravity(float yVelocity)
        {

            _rigidbody.velocity += new Vector2(0, yVelocity);
        }
    }
}
