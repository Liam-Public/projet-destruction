using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Managers;
using Voxels;

namespace Mesh
{
    /// <summary>
    /// Attached to a VoxelObject to take care of rendering a VoxelObject in the world. This class generates and manages the chunks necessary
    /// to render the entirety of the object. The mesh should be updated manually from the VoxelObject using the provided methods.
    /// </summary>
    public class MeshGenerator : MonoBehaviour
    {
        // Attributes
        private VoxelObject voxelObject;
        private Dictionary<Vector3Int, ChunkMesh> chunks;


        public void Initialize(VoxelObject voxelObject)
        {
            this.voxelObject = voxelObject;
            chunks = new Dictionary<Vector3Int, ChunkMesh>();
            this.voxelObject = voxelObject;
        }



        /// <summary>
        ///     Refreshes all the chunks contained in the MeshGenerator
        /// </summary>
        public void RefreshChunks()
        {
            Vector3Int[] chunkPos = chunks.Keys.ToArray();
            ChunkMesh[] chunkMeshes = chunks.Values.ToArray();
            for (int i = 0; i < chunks.Count; i++)
            {
                ChunkMesh chunk = chunkMeshes[i];
                chunk.RefreshMesh();
                if (chunk.IsEmpty())
                {
                    voxelObject.RemoveChunk(chunkPos[i]);
                }
            }
        }

        /// <summary>
        ///     Refreshes all the materials of the chunks contained in the MeshGenerator
        /// </summary>
        public void RefreshChunkMaterials()
        {
            foreach (ChunkMesh chunk in chunks.Values.ToArray())
                chunk.RefreshMaterials();
            
        }



        /// <summary>
        ///     Add a chunk to the Voxel object at a given chunk rank position (its order amongst other chunks) 
        /// </summary>
        public void AddChunk(Vector3Int chunkRankPosition)
        {
            if (!chunks.ContainsKey(chunkRankPosition))
            {
                GameObject chunk = new GameObject("chunk " + chunkRankPosition);
                chunk.transform.SetParent(transform, false);
                chunk.transform.localRotation = Quaternion.identity;
                chunk.transform.localPosition = chunkRankPosition * WorldManager.chunkSize;

                ChunkMesh chunkScript = chunk.AddComponent<ChunkMesh>();
                chunkScript.Initialize(voxelObject, chunkRankPosition);

                chunks.Add(chunkRankPosition, chunkScript);
            }
        }



        /// <summary>
        ///     Remove a chunk of the Voxel object at a given chunk rank position (its order amongst other chunks) 
        /// </summary>
        public void RemoveChunk(Vector3Int chunkRankPosition)
        {
            if (chunks.TryGetValue(chunkRankPosition, out ChunkMesh chunkMesh))
            {
                Destroy(chunkMesh.gameObject);
                chunks.Remove(chunkRankPosition);
            }
        }



        /// <summary>
        ///     Fetches the chunk at the given chunk rank position (its order amongst other chunks) 
        /// </summary>
        public bool GetChunk(Vector3Int chunkRankPosition, out ChunkMesh chunkMesh)
        {
            return chunks.TryGetValue(chunkRankPosition, out chunkMesh);
        }



        /// <summary>
        ///     Updates the mesh of the chunk at the given object-relative position and the chunks around (if on the edge)
        /// </summary>
        public void UpdateChunksAroundPosition(Vector3Int objectRelPosition)
        {
            Vector3Int chunkRankPosition = VoxelObject.ObjectToChunkRank(objectRelPosition);
            Vector3Int chunkRelPosition = VoxelObject.ObjectToChunkRelative(objectRelPosition);
            UpdateChunk(chunkRankPosition);

            // Update neighbor chunks
            if (chunkRelPosition.x == 0)
                UpdateChunk(chunkRankPosition - new Vector3Int(1, 0, 0));
            else if ((chunkRelPosition.x + 1) % WorldManager.chunkSize == 0)
                UpdateChunk(chunkRankPosition + new Vector3Int(1, 0, 0));
            else if (chunkRelPosition.y == 0)
                UpdateChunk(chunkRankPosition - new Vector3Int(0, 1, 0));
            else if ((chunkRelPosition.y + 1) % WorldManager.chunkSize == 0)
                UpdateChunk(chunkRankPosition + new Vector3Int(0, 1, 0));
            else if (chunkRelPosition.z == 0)
                UpdateChunk(chunkRankPosition - new Vector3Int(0, 0, 1));
            else if ((chunkRelPosition.z + 1) % WorldManager.chunkSize == 0)
                UpdateChunk(chunkRankPosition + new Vector3Int(0, 0, 1));
        }



        /// <summary>
        ///     Updates a single chunk at the given chunk rank position (its order amongst other chunks) 
        /// </summary>
        private void UpdateChunk(Vector3Int chunkRankPosition)
        {
            if (chunks.TryGetValue(chunkRankPosition, out ChunkMesh chunkMesh))
            {
                chunkMesh.RefreshMesh();
                if (chunkMesh.IsEmpty())
                {
                    voxelObject.RemoveChunk(chunkRankPosition);
                }
            }
        }

        public void UpdateNeighboringChunks(Vector3Int chunkRankPosition)
        {
            UpdateChunk(chunkRankPosition - new Vector3Int(1, 0, 0));
            UpdateChunk(chunkRankPosition + new Vector3Int(1, 0, 0));
            UpdateChunk(chunkRankPosition - new Vector3Int(0, 1, 0));
            UpdateChunk(chunkRankPosition + new Vector3Int(0, 1, 0));
            UpdateChunk(chunkRankPosition - new Vector3Int(0, 0, 1));
            UpdateChunk(chunkRankPosition + new Vector3Int(0, 0, 1));
        }
    }
}