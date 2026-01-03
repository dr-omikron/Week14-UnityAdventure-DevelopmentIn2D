using UnityEngine;

namespace _Platformer.Develop
{
    public class CeilCheckHandler
    {
        private readonly Rigidbody2D _rigidbody;
        private readonly ObstacleChecker _ceilChecker;

        public CeilCheckHandler(Rigidbody2D rigidbody, ObstacleChecker ceilChecker)
        {
            _rigidbody = rigidbody;
            _ceilChecker = ceilChecker;
        }

        public void Update()
        {
            HandleCeil();
        }

        private void HandleCeil()
        {
            if (_ceilChecker.IsTouched())
            {
                float velocityY = Mathf.Min(0, _rigidbody.velocity.y);
                SetYVelocity(velocityY);
            }
        }

        private void SetYVelocity(float yVelocity) => _rigidbody.velocity = new Vector2(_rigidbody.velocity.x, yVelocity);
    }
}
