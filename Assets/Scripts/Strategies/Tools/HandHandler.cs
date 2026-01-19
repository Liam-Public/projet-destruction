using Player;
using Rendering;
using Strategies.Interactions;
using UnityEngine;
using Voxels;

namespace Strategies.Tools
{
    public class HandHandler : BaseToolHandler
    {
        private VoxelObject heldVoxelObject;
        private float heldDistance;

        private bool isHoldingVoxelObject;
        private Transform cameraTransform;


        public HandHandler(PlayingModeInteractionHandler interactionHandler) : base(interactionHandler) 
        {
            cameraTransform = PlayerManager.instance.playerCamera.transform;
        }

        public override void Disable() => MouseUp(); 

        public override void Enable() {}

        public override void MouseDown() 
        {
            VoxelObject selectedVoxelObject = PlayerSelection.instance.lookedAtVoxelObject;

            if (PlayerSelection.instance.isValid && !selectedVoxelObject.isFoundation && !selectedVoxelObject.IsAnchored())
            {
                heldVoxelObject = selectedVoxelObject;

                heldDistance = (cameraTransform.position - heldVoxelObject.transform.TransformPoint(heldVoxelObject.centerOfMass)).magnitude;
                heldVoxelObject.rigidbody.excludeLayers = ~0;
                heldVoxelObject.isHeld = true;

                isHoldingVoxelObject = true;
            }
        }



        public override void MouseUp()
        {
            if (!isHoldingVoxelObject)
                return;

            heldVoxelObject.rigidbody.excludeLayers = ~-1;
            heldVoxelObject.isHeld = false;
            isHoldingVoxelObject = false;
        }



        public override void MouseHold()
        {
            if (!isHoldingVoxelObject)
                return;

            Vector3 movementDirection = GetVoxelObjectDirection();
            heldVoxelObject.rigidbody.velocity = movementDirection * interactionHandler.playerManager.handToolStrength;

            LineManager.instance.DrawLine(
                cameraTransform.position + cameraTransform.forward * heldDistance,
                -movementDirection, 
                Color.white,
                LineObject.LineState.EphemeralImmortal
            );
        }



        private Vector3 GetVoxelObjectDirection()
        {
            return (cameraTransform.position + cameraTransform.forward * heldDistance)
                   - heldVoxelObject.transform.TransformPoint(heldVoxelObject.centerOfMass);
        }
    }
}
