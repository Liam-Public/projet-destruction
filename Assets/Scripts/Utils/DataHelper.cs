using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;

namespace Utils
{
    /// <summary>
    /// A class used to convert bytes to various data types. Used for the saving process.
    /// </summary>
    public static class DataHelper
    {
        public static void AddVector3(Vector3 pos, List<byte> data)
        {
            data.AddRange(BitConverter.GetBytes(pos.x));
            data.AddRange(BitConverter.GetBytes(pos.y));
            data.AddRange(BitConverter.GetBytes(pos.z));
        }
        
        public static void AddVector3(Vector3Int pos, List<byte> data)
        {
            data.AddRange(BitConverter.GetBytes(pos.x));
            data.AddRange(BitConverter.GetBytes(pos.y));
            data.AddRange(BitConverter.GetBytes(pos.z));
        }
        
        public static void AddQuaternion(Quaternion quaternion, List<byte> data)
        {
            data.AddRange(BitConverter.GetBytes(quaternion.x));
            data.AddRange(BitConverter.GetBytes(quaternion.y));
            data.AddRange(BitConverter.GetBytes(quaternion.z));
            data.AddRange(BitConverter.GetBytes(quaternion.w));
        }
        
        public static void AddText(String text, List<byte> data)
        {
            foreach (char currChar in text)
            {
                data.AddRange(BitConverter.GetBytes(currChar));
            }
            data.AddRange(BitConverter.GetBytes(char.MinValue));
        }
        
        public static String ParseText(Stream fileStream)
        {
            byte[] cbuffer = new byte[2];
            StringBuilder builder = new StringBuilder();
            char c;
            do
            {
                // ReSharper disable once MustUseReturnValue
                fileStream.Read(cbuffer);
                c =  BitConverter.ToChar(cbuffer);
                builder.Append(c);
            } while (c != char.MinValue);
            return builder.ToString();
        }

        public static Vector3 ParseVector3(byte[] buffer, int startIndex = 0)
        {
            return new Vector3(
                BitConverter.ToSingle(buffer,startIndex),
                BitConverter.ToSingle(buffer,startIndex + 4),
                BitConverter.ToSingle(buffer,startIndex + 8)
            );
        }
        
        public static Vector3Int ParseVector3I(byte[] buffer, int startIndex = 0)
        {
            return new Vector3Int(
                BitConverter.ToInt32(buffer,startIndex),
                BitConverter.ToInt32(buffer,startIndex + 4),
                BitConverter.ToInt32(buffer,startIndex + 8)
            );
        }
        
        public static Quaternion ParseQuaternion(byte[] buffer, int startIndex = 0)
        {
            return new Quaternion(
                BitConverter.ToSingle(buffer,startIndex),
                BitConverter.ToSingle(buffer,startIndex + 4),
                BitConverter.ToSingle(buffer,startIndex + 8),
                BitConverter.ToSingle(buffer,startIndex + 12)
            );
        }
    }
}