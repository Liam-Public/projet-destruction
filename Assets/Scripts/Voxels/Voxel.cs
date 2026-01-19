using UnityEngine;

namespace Voxels
{
    [CreateAssetMenu]
    public class Voxel : ScriptableObject
    {
        public const byte anchoredBitMask = 0b10000000;
        public const byte IDMask = 0b01111111;

        public enum Type
        {
            Grass = 0,
            Stone = 1,
            Water = 2,
            Wood = 3,
            Leaves = 4,
            Balloon = 5,
            Rope = 6,
            BlackHole = 7,
            Air = 127
        }

        public Type type;
        public Gradient color;
        public int weight = 1;
        public int maxStress;
        public bool isAnchored; 
        public bool isSolid = true;
        public AudioClip sound;
    }
}
