using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace _Platformer.Develop
{
    public class PointByPointMover : MonoBehaviour
    {
        [SerializeField] private List<Transform> _points = new List<Transform>();
        [SerializeField] private float _timeBetweenMoves;
        [SerializeField] private float _speed;

        private Queue<Vector2> _pointsPositions;
        private Vector2 _currentTarget;

        private void Awake()
        {
            _pointsPositions = new Queue<Vector2>();
            
            foreach(var point in _points)
                _pointsPositions.Enqueue(point.position);

            StartCoroutine(ProcessMove());
        }

        private IEnumerator ProcessMove()
        {
            while (true)
            {
                SwitchPoint();

                Vector2 startPosition = transform.position;
                Vector2 endPosition = _currentTarget;

                float timeForMovement = (endPosition - startPosition).magnitude / _speed;

                float progress = 0;

                while (progress < timeForMovement)
                {
                    transform.position = Vector3.Lerp(startPosition, endPosition, progress / timeForMovement);
                    progress += Time.deltaTime;
                    yield return null;
                }

                yield return new WaitForSeconds(_timeBetweenMoves);
            }
        }

        private void SwitchPoint()
        {
            _currentTarget = _pointsPositions.Dequeue();
            _pointsPositions.Enqueue(_currentTarget);
        }
    }
}
