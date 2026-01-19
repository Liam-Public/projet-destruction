using System;
using UnityEngine;
using Voxels;

namespace Utils
{
    public static class TerrainGenerator
    {
        /// <summary>
        ///     Generates a flat terrain with the given VoxelObject
        /// </summary>
        public static void GenerateFlatTerrain(VoxelObject worldFoundation, Vector3Int worldDimension)
        {
            BaseTerrainGenerator(worldFoundation, worldDimension, pos =>
            {
                return pos.y switch
                {
                    < 8 => Voxel.Type.Stone,
                    < 10 => Voxel.Type.Grass,
                    _ => Voxel.Type.Air
                };
            });
        }



        public static void GenerateHillyTerrain(VoxelObject worldFoundation, Vector3Int worldDimension)
        {
            Vector2 offset = new Vector2(0, 0);
            const float frequency = 1f;
            const float amplitude = .35f;

            BaseTerrainGenerator(worldFoundation, worldDimension,  pos =>
            {
                float x = (pos.x + offset.x) / worldDimension.x;
                float z = (pos.z + offset.y) / worldDimension.z;
                float y = worldDimension.y * amplitude;

                float oct1 = Mathf.PerlinNoise(x * frequency, z * frequency) * y;
                float oct2 = Mathf.PerlinNoise(x * frequency * 2, z * frequency * 2) * y;
                float oct3 = Mathf.PerlinNoise(x * frequency * 4, z * frequency * 4) * y;

                float yThreshold = oct1 + oct2 + oct3 / 3;

                if (pos.y > yThreshold) return Voxel.Type.Air;
                return pos.y > yThreshold - 2 ? Voxel.Type.Grass : Voxel.Type.Stone;
            });
        }



        private static void BaseTerrainGenerator(VoxelObject worldFoundation, Vector3Int worldDimension, Func<Vector3Int, Voxel.Type> f)
        {
            for (int x = 0; x < worldDimension.x; x++)
            for (int z = 0; z < worldDimension.z; z++)
            for (int y = 0; y < worldDimension.y; y++)
            {
                Vector3Int position = new Vector3Int(x, y, z);
                Voxel.Type voxelType = f(position);
                worldFoundation.SetVoxel(position, VoxelData.GetVoxelFromID(voxelType, true), SetVoxelState.UpdateNone);
            }
        }
    }
}
