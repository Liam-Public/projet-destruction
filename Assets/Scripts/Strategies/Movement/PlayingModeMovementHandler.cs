using Managers;
using Player;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Strategies.Movement
{
    public class PlayingModeMovementHandler : BaseMovementHandler
    {
        private static readonly int isWalking = Animator.StringToHash("IsWalking");

        // Player Input Actions
        private InputAction moveAction;
        private InputAction flyAction;
        private float lastSpeed;
        private float time;

        private readonly Vector3 normalScale;
        private readonly Vector3 crouchScale;

        public PlayingModeMovementHandler()
        {
            normalScale = PlayerManager.instance.transform.localScale;
            crouchScale = normalScale * PlayerManager.instance.crouchHeightMultiplier;
        }


        public override void Enable()
        {
            moveAction = playerActions.Player.Move;
            moveAction.Enable();

            flyAction = playerActions.Player.Fly;
            flyAction.Enable();
        }
        public override void Disable()
        {
            moveAction.Disable();
            flyAction.Disable();
        }



        public override void HandleInputs()
        {
            time += Time.deltaTime;
        
            // movement inputs
            Vector3 moveDir = moveAction.ReadValue<Vector2>();
            float yOffset = flyAction.ReadValue<float>();
            bool walking = moveDir != Vector3.zero && playerManager.characterController.isGrounded;
        
            playerManager.playerAnimation.animator?.SetBool(isWalking, walking);
            if (walking && time > (playerManager.isSpeeding ? 0.25 : 0.7))
            {
                time = 0;
                MusicManager.instance.PlaySoundAt(playerManager.transform.position,
                    playerManager.RaycastVoxel(Vector3.down).sound,1,.8f);
            }

            //TEMP
            Vector3 movement = playerManager.transform.right * moveDir.x
                               + playerManager.transform.forward * moveDir.y;

            movement = movement.normalized * ((playerManager.isSpeeding ? playerManager.playRunSpeed : playerManager.playWalkSpeed));

            if (playerManager.characterController.isGrounded)
            {
                lastSpeed = 0;
                lastSpeed += yOffset * playerManager.playJumpForce;
            }
            else lastSpeed += -150 * Time.deltaTime;
            movement.y += 0.5f * -150 * Mathf.Pow(Time.deltaTime, 2) + lastSpeed;

            playerManager.characterController.Move(movement * Time.deltaTime);

            if (Input.GetKeyDown(KeyCode.LeftShift)) playerManager.transform.localScale = crouchScale;
            if (Input.GetKeyUp(KeyCode.LeftShift)) playerManager.transform.localScale = normalScale;
            if (Input.GetKeyDown(KeyCode.Z))
            {
                if (Time.timeScale < 1)
                {
                    Time.timeScale = 1f;
                    Time.fixedDeltaTime *= 10f;
                }
                else
                {
                    Time.timeScale = 0.1f;
                    Time.fixedDeltaTime *= Time.timeScale;
                }
            }
        }



        public override bool CollisionsEnabled() => true;
    }
}