using System.Collections;
using UnityEngine;

namespace _Platformer.Develop
{
    public class Timer
    {
        private float _timeLimit;
        private float _currentTime;

        private readonly MonoBehaviour _coroutineRunner;
        private Coroutine _process;

        public Timer(MonoBehaviour coroutineRunner)
        {
            _coroutineRunner = coroutineRunner;
        }

        public bool TimeIsUp { get; private set; }

        public void SetTime(float time)
        {
            if(time <= 0)
                Debug.LogError("Time must be greater than zero");

            _timeLimit = time;
            _currentTime = _timeLimit;
        }

        public void StartProcess()
        {
            StopProcess();
            _process = _coroutineRunner.StartCoroutine(Process());
        }

        public void StopProcess()
        {
            TimeIsUp = false;

            if(_process != null)
            {
                _coroutineRunner.StopCoroutine(_process);
                _process = null;
            }
        }

        private IEnumerator Process()
        {
            while (_currentTime > 0)
            {
                _currentTime -= Time.deltaTime;

                if(_currentTime < 0)
                    _currentTime = 0;

                yield return null;
            }

            TimeIsUp = true;
            _process = null;
        }

    }
}
