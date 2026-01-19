using System;
using Managers;
using Player;
using Strategies.Interactions;
using UnityEngine;
using Voxels;

namespace Strategies.Tools
{
    public class HammerHandler : BaseToolHandler
    {
        private static readonly int swing = Animator.StringToHash("swing");

        public HammerHandler(PlayingModeInteractionHandler interactionHandler) : base(interactionHandler)
        {
        }

        public override void Enable() => interactionHandler.playerManager.hammer.SetActive(true);
        public override void Disable() => interactionHandler.playerManager.hammer.SetActive(false);



        public override void MouseDown()
        {
            PlayerManager playerManager = interactionHandler.playerManager;
            playerManager.playerAnimation.animator?.SetTrigger(swing);

            playerManager.playerAnimation.SetEventCallback(() =>
            {
                if (!PlayerSelection.instance.isValid)
                    return;

                VoxelObject voxelToHit = PlayerSelection.instance.lookedAtVoxelObject;
                voxelToHit.GetVoxel(voxelToHit.WorldToObjectRelative(PlayerSelection.instance.positionIn), out Voxel hitVoxel);

                // Play hit sound
                MusicManager.instance.PlaySoundAt(
                    PlayerSelection.instance.positionIn,
                    hitVoxel.sound
                );

                // Return if foundation
                if (PlayerSelection.instance.lookedAtVoxelObject.isFoundation)
                    return;

                GameObject
                    mainCamera = GameObject
                        .FindGameObjectWithTag(
                            "MainCamera"); //TODO force plus fort dans la direction du déplacement du joueur. Faut le calculer manuellement dans un "Update()" avec un deltaPosition.
                Vector3 force = mainCamera.transform.forward
                                * Math.Max(
                                    playerManager.playerStrength + Vector3.Dot(playerManager.GetComponent<CharacterController>().velocity, mainCamera.transform.transform.forward)
                                    * playerManager.playerStrength, 0);
                voxelToHit.AddExternalForce(
                    force,
                    voxelToHit.IsAnchored() ? 0.1f : 0.5f,
                    Utils.EasingFunction.EaseOutExpo,
                    voxelToHit.WorldToObjectRelative(
                        PlayerSelection.instance.positionOut - PlayerSelection.instance.normal.normalized
                    )
                );
            });
        }

        public override void MouseUp()
        {
        }

        public override void MouseHold()
        {
        }
    }
}