using System;
using UnityEngine;

namespace Utils
{
    /// <summary>
    /// A class for performing common math operations
    /// </summary>
    public static class MathPD
    {

        public static float EaseInCubed(float from, float to, float by)
        {
            return Mathf.Lerp(from, to, by * by * by);
        }

        //L'opérateur % en C# n'est pas vraiment un modulo, mais plutôt un reste, ce qui donne de joyeuses sessions de débogages avec des résultats
        //tels que: -4 % 3 == -1
        public static int Mod(int x, int m)
        {
            return (x % m + m) % m;
        }

        public static Vector3Int FindSpan(Vector3Int[] arr)
        {
            return FindMax(arr) - FindMin(arr) + new Vector3Int(1, 1, 1);
        }

        public static Vector3Int FindMin(Vector3Int[] arr)
        {
            Vector3Int min = arr[0];

            foreach (Vector3Int curr in arr)
            {
                min.x = Math.Min(curr.x, min.x);
                min.y = Math.Min(curr.y, min.y);
                min.z = Math.Min(curr.z, min.z);
            }

            return min;
        }

        public static Vector3Int FindMax(Vector3Int[] arr)
        {
            Vector3Int max = arr[0];

            foreach (Vector3Int curr in arr)
            {
                max.x = Math.Max(curr.x, max.x);
                max.y = Math.Max(curr.y, max.y);
                max.z = Math.Max(curr.z, max.z);
            }

            return max;
        }
    }
}