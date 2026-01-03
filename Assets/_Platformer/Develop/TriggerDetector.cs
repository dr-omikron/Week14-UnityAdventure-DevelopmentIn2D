using UnityEngine;

namespace _Platformer.Develop
{
    public class TriggerDetector : MonoBehaviour
    {
        [SerializeField] private CapsuleCollider2D _collider;

        private void OnTriggerEnter2D(Collider2D other)
        {
            ITriggerable triggerable = other.GetComponent<ITriggerable>();

            if (triggerable != null)
                triggerable.Triggered();
        }
    }
}
