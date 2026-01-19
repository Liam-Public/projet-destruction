using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using System.IO;
using System;
using Player;
using Voxels;
using Utils;

namespace Managers
{
    /// <summary>
    /// This class holds all the voxel objects in the world. It has methods to add or remove an object from the world.
    /// This class also manages the saving and loading from a file.
    /// </summary>
    public class WorldManager : MonoBehaviour
    {
        public static WorldManager instance { private set; get; }

        // World data
        public HashSet<VoxelObject> voxelObjects { private set; get; }
        public VoxelObject foundationObject { private set; get; }
        public Vector3Int worldDimension { private set; get; }

        // World Saving & Loading
        public static string worldPathToLoad;
        public WorldHeader worldHeader;

        /// The value used by all the VoxelObjects to generate Chunks
        public static readonly int chunkSize = 16;
        


        public void Initialize()
        {
            if (instance == null)
                instance = this;

            worldHeader = new WorldHeader();
            voxelObjects = new HashSet<VoxelObject>();

            // Handle world loading
            if (worldPathToLoad != null)
            {
                worldHeader = JsonUtility.FromJson<WorldHeader>(File.ReadAllText(worldPathToLoad + "/header.json"));
                worldDimension = new Vector3Int(worldHeader.world_dimension, chunkSize, worldHeader.world_dimension);

                if (worldHeader.is_generated)
                {
                    Debug.Log("loading world from: " + worldPathToLoad);
                    LoadFromFile();
                }
                else
                {
                    Debug.Log("loading and initializing world from: " + worldPathToLoad);
                    CreateNewWorld();
                    SaveToFile(false);
                }
            } 
            else
            {
                Debug.Log("creating a new world");

                worldPathToLoad = Application.persistentDataPath + "/worlds/Default_World";
                worldDimension = new Vector3Int(worldHeader.world_dimension, chunkSize, worldHeader.world_dimension);

                worldHeader.is_generated = true;

                CreateNewWorld();
                SaveToFile(false);
            }
        }



        private void CreateNewWorld()
        {
            // Initialize World Foundation (immovable)
            GameObject foundation = new GameObject("World Foundation");
            foundation.transform.SetParent(transform, false);
            foundation.transform.position = Vector3.zero;

            foundationObject = foundation.AddComponent<VoxelObject>();
            foundationObject.Initialize(true);

            TerrainGenerator.GenerateFlatTerrain(foundationObject, worldDimension);
            foundationObject.RefreshMesh();
        }


        public void Update()
        {
            // Only update physics in play mode
            if (!PlayerManager.instance.IsCurrentMode(PlayModes.Play))
                return;
            
            HashSet<VoxelObject> objects = new HashSet<VoxelObject>(voxelObjects);
            foreach (VoxelObject voxelObject in objects)
            {
                voxelObject.UpdatePhysics();
            }
        }



        //----------| WORLD OPERATIONS |----------//
        
        /// <summary>
        ///     Creates and add a VoxelObject with the given parameters to the world
        /// </summary>
        public VoxelObject AddObjectToWorld(string name, Vector3 origin, byte[,,] voxels)
        {
            GameObject voxelObject = new GameObject(name);
            VoxelObject voxelObjectScript = voxelObject.AddComponent<VoxelObject>();
            
            voxelObjectScript.Initialize(voxels);
            voxelObject.transform.SetParent(transform, false);
            voxelObject.transform.position = origin;


            voxelObjects.Add(voxelObjectScript);
            return voxelObjectScript;
        }

        public void RefreshAllMaterials()
        {
            foreach (VoxelObject voxelObject in voxelObjects)
                voxelObject.RefreshMaterial();
            foundationObject.RefreshMaterial();
        }

        public void PerformAllSplitChecks()
        {
            foreach (VoxelObject voxelObject in voxelObjects.ToArray())
                voxelObject.PerformSplitCheck();
        }

        /// <summary>
        ///     Remove the given VoxelObject from the world
        /// </summary>
        public bool RemoveObjectFromWorld(VoxelObject voxelObject)
        {
            if (voxelObject == null)
                return false;

            // Select foundation if the deleted VoxelObject was selected
            if (PlayerSelection.instance.IsSelecting(voxelObject))
                PlayerSelection.instance.SelectVoxelObject(foundationObject);

            if (voxelObjects.Contains(voxelObject))
            {
                voxelObjects.Remove(voxelObject);
                Destroy(voxelObject.gameObject);
                return true;
            }
            if (voxelObject == foundationObject)
            {
                Destroy(foundationObject.gameObject);
                foundationObject = null;
                return true;
            }

            return false;
        }
        


        /// <summary>
        ///     Clears the world of all VoxelObjects (including foundation)
        /// </summary>
        private void ClearWorld()
        {
            while (voxelObjects.Count > 0)
            {
                RemoveObjectFromWorld(voxelObjects.First());
            }

            RemoveObjectFromWorld(foundationObject);
        }



        //----------| SAVING AND LOADING |----------//

        private void OnApplicationQuit()
        {
            if (worldPathToLoad != null && PlayerManager.instance.GetCurrentMode() != PlayModes.Play)
                SaveToFile(true);
        }



