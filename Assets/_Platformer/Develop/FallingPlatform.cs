using UnityEngine;

namespace _Platformer.Develop
{
    public class FallingPlatform : MonoBehaviour, ITriggerable, IKillable
    {
        [SerializeField] private Collider2D _collider;
        [SerializeField] private Rigidbody2D _rigidbody;

        [SerializeField] private float _timeToFalling;

        private Timer _timer;
        private Vector2 _startPosition;

        private void Awake()
        {
            _timer = new Timer(this);
            _startPosition = transform.position;

            Reset();
        }

        public void Triggered()
        {
            _timer.SetTime(_timeToFalling);
            _timer.StartProcess();
        }

        private void Update()
        {
            if (_timer.TimeIsUp && _rigidbody.isKinematic)
                _rigidbody.bodyType = RigidbodyType2D.Dynamic;
        }

        public void Reset()
        {
            _timer.StopProcess();
            transform.position = _startPosition;
            _rigidbody.bodyType = RigidbodyType2D.Kinematic;
            gameObject.SetActive(true);
        }

        public void Kill() => gameObject.SetActive(false);
    }
}
