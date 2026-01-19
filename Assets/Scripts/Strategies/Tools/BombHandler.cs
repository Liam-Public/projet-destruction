using Player;
using Strategies.Interactions;
using UnityEngine;

namespace Strategies.Tools
{
    public class BombHandler : BaseToolHandler
    {
        private static readonly int property = Animator.StringToHash("throw");

        public BombHandler(PlayingModeInteractionHandler interactionHandler) : base(interactionHandler)
        {
        }

        public override void Enable() => interactionHandler.playerManager.bomb.SetActive(true);
        public override void Disable() => interactionHandler.playerManager.bomb.SetActive(false);



        public override void MouseDown()
        {
            PlayerManager playerManager = PlayerManager.instance;
            GameObject itemHolder = playerManager.hand.transform.GetChild(0).gameObject;

            // Executed when the bomb is thrown
            playerManager.playerAnimation.SetEventCallback(() =>
            {
                itemHolder.SetActive(false);
                GameObject bomb = Object.Instantiate(playerManager.throwingBomb);

                bomb.transform.SetPositionAndRotation(playerManager.bomb.transform.position, playerManager.bomb.transform.rotation);

                Rigidbody rigidbody = bomb.GetComponent<Rigidbody>();
                rigidbody.AddForce(playerManager.playerCamera.transform.forward * playerManager.bombThrowStrength, ForceMode.Impulse);
                rigidbody.AddTorque(Random.insideUnitSphere * 9999, ForceMode.Impulse);
            });

            // Executed at the end of the animation
            playerManager.playerAnimation.SetEndOfAnimationCallback(() => itemHolder.SetActive(true));

            playerManager.playerAnimation.animator.SetTrigger(property);
        }

        public override void MouseUp()
        {
        }

        public override void MouseHold()
        {
        }
    }
}