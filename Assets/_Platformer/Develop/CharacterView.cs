using UnityEngine;

namespace _Platformer.Develop
{
    public class CharacterView : MonoBehaviour
    {
        private readonly int _velocityXKey = Animator.StringToHash("VelocityX");
        private readonly int _velocityYKey = Animator.StringToHash("VelocityY");
        private readonly int _isGroundedKey = Animator.StringToHash("IsGrounded");

        [SerializeField] private Character _character;
        [SerializeField] private Animator _animator;
        [SerializeField] private ParticleSystem _killEffectPrefab;

        private ParticleSystem _killEffect;

        private void Update()
        {
            UpdateAnimatorParams();

            if (_character.IsDead && _killEffect ==null)
            {
                _character.gameObject.SetActive(false);
                _killEffect = Instantiate(_killEffectPrefab, _character.transform.position, Quaternion.identity);
            }
        }

        private void UpdateAnimatorParams()
        {
            _animator.SetFloat(_velocityXKey, Mathf.Abs(_character.Velocity.x));
            _animator.SetFloat(_velocityYKey, _character.Velocity.y);
            _animator.SetBool(_isGroundedKey, _character.IsGrounded);
        }
    }
}
