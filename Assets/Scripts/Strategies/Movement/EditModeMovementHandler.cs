using UnityEngine;
using UnityEngine.InputSystem;

namespace Strategies.Movement
{
    public class EditModeMovementHandler : BaseMovementHandler
    {
        // Player Input Actions
        private InputAction moveAction;
        private InputAction flyAction;
    
        public override void Enable()
        {
            moveAction = playerActions.Player.Move;
            moveAction.Enable();

            flyAction = playerActions.Player.Fly;
            flyAction.Enable();

            playerManager.characterController.enabled = false;
            playerManager.currentVoxelDisplay.SetActive(true);
        }

        public override void Disable()
        {
            moveAction.Disable();
            flyAction.Disable();

            playerManager.characterController.enabled = true;
            playerManager.currentVoxelDisplay.SetActive(false);
        }



        public override void HandleInputs()
        {
            // movement inputs
            Vector3 moveDir = moveAction.ReadValue<Vector2>();
            float yOffset = flyAction.ReadValue<float>();

            // apply movements
            Vector3 movement = playerManager.transform.right * moveDir.x 
                               + playerManager.transform.up * yOffset 
                               + playerManager.transform.forward * moveDir.y;

            playerManager.transform.position += (movement * ((playerManager.isSpeeding ? playerManager.editRunSpeed : playerManager.editWalkSpeed) * Time.deltaTime));
        }



        public override bool CollisionsEnabled() => false;
    }
}
