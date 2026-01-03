using UnityEngine;

namespace _Platformer.Develop
{
    public class Character : MonoBehaviour, IKillable
    {
        [SerializeField] private Rigidbody2D _rigidbody;
        [SerializeField] private PlayerInput _playerInput;

        [SerializeField] private ObstacleChecker _groundChecker;
        [SerializeField] private ObstacleChecker _ceilChecker;
        [SerializeField] private ObstacleChecker _wallCheckerRight;
        [SerializeField] private ObstacleChecker _wallCheckerLeft;

        [SerializeField] private TriggerDetector _triggerDetector;

        [SerializeField] private float _speed;
        [SerializeField] private float _jumpVelocity;
        [SerializeField] private float _gravity;
        [SerializeField] private float _wallGravity;

        private MoveHandler _moveHandler;
        private RotationHandler _rotationHandler;
        private GravityHandler _gravityHandler;
        private JumpHandler _jumpHandler;
        private CeilCheckHandler _ceilCheckHandler;

        public bool IsDead { get; private set; }
        public bool IsGrounded => _gravityHandler.IsGrounded;
        public Vector2 Velocity => _rigidbody.velocity;

        public void Kill() => IsDead = true;
        public void Revive() => IsDead = false;

        private void Awake()
        {
            _moveHandler = new MoveHandler(_rigidbody, _playerInput, _speed);
            _rotationHandler = new RotationHandler(transform, _rigidbody);
            _gravityHandler = new GravityHandler(_rigidbody, _groundChecker, _wallCheckerRight, _wallCheckerLeft, _gravity, _wallGravity);
            _jumpHandler = new JumpHandler(_rigidbody, _playerInput, _gravityHandler, _jumpVelocity);
            _ceilCheckHandler = new CeilCheckHandler(_rigidbody, _ceilChecker);
        }

        private void Update()
        {
            _moveHandler.Update();
            _rotationHandler.Update();
            _gravityHandler.Update();
            _jumpHandler.Update();
            _ceilCheckHandler.Update();
        }
    }
}
