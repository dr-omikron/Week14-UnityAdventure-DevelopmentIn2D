using UnityEngine;

namespace _Platformer.Develop
{
    public class PlayerInput : MonoBehaviour
    {
        private const string HorizontalAxis = "Horizontal";
        private const KeyCode JumpKey = KeyCode.Space;

        public float XInput { get; private set; }
        public bool JumpPressed { get; private set; }

        private void Update()
        {
            XInput = Input.GetAxisRaw(HorizontalAxis);
            JumpPressed = Input.GetKeyDown(JumpKey);
        }
    }
}
