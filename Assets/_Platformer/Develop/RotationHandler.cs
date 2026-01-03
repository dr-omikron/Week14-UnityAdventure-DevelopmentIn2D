using UnityEngine;

namespace _Platformer.Develop
{
    public class RotationHandler
    {
        private readonly Transform _target;
        private readonly Rigidbody2D _rigidbody;

        public RotationHandler(Transform target, Rigidbody2D rigidbody)
        {
            _target = target;
            _rigidbody = rigidbody;
        }

        private Quaternion TurnRight => Quaternion.identity;
        private Quaternion TurnLeft => Quaternion.Euler(0, 180, 0);

        public void Update()
        {
            HandleRotation();
        }

        private void HandleRotation() => _target.rotation = GetRotationFrom(_rigidbody.velocity);

        private Quaternion GetRotationFrom(Vector2 velocity)
        {
            if(velocity.x > 0)
                return TurnRight;

            if(velocity.x < 0)
                return TurnLeft;

            return _target.rotation;
        }
    }
}
