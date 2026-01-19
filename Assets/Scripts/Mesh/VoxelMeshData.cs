using UnityEngine;

namespace Mesh
{
    /// <summary>
    /// Utility class used to generate cube meshes. This contains the coordinates of the vertex of a cube mesh and other various useful stuff
    /// </summary>
    public static class VoxelMeshData
    {
        public static readonly Vector3Int[] voxelVertices =
        {
            new Vector3Int(0, 0, 0), // 0
            new Vector3Int(0, 1, 0), // 1
            new Vector3Int(1, 1, 0), // 2
            new Vector3Int(1, 0, 0), // 3 
            new Vector3Int(0, 0, 1), // 4
            new Vector3Int(0, 1, 1), // 5
            new Vector3Int(1, 1, 1), // 6
            new Vector3Int(1, 0, 1) // 7
        };

        public static readonly int[,] voxelTriangles =
        {
            { 0, 1, 2, 0, 2, 3 }, // front
            { 7, 6, 5, 7, 5, 4 }, // back
            { 1, 5, 2, 2, 5, 6 }, // top
            { 1, 4, 3, 3, 4, 7 }, // bottom
            { 4, 5, 1, 4, 1, 0 }, // left
            { 3, 2, 6, 3, 6, 7 } // right
        };

        public static readonly int[,] voxelFaces =
        {
            { 1, 2, 0, 3 }, // front
            { 6, 5, 7, 4 }, // back
            { 5, 6, 1, 2 }, // top
            { 0, 3, 4, 7 }, // bottom
            { 5, 1, 4, 0 }, // left
            { 2, 6, 3, 7 } // right
        };

        // To remake
        public static readonly Vector2Int[] voxelUvs =
        {
            new Vector2Int(0, 0),
            new Vector2Int(0, 1),
            new Vector2Int(1, 0),
            new Vector2Int(1, 0),
            new Vector2Int(0, 1),
            new Vector2Int(1, 1)
        };

        public static readonly Vector3Int[] faceOffsets =
        {
            new Vector3Int(0, 0, -1), // front
            new Vector3Int(0, 0, 1), // back
            new Vector3Int(0, 1, 0), // top
            new Vector3Int(0, -1, 0), // bottom
            new Vector3Int(-1, 0, 0), // left
            new Vector3Int(1, 0, 0) // right
        };
    }
}