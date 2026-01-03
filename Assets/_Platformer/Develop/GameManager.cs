using System.Collections.Generic;
using UnityEngine;

namespace _Platformer.Develop
{
    public class GameManager : MonoBehaviour
    {
        [SerializeField] private Character _character;
        [SerializeField] private Transform _startPoint;
        [SerializeField] private List<FallingPlatform> _fallingPlatforms;

        private void Update()
        {
            if (_character.IsDead && _character.gameObject.activeSelf == false)
            {
                ResetCharacter();
                ResetPlatforms();
            }
        }

        private void ResetCharacter()
        {
            _character.transform.position = _startPoint.position;
            _character.Revive();
            _character.gameObject.SetActive(true);
        }

        private void ResetPlatforms()
        {
            foreach (var fallingPlatform in _fallingPlatforms)
                fallingPlatform.Reset();
        }
    }
}