        /// <summary>
        /// Saves the world data in AppData
        /// </summary>
        /// <param name="safeSave">won't save if in PlayMode</param>
        public void SaveToFile(bool safeSave)
        {
            if (safeSave && PlayerManager.instance.IsCurrentMode(PlayModes.Play))
                return;

            if (!Directory.Exists(worldPathToLoad))
                Directory.CreateDirectory(worldPathToLoad);

            // Save Header

            worldHeader.time_played += (int)Time.timeSinceLevelLoad;
            worldHeader.is_generated = true;

            string worldHeaderJson = JsonUtility.ToJson(worldHeader, true);
            File.WriteAllText(worldPathToLoad + "/header.json", worldHeaderJson);
            // Save Data

            List<byte> data = new List<byte>();

            data.AddRange(BitConverter.GetBytes(voxelObjects.Count + 1)); //On ajoute 1 pour la fondation
            data.AddRange(BitConverter.GetBytes(chunkSize));

            data.AddRange(foundationObject.Save());
            foreach (VoxelObject voxelObject in voxelObjects)
            {
                data.AddRange(voxelObject.Save());
            } 
            File.WriteAllBytes(worldPathToLoad + "/data.pd", data.ToArray());
            Debug.Log($"File saved to: {worldPathToLoad}/data.pd :" + data.ToArray().Length + "bytes");
            
        }



        public void LoadFromFile()
        {

            Debug.Log(worldPathToLoad);

            if (!File.Exists(worldPathToLoad + "/data.pd"))
            {
                Debug.LogError("No file found at: " + worldPathToLoad + "/data.pd");
                return;
            }

            ClearWorld();

            // Load Data
            try
            {
                using Stream fileStream = File.OpenRead(worldPathToLoad + "/data.pd");

                byte[] worldFlags = new byte[4 + 4];
                fileStream.Read(worldFlags);
                int voxelObjectCount = BitConverter.ToInt32(worldFlags);
                int loadedChunkSize = BitConverter.ToInt32(worldFlags, 4);

                byte[] voxelFlags = new byte[1 + 1 + 3 * 4 + 4 * 4 + 3 * 4 + 4 + 4 + 4];
                for (int i = 0; i < voxelObjectCount; i++)
                {
                    int offset = 0;

                    string objectName = DataHelper.ParseText(fileStream);
                    fileStream.Read(voxelFlags);
                    bool isSelected = BitConverter.ToBoolean(voxelFlags, offset);
                    offset += 1;
                    bool isFoundation = BitConverter.ToBoolean(voxelFlags, offset);
                    offset += 1;
                    Vector3 pos = DataHelper.ParseVector3(voxelFlags, offset);
                    offset += 3 * 4;
                    Quaternion rot = DataHelper.ParseQuaternion(voxelFlags, offset);
                    offset += 4 * 4;

                    int anchorCount = BitConverter.ToInt32(voxelFlags, offset);
                    offset += 4;
                    Vector3 centerOfMass = DataHelper.ParseVector3(voxelFlags, offset);
                    offset += 3 * 4;
                    float totalMass = BitConverter.ToSingle(voxelFlags, offset);
                    offset += 4;
                    
                    int chunkCount = BitConverter.ToInt32(voxelFlags, offset);
                    
                    byte[] chunkFlags = new byte[3 * 4];
                    byte[] chunk = new byte[(int)Math.Pow(loadedChunkSize, 3)];
                    Dictionary<Vector3Int, byte[,,]> loadedVoxelData = new Dictionary<Vector3Int, byte[,,]>();
                    HashSet<Vector3Int> loadedAnchorPositions = new HashSet<Vector3Int>(anchorCount);
                    for (int j = 0; j < chunkCount; j++)
                    {
                        fileStream.Read(chunkFlags);
                        fileStream.Read(chunk);

                        Vector3Int chunkPos = DataHelper.ParseVector3I(chunkFlags);
                        byte[,,] chunkVoxels = new byte[loadedChunkSize, loadedChunkSize, loadedChunkSize];
                        for (int k = 0; k < chunk.Length; k++)
                        {
                            int x = ((k / loadedChunkSize) / loadedChunkSize) % loadedChunkSize;
                            int y = (k / loadedChunkSize) % loadedChunkSize;
                            int z = k % loadedChunkSize;

                            byte chunkVoxel = chunk[k];
                            chunkVoxels[x, y, z] = chunkVoxel;
                            if (chunkVoxel >> 7 == 1) //is anchored
                            {
                                loadedAnchorPositions.Add(new Vector3Int(x, y, z) + chunkPos * loadedChunkSize);
                            }
                        }
                        loadedVoxelData.Add(chunkPos, chunkVoxels);
                    }
                    
                    GameObject gameObject = new GameObject(objectName);
                    gameObject.transform.SetParent(transform, false);
                    VoxelObject voxelObject = gameObject.AddComponent<VoxelObject>();

                    voxelObject.Initialize(loadedVoxelData, isFoundation, loadedAnchorPositions, centerOfMass, totalMass);

                    gameObject.transform.position = pos;
                    gameObject.transform.rotation = rot;

                    if (i == 0)
                    {
                        foundationObject = voxelObject;
                    }
                    else
                    {
                        voxelObjects.Add(voxelObject);
                    }
                }
            }
            catch (Exception e)
            {
                Debug.LogError(e);
            }
        }
    }
}