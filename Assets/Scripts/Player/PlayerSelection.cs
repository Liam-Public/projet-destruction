using Mesh;
using UnityEngine;
using Voxels;

namespace Player
{
    public class PlayerSelection
    {
        public static PlayerSelection instance { get; private set; }

        // Looked at VoxelObject
        public bool isValid { get; private set; }
        public VoxelObject lookedAtVoxelObject;

        public Vector3 positionIn = Vector3Int.zero;
        public Vector3 positionOut = Vector3Int.zero;
        public Vector3 normal = Vector3.zero;
        public ChunkMesh chunkMesh;

        // Selected VoxelObject (currently edited)
        public VoxelObject selectedVoxelObject;



        public static void InitializeInstance() => instance = new PlayerSelection();

        public bool IsLookingAt(VoxelObject voxelObject) => voxelObject == lookedAtVoxelObject;
        public bool IsSelecting(VoxelObject voxelObject) => voxelObject == selectedVoxelObject;
        public bool IsSelecting() => selectedVoxelObject != null;

        public void SelectVoxelObject(VoxelObject voxelObject)
        {
            VoxelObject previousSelection = selectedVoxelObject;
            selectedVoxelObject = voxelObject;

            previousSelection?.RefreshMaterial();
            voxelObject.RefreshMaterial();
        }



        public void UpdateSelection(Vector3 position, Vector3 direction, float maxDistance)
        {
            Physics.Raycast(position, direction, out RaycastHit hit, maxDistance);
            if (hit.collider)
            {
                positionIn = hit.point + hit.normal * -0.01f;
                positionOut = hit.point + hit.normal * 0.01f;

                // hit voxel object & hit face normal
                hit.collider.TryGetComponent(out chunkMesh);
                normal = hit.normal;

                lookedAtVoxelObject = chunkMesh.voxelObject;
                isValid = true;
            }
            else
                isValid = false;
        }
    }
}