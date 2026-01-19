using System.Collections.Generic;
using System.Linq;
using System;
using Unity.VisualScripting;
using UnityEngine;

namespace Voxels
{
    public static class VoxelData
    {
        private static Dictionary<Voxel.Type, Voxel> voxelMap;


        public static Voxel[] InitVoxels()
        {
            if (voxelMap != null) return GetVoxels();
            
            HashSet<Voxel> voxelList = new HashSet<Voxel>();
            voxelList.AddRange(Resources.LoadAll<Voxel>("Voxels"));
            
            voxelMap = new Dictionary<Voxel.Type, Voxel>();
            foreach (Voxel voxel in voxelList)
                voxelMap.Add(voxel.type, voxel);
            
            return voxelList.ToArray();
        }

        public static Voxel GetVoxelFromID(byte id)
        {
            byte typeID = (byte)(id & Voxel.IDMask);
            if (!voxelMap.TryGetValue((Voxel.Type)typeID, out Voxel voxel))
                throw new ArgumentException(typeID + " not found");
            
            voxel.isAnchored = (Voxel.anchoredBitMask & id) == Voxel.anchoredBitMask;
            return voxel;
        }
        
        public static byte GetIDFromVoxel(Voxel voxel)
        {
            byte id = (byte)voxel.type;
            if (voxel.isAnchored)
            {
                id |= Voxel.anchoredBitMask;
            }

            return id;
        }

        public static Voxel GetVoxelFromID(Voxel.Type type, bool isAnchored = false)
        {
            byte id = (byte)type;
            if (isAnchored) id |= Voxel.anchoredBitMask;
            return GetVoxelFromID(id);
        }



        /// <summary>
        ///     Fetches the voxel with the given type from the database
        /// </summary>
        public static Voxel FetchVoxelByType(Voxel.Type type)
        {
            if (!voxelMap.TryGetValue(type, out Voxel voxel))
                throw new ArgumentException(type + " not found");
            return voxel;
        }

        public static int GetVoxelCount() => voxelMap.Count;
        public static Voxel GetVoxelAtIndex(int index) => voxelMap.Values.ToList()[index];
        private static Voxel[] GetVoxels() => voxelMap.Values.ToArray();
    }
}