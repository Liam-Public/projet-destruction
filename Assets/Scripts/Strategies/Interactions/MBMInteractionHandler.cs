using System.Collections.Generic;
using UnityEngine;
using Voxels;
using Mesh;
using Player;

namespace Strategies.Interactions
{
    public class MBMInteractionHandler : BaseInteractionHandler
    {
        private bool mbmIsPlacing;
        private ChunkMesh mbmChunk;
        private Vector3 mbmStart;
        private Vector3 mbmEnd;

        public MBMInteractionHandler()
        {
            ResetMBM();
        }



        public override void Enable()
        {
            //Other
            playerManager.mbmFilter.mesh.Clear();
        }

        public override void Disable()
        {
            ResetMBM();
        }



        public override void HandleInputs()
        {
            if (Input.GetMouseButton(0) || Input.GetMouseButton(1)) // Placing start position
            {
                if (!mbmIsPlacing)
                {
                    mbmStart = PlayerSelection.instance.positionIn;
                    mbmChunk = PlayerSelection.instance.chunkMesh;
                    mbmIsPlacing = true;
                }
                else if (PlayerSelection.instance.isValid) // Placing end position
                {
                    DrawCubeWithLines(
                        mbmChunk.voxelObject.WorldToClosestVoxelCenter(mbmStart),
                        mbmChunk.voxelObject.WorldToClosestVoxelCenter(PlayerSelection.instance.positionIn)
                    );
                    mbmEnd = PlayerSelection.instance.positionIn;
                }
            }
            else if (Input.GetMouseButtonUp(0) || Input.GetMouseButtonUp(1))
            {
                mbmIsPlacing = false;
            }

            // Build
            if (Input.GetKeyDown(KeyCode.B) && !mbmIsPlacing && Vector3.Distance(mbmStart, mbmEnd) > 0)
            {
                Voxel voxelToPlace = VoxelData.GetVoxelFromID(playerManager.currentVoxel.type);
                VoxelObject chosenVoxelObject = PlayerSelection.instance.selectedVoxelObject;

                // Calculate the lower corner of the fill area
                Vector3Int mbmStartObjectRel = chosenVoxelObject.WorldToObjectRelative(new Vector3(
                    Mathf.Min(mbmStart.x, mbmEnd.x),
                    Mathf.Min(mbmStart.y, mbmEnd.y),
                    Mathf.Min(mbmStart.z, mbmEnd.z)
                ));

                // Calculate the higher corner of the fill area
                Vector3Int mbmEndObjectRel = chosenVoxelObject.WorldToObjectRelative(new Vector3(
                    Mathf.Max(mbmStart.x, mbmEnd.x),
                    Mathf.Max(mbmStart.y, mbmEnd.y),
                    Mathf.Max(mbmStart.z, mbmEnd.z)
                ));

                // Fill the area with the chosen Voxel
                for (int x = mbmStartObjectRel.x; x <= mbmEndObjectRel.x; x++)
                for (int y = mbmStartObjectRel.y; y <= mbmEndObjectRel.y; y++)
                for (int z = mbmStartObjectRel.z; z <= mbmEndObjectRel.z; z++)
                        chosenVoxelObject.SetVoxel(new Vector3Int(x, y, z), voxelToPlace, SetVoxelState.UpdateNone);

                // Refresh mesh and reset MBM
                chosenVoxelObject.RefreshMesh();
                ResetMBM();
            }
        }



        private void DrawCubeWithLines(Vector3 start, Vector3 end)
        {
            Vector3[] positions = {
                new Vector3(start.x, start.y , start.z ),
                new Vector3(start.x , end.y , start.z ),
                new Vector3(end.x , end.y , start.z ),
                new Vector3(end.x , start.y , start.z ),
                new Vector3(start.x , start.y , end.z ),
                new Vector3(start.x , end.y , end.z ),
                new Vector3(end.x , end.y , end.z ),
                new Vector3(end.x , start.y , end.z),
            };

            List<int> triangles = new List<int>();
            List<Color> colors = new List<Color>();
            List<Vector3> vertices = new List<Vector3>(24);
            for (int face = 0; face < 6; face++)
            {
                int offset = vertices.Count;
                for (int i = 0; i < 4; i++)
                {
                    vertices.Add(positions[VoxelMeshData.voxelFaces[face, i]]);
                    colors.Add(playerManager.currentVoxel.color.Evaluate(0));
                }

                triangles.Add(0 + offset);
                triangles.Add(1 + offset);
                triangles.Add(2 + offset);
                triangles.Add(2 + offset);
                triangles.Add(1 + offset);
                triangles.Add(3 + offset);
            }

            playerManager.mbmFilter.mesh.Clear();

            playerManager.mbmFilter.mesh.vertices = vertices.ToArray();
            playerManager.mbmFilter.mesh.triangles = triangles.ToArray();
            playerManager.mbmFilter.mesh.colors = colors.ToArray();
            playerManager.mbmFilter.mesh.RecalculateNormals();
        }

        private void ResetMBM()
        {
            mbmIsPlacing = false;
            mbmChunk = null;
            mbmStart = Vector3Int.zero;
            mbmEnd = Vector3Int.zero;

            playerManager.mbmFilter.mesh.Clear();
        }
    }
}