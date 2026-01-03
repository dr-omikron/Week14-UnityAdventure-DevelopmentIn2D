using UnityEngine;

namespace _Platformer.Develop
{
    public class KillZone : MonoBehaviour
    {
        [SerializeField] private Collider2D _collider2D;

        private void OnTriggerEnter2D(Collider2D other)
        {
            IKillable killable = other.gameObject.GetComponent<IKillable>();

            if (killable != null)
                killable.Kill();
        }
    }
}
