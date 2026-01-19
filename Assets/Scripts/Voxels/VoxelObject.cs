using System.Collections.Generic;
using Unity.VisualScripting;
using System.Linq;
using UnityEngine;
using Rendering;
using Managers;
using System;
using System.Collections;
using Stress;
using Utils;
using Mesh;
using Player;

namespace Voxels
{
    public class VoxelObject : MonoBehaviour
    {
        // Core data of Voxel Object
        public Dictionary<Vector3Int, byte[,,]> voxelData { private set; get; }
        public HashSet<Vector3Int> anchorPositions { private set; get; } = new HashSet<Vector3Int>();

        // Core components of Voxel Object
        private MeshGenerator meshGenerator;
        private Structure structure;

        // Attributes
        public new Rigidbody rigidbody;
        public Vector3 centerOfMass = Vector3.zero;
        public float totalMass;
        public readonly HashSet<Collision> collisions = new HashSet<Collision>();

        // States
        public bool isFoundation { private set; get; }
        private bool updatedExternalForcesLastFrame;
        public bool isPreview;
        public bool isHeld;


        public void Initialize(bool isFoundation = false) => Initialize(null, isFoundation);

        public void Initialize(Dictionary<Vector3Int, byte[,,]> voxelData, bool isFoundation, HashSet<Vector3Int> anchorPositions, Vector3 centerOfMass, float totalMass)
        {
            Initialize(null, isFoundation);
            this.voxelData = voxelData;

            foreach (Vector3Int chunkPos in voxelData.Keys)
                meshGenerator.AddChunk(chunkPos);


            this.anchorPositions = anchorPositions;
            this.centerOfMass = centerOfMass;
            this.totalMass = totalMass;
            RefreshMesh();
        }

        public void Initialize(byte[,,] voxels, bool isFoundation = false)
        {
            // Initialize RigidBody
            rigidbody = this.AddComponent<Rigidbody>();
            rigidbody.isKinematic = true;
            rigidbody.useGravity = false;
            rigidbody.automaticCenterOfMass = false;
            rigidbody.drag = 0.05f;
            rigidbody.collisionDetectionMode = CollisionDetectionMode.Continuous;

            // Initialize Voxel Object
            voxelData = new Dictionary<Vector3Int, byte[,,]>();
            this.isFoundation = isFoundation;
            isPreview = false;

            // Initialize Structure

            structure = new Structure(this);

            // Initialize Mesh Generator
            GameObject meshGeneratorObject = new GameObject("Mesh Generator", typeof(MeshGenerator))
            {
                transform =
                {
                    parent = transform
                }
            };
            meshGenerator = meshGeneratorObject.GetComponent<MeshGenerator>();
            meshGenerator.Initialize(this);

            // Populate voxels
            if (voxels != null)
            {
                for (int x = 0; x < voxels.GetLength(0); x++)
                for (int y = 0; y < voxels.GetLength(1); y++)
                for (int z = 0; z < voxels.GetLength(2); z++)
                    SetVoxel(new Vector3Int(x, y, z), voxels[x, y, z], SetVoxelState.UpdateNone);

                CalculateStress();
                RefreshMesh();
            }

            RefreshMaterial();
        }

        private void Update()
        {
            if (gameObject.transform.position.y is < -200 or > 500)
            {
                WorldManager.instance.RemoveObjectFromWorld(this);
            }
        }



        private void OnCollisionStay(Collision other) => collisions.Add(other);



        //--------------------| GENERAL |--------------------//

        public bool IsAnchored() => anchorPositions.Count > 0;

        /// <summary>
        ///     Returns the voxel at the given object-relative position of the VoxelObject and the success state
        /// </summary>
        public bool GetVoxel(Vector3Int objectRelPosition, out Voxel voxel)
        {
            if (voxelData.TryGetValue(ObjectToChunkRank(objectRelPosition), out byte[,,] chunkData))
            {
                Vector3Int chunkRelPos = ObjectToChunkRelative(objectRelPosition);
                voxel = VoxelData.GetVoxelFromID(chunkData[chunkRelPos.x, chunkRelPos.y, chunkRelPos.z]);

                return true;
            }

            voxel = null;
            return false;
        }


        private void SetVoxel(Vector3Int objectRelPosition, byte newVoxel, SetVoxelState setState)
        {
            SetVoxel(objectRelPosition, VoxelData.GetVoxelFromID(newVoxel), setState);
        }



        /// <summary>
        ///     Sets the voxel at the given object-relative position to the given type, can also update the mesh if specified
        /// </summary>
        public void SetVoxel(Vector3Int objectRelPosition, Voxel newVoxel, SetVoxelState setState)
        {
            Vector3Int chunkRankPos = ObjectToChunkRank(objectRelPosition);
            Vector3Int chunkRelPos = ObjectToChunkRelative(objectRelPosition);

            UpdateCenterOfMass(newVoxel.weight, objectRelPosition);

            if (newVoxel.isAnchored)
            {
                anchorPositions.Add(objectRelPosition);
            }

            if (newVoxel.type == Voxel.Type.Air)
            {
                anchorPositions.Remove(objectRelPosition);
            }

            // Existing chunk at given position
            if (voxelData.TryGetValue(chunkRankPos, out byte[,,] chunkData))
            {
                byte oldVoxelID = chunkData[chunkRelPos.x, chunkRelPos.y, chunkRelPos.z];
                Voxel oldVoxel = VoxelData.GetVoxelFromID(oldVoxelID);
                UpdateCenterOfMass(-oldVoxel.weight, objectRelPosition);
                chunkData[chunkRelPos.x, chunkRelPos.y, chunkRelPos.z] = VoxelData.GetIDFromVoxel(newVoxel);
            }
            else if (newVoxel.type != Voxel.Type.Air) // No existing chunk, create it
                AddChunk(chunkRankPos)[chunkRelPos.x, chunkRelPos.y, chunkRelPos.z] = VoxelData.GetIDFromVoxel(newVoxel); // cursed one-liner (deal with it) :)
            

            rigidbody.centerOfMass = centerOfMass;



            switch(setState)
            {
                case SetVoxelState.UpdateMesh:
                    meshGenerator.UpdateChunksAroundPosition(objectRelPosition);
                    break;
                case SetVoxelState.UpdatePhysics:
                    CalculateStress();
                    if (newVoxel.type == Voxel.Type.Air)
                        PerformSplitCheck(objectRelPosition);
                    break;
                case SetVoxelState.UpdateAll:
                    CalculateStress();
                    if (newVoxel.type == Voxel.Type.Air)
                        PerformSplitCheck(objectRelPosition);
                    meshGenerator.UpdateChunksAroundPosition(objectRelPosition);
                    break;
            }
        }



        public bool IsVoxelAirOrMissing(Vector3Int objectRelPosition)
        {
            if (voxelData.TryGetValue(ObjectToChunkRank(objectRelPosition), out byte[,,] chunkData))
            {
                Vector3Int chunkRelPos = ObjectToChunkRelative(objectRelPosition);
                return VoxelData.GetVoxelFromID(chunkData[chunkRelPos.x, chunkRelPos.y, chunkRelPos.z]).type == Voxel.Type.Air;
            }
            return true;
        }



        public void AddExternalForce(Vector3 force, float time, EasingFunction easingFunction, Vector3Int position)
        {
            structure.AddExternalForce(force, time, easingFunction, position);
        }



        /// <summary>
        ///     Checks if the given object-relative position is valid within the bounds of the object
        /// </summary>
        public bool CheckValidPosition(Vector3Int objectRelPosition)
        {
            objectRelPosition /= WorldManager.chunkSize;

            return voxelData.Keys.Any(chunkPos =>
                objectRelPosition.x < (chunkPos.x + 1) && objectRelPosition.x >= chunkPos.x
             && objectRelPosition.y < (chunkPos.y + 1) && objectRelPosition.y >= chunkPos.y
             && objectRelPosition.z < (chunkPos.z + 1) && objectRelPosition.z >= chunkPos.z
            );
        }


        /// <summary>
        ///     Adds a chunk at the given chunk rank position (its order amongst other chunks) 
        /// </summary>
        private byte[,,] AddChunk(Vector3Int chunkRankPosition)
        {
            byte[,,] chunkVoxels = new byte[WorldManager.chunkSize, WorldManager.chunkSize, WorldManager.chunkSize];

            for (int x = 0; x < WorldManager.chunkSize; x++)
            for (int y = 0; y < WorldManager.chunkSize; y++)
            for (int z = 0; z < WorldManager.chunkSize; z++)
                chunkVoxels[x, y, z] = (byte)Voxel.Type.Air;

            voxelData.TryAdd(chunkRankPosition, chunkVoxels);
            meshGenerator.AddChunk(chunkRankPosition);

            return chunkVoxels;
        }


        /// <summary>
        ///     Removes the chunk at the given chunk rank position (its order amongst other chunks) 
        /// </summary>
        public void RemoveChunk(Vector3Int chunkRankPosition)
        {
            if (voxelData.Remove(chunkRankPosition))
            {
                meshGenerator.RemoveChunk(chunkRankPosition);

                // Delete Voxel Object
                if (meshGenerator.transform.childCount <= 1)
                {
                    WorldManager.instance.RemoveObjectFromWorld(this);
                }

                meshGenerator.RefreshChunks();
            }
        }



        //--------------------| POSITION CONVERSIONS |--------------------//

        /// <summary>
        ///     Converts an object-relative position to a world-relative position
        /// </summary>
        public Vector3 ObjectToWorldRelative(Vector3Int objectRelativePosition, bool centered = false)
        {
            return transform.TransformPoint(centered ? objectRelativePosition + Vector3.one * 0.5f : objectRelativePosition);
        }


        /// <summary>
        ///     Converts a world-relative position to an object-relative position
        /// </summary>
        public Vector3Int WorldToObjectRelative(Vector3 worldRelativePosition)
        {
            return Vector3Int.FloorToInt(transform.InverseTransformPoint(worldRelativePosition));
        }

        public Vector3 WorldToClosestVoxelCenter(Vector3 worldRelativePosition)
        {
            return ObjectToWorldRelative(WorldToObjectRelative(worldRelativePosition), true);
        }


        /// <summary>
        ///     Converts an object-relative position to a chunk rank position (its position amongst other chunks)
        /// </summary>
        public static Vector3Int ObjectToChunkRank(Vector3Int objectRelPosition)
        {
            return Vector3Int.FloorToInt((Vector3)objectRelPosition / WorldManager.chunkSize);
        }


        /// <summary>
        ///     Converts an object-relative position to a chunk-relative position
        /// </summary>
        public static Vector3Int ObjectToChunkRelative(Vector3Int objectRelPosition)
        {
            return new Vector3Int(
                MathPD.Mod(objectRelPosition.x, WorldManager.chunkSize),
                MathPD.Mod(objectRelPosition.y, WorldManager.chunkSize),
                MathPD.Mod(objectRelPosition.z, WorldManager.chunkSize)
            );
        }



        //--------------------| RENDERING |--------------------//

        /// <summary>
        ///     Refreshes the mesh of the VoxelObject
        /// </summary>
        public void RefreshMesh() => meshGenerator.RefreshChunks();


        /// <summary>
        ///     Refreshes the material of the VoxelObject
        /// </summary>
        public void RefreshMaterial() => meshGenerator.RefreshChunkMaterials();

        public void SetPreviewMaterial()
        {
            isPreview = true;
            RefreshMaterial();
        }



        //--------------------| PHYSICS |--------------------//



        public void GetStressAt(Vector3Int position, out Vector3? compressiveStress, out Vector3? tensileStress)
        {
            structure.GetStressAt(position, out compressiveStress, out tensileStress);
        }


        public void UpdatePhysics()
        {
            if (isFoundation || isHeld)
                return;

            if (structure.HasExternalForcesToUpdate())
            {
                updatedExternalForcesLastFrame = true;

                if(CalculateStress())
                    meshGenerator.RefreshChunks();
                structure.UpdateExternalForces(true);
            }
            else if(updatedExternalForcesLastFrame)
            {
                updatedExternalForcesLastFrame = false;

                if(CalculateStress())
                    meshGenerator.RefreshChunks();
                structure.UpdateExternalForces(true);
            }
            else if (!IsAnchored())
            {
                structure.UpdateExternalForces(true);
            }

            LineManager.instance.DrawCross(transform.TransformPoint(centerOfMass), transform.rotation, Color.blue, LineObject.LineState.Ephemeral);
            collisions.Clear();
        }



        /// <summary>
        ///     Update the stress of the voxel object's structure.
        ///     Does not refresh the mesh.
        /// </summary>
        private bool CalculateStress()
        {
            structure.Reset();
            rigidbody.isKinematic = IsAnchored();
            return structure.CalculateStress();
        }


        
        private void UpdateCenterOfMass(float mass, Vector3Int objectRelPosition)
        {
            if (totalMass == 0 && mass == 0) return; //dodge divide by 0
            centerOfMass = (centerOfMass * totalMass + (objectRelPosition + Vector3.one * 0.5f) * mass) / (totalMass + mass);
            totalMass += mass;
            rigidbody.centerOfMass = centerOfMass;
        }



        /// <summary>
        /// 
        /// </summary>
        public void Detach(Vector3Int objectRelPosition, HashSet<Vector3Int> from = null)
        {
            if (!PerformSplitCheck(objectRelPosition, from))
            {
                byte[,,] data = new byte[WorldManager.chunkSize, WorldManager.chunkSize, WorldManager.chunkSize];
                for (int x = 0; x < data.GetLength(0); x++)
                {
                    for (int y = 0; y < data.GetLength(1); y++)
                    {
                        for (int z = 0; z < data.GetLength(2); z++)
                        {
                            data[x, y, z] = (byte)Voxel.Type.Air;
                        }
                    }
                }
                GetVoxel(objectRelPosition, out Voxel voxel);
                data[0,0,0] = (byte)voxel.type;
                VoxelObject newVoxelObject = WorldManager.instance.AddObjectToWorld(name + " Debris", ObjectToWorldRelative(objectRelPosition), data);
                newVoxelObject.structure.AddExternalForces(structure.PopExternalForce(objectRelPosition), Vector3Int.zero);
                SetVoxel(objectRelPosition, VoxelData.GetVoxelFromID((byte)Voxel.Type.Air), SetVoxelState.UpdatePhysics);
            }
        }
        
        
        public void PerformSplitCheck()
        {
            if(voxelData.Values.Count == 0)
                return;
            //Get the first non-air voxel
            byte[,,] voxels = voxelData.Values.First();
            Vector3Int? origin = null;
            for (int x = 0; x < voxels.GetLength(0) && !origin.HasValue; x++)
            for (int y = 0; y < voxels.GetLength(1) && !origin.HasValue; y++)
            for (int z = 0; z < voxels.GetLength(2) && !origin.HasValue; z++)
                if (voxels[x, y, z] != (byte)Voxel.Type.Air)
                    origin = new Vector3Int(x, y, z) + voxelData.Keys.First();

            Queue<Vector3Int> toVisit = new Queue<Vector3Int>();
            HashSet<Vector3Int> visited = new HashSet<Vector3Int>();

            // ReSharper disable once PossibleInvalidOperationException
            toVisit.Enqueue(origin.Value);
            while (toVisit.Count > 0)
            {
                Vector3Int current = toVisit.Dequeue();
                visited.Add(current);

                foreach (Vector3Int next in Node.GetNeighborPositionsArray(current))
                {
                    GetVoxel(next, out var voxel);
                    if (voxel && !visited.Contains(next) && !toVisit.Contains(next) && voxel.type != Voxel.Type.Air)
                        toVisit.Enqueue(next);
                }
            }

            HashSet<Vector3Int> notVisited = new HashSet<Vector3Int>();
            foreach (var keyValue in voxelData)
            {
                Vector3Int objectRelChunkPos = keyValue.Key;
                for (int x = 0; x < voxels.GetLength(0); x++)
                for (int y = 0; y < voxels.GetLength(1); y++)
                for (int z = 0; z < voxels.GetLength(2); z++)
                    if(keyValue.Value[x,y,z] != (byte) Voxel.Type.Air && !visited.Contains(objectRelChunkPos + new Vector3Int(x,y,z)))
                        notVisited.Add(objectRelChunkPos + new Vector3Int(x,y,z));
            }

            if (notVisited.Count > 0)
            {
                Vector3Int[] positions = notVisited.ToArray();
                Vector3Int minPos = MathPD.FindMin(positions);
                Vector3Int span = MathPD.FindMax(positions) - minPos + new Vector3Int(1, 1, 1);

                byte[,,] data = new byte[span.x, span.y, span.z];
                for (int x = 0; x < span.x; x++)
                for (int y = 0; y < span.y; y++)
                for (int z = 0; z < span.z; z++)
                    data[x, y, z] = (byte)Voxel.Type.Air;

                foreach (Vector3Int currVoxelPos in positions)
                {
                    Vector3Int newVoxelObjectRelativePosition = currVoxelPos - minPos;
                    GetVoxel(currVoxelPos, out Voxel voxel);
                    if (voxel)
                    {
                        data[newVoxelObjectRelativePosition.x, newVoxelObjectRelativePosition.y,
                                                newVoxelObjectRelativePosition.z] = VoxelData.GetIDFromVoxel(voxel);
                                            SetVoxel(currVoxelPos, (byte)Voxel.Type.Air, SetVoxelState.UpdateNone);
                    }
                    
                }


                VoxelObject newVoxelObject = WorldManager.instance.AddObjectToWorld(
                    name + " Split object",
                    ObjectToWorldRelative(minPos), data);

                for (int x = 0; x < span.x; x++)
                for (int y = 0; y < span.y; y++)
                for (int z = 0; z < span.z; z++)
                    newVoxelObject.structure.AddExternalForces(structure.PopExternalForce(new Vector3Int(x, y, z)),
                        new Vector3Int(x, y, z));
                newVoxelObject.PerformSplitCheck();
                meshGenerator.RefreshChunks();
            }
            
        }
        
        /// <summary>
        ///     Checks if the current voxel object is split into multiple parts
        /// </summary>
        /// <param name="originPosition">The position where we might have splitting structures</param>
        /// <param name="ignoredNeighbors">The neighbors that we consider disconnected from originPosition no matter what</param>
        private bool PerformSplitCheck(Vector3Int originPosition, HashSet<Vector3Int> ignoredNeighbors = null)
        {

            //When we break a voxel, we have a total of 5 additional possible structure
            //for each of these + 1 (base structure), we'll go through voxel by voxel,
            //adding each voxel to its own list
            //if we meet another list (current voxel is in another list),
            //we merge them. the base list always gets merged INTO it.
            HashSet<HashSet<Vector3Int>> splitObjects = new HashSet<HashSet<Vector3Int>>();
            ignoredNeighbors ??= new HashSet<Vector3Int>();

            //Each structure has a queue of what it needs to check along with what it already has checked
            Dictionary<Queue<Vector3Int>, HashSet<Vector3Int>> potentialStructures = new Dictionary<Queue<Vector3Int>, HashSet<Vector3Int>>(6);
            for (int i = 0; i < 6; i++)
            {
                //Initialise the Dictionary
                potentialStructures.Add(new Queue<Vector3Int>(), new HashSet<Vector3Int>());
            }

            //Initialise the potential structures
            Vector3Int[] originNeighbors = Node.GetNeighborPositionsArray(originPosition);
            Queue<Vector3Int>[] queues = potentialStructures.Keys.ToArray();
            for (int i = 0; i < 6; i++)
            {
                if (IsVoxelAirOrMissing(originNeighbors[i]) || (ignoredNeighbors.Count > 0 && !ignoredNeighbors.Contains(originNeighbors[i])))
                {
                    //There is block hence no structure to be seperated
                    potentialStructures.Remove(queues[i]);
                    continue;
                }
                queues[i].Enqueue(originNeighbors[i]);
            }

            if (ignoredNeighbors.Count > 0)
            {
                Queue<Vector3Int> queue = new Queue<Vector3Int>();
                queue.Enqueue(originPosition);
                potentialStructures.Add(queue, new HashSet<Vector3Int>());
            }

            HashSet<Queue<Vector3Int>> queuesToRemove = new HashSet<Queue<Vector3Int>>(6);
            while (potentialStructures.Count > 1) //Once we're done we will only have the main structure here
            {
                foreach ((Queue<Vector3Int> queue, HashSet<Vector3Int> visitedVoxels) in potentialStructures)
                {
                    if (queue.Count == 0) //We have reached the end, there is no more neighbours
                    {
                        //We know for a fact we are disconnected from the main structure
                        //Otherwise we would've returned before this
                        queuesToRemove.Add(queue);
                        splitObjects.Add(visitedVoxels);
                        continue;
                    }

                    Vector3Int currentVoxel = queue.Dequeue();
                    visitedVoxels.Add(currentVoxel);

                    bool intersected = false;
                    //Check if our voxel is in any other objects (Which means they are linked)
                    foreach (var otherValuePair in potentialStructures.Where(otherValuePair => otherValuePair.Key != queue && otherValuePair.Value.Contains(currentVoxel)))
                    {
                        queuesToRemove.Add(queue);
                        otherValuePair.Value.UnionWith(visitedVoxels);
                        intersected = true;
                        break;
                    }
                    if (intersected) continue;

                    //Adding the eligible neighbours to the voxels we need to visit
                    foreach (Vector3Int neighbour in Node.GetNeighborPositionsArray(currentVoxel))
                        if (!IsVoxelAirOrMissing(neighbour) && !visitedVoxels.Contains(neighbour)
                                                            && !(currentVoxel.Equals(originPosition) && ignoredNeighbors.Contains(neighbour)
                                                                 || neighbour.Equals(originPosition) && ignoredNeighbors.Contains(currentVoxel)))
                            queue.Enqueue(neighbour);

                }

                //Can't modify something while looping over it so i threw it outside
                foreach (Queue<Vector3Int> queue in queuesToRemove)
                {
                    potentialStructures.Remove(queue);
                }
            }

            //Populate and create each new voxel objects
            foreach (HashSet<Vector3Int> currObjectVoxelPositions in splitObjects)
            {
                Vector3Int[] positions = currObjectVoxelPositions.ToArray();
                Vector3Int minPos = MathPD.FindMin(positions);
                Vector3Int span = MathPD.FindMax(positions) - minPos + new Vector3Int(1, 1, 1);

                byte[,,] data = new byte[span.x, span.y, span.z];
                for (int x = 0; x < span.x; x++)
                for (int y = 0; y < span.y; y++)
                for (int z = 0; z < span.z; z++)
                    data[x, y, z] = (byte)Voxel.Type.Air;

                foreach (Vector3Int currVoxelPos in positions)
                {
                    Vector3Int newVoxelObjectRelativePosition = currVoxelPos - minPos;
                    GetVoxel(currVoxelPos, out Voxel voxel);
                    data[newVoxelObjectRelativePosition.x, newVoxelObjectRelativePosition.y, newVoxelObjectRelativePosition.z] = VoxelData.GetIDFromVoxel(voxel);
                    SetVoxel(currVoxelPos, (byte)Voxel.Type.Air, SetVoxelState.UpdateNone);
                }


                VoxelObject newVoxelObject = WorldManager.instance.AddObjectToWorld(
                    name + " Debris",
                    ObjectToWorldRelative(minPos), data);

                for (int x = 0; x < span.x; x++)
                for (int y = 0; y < span.y; y++)
                for (int z = 0; z < span.z; z++)
                    newVoxelObject.structure.AddExternalForces(structure.PopExternalForce(new Vector3Int(x, y, z)), new Vector3Int(x, y, z));
            }
            return splitObjects.Count > 0;
        }



        //--------------------| DATA |--------------------//

        /// <summary>
        /// Name (string), 
        /// IsSelected (bool), 
        /// IsFoundation (bool), 
        /// Position (x,y,z), 
        /// Rotation (x,y,z,w), 
        /// Anchor count (int), 
        /// CenterMass(x,y,z), 
        /// TotMass (float), 
        /// Chunk count (int), 
        /// [Chunk data]
        /// </summary>
        public List<byte> Save()
        {
            List<byte> objectData = new List<byte>();

            DataHelper.AddText(name, objectData);
            objectData.AddRange(BitConverter.GetBytes(PlayerSelection.instance.IsSelecting(this)));
            objectData.AddRange(BitConverter.GetBytes(isFoundation));
            DataHelper.AddVector3(transform.position, objectData);
            DataHelper.AddQuaternion(transform.rotation, objectData);
            objectData.AddRange(BitConverter.GetBytes(anchorPositions.Count()));
            DataHelper.AddVector3(centerOfMass, objectData);
            objectData.AddRange(BitConverter.GetBytes(totalMass));

            objectData.AddRange(BitConverter.GetBytes(voxelData.Count())); //chunk count


            foreach (Vector3Int currChunk in voxelData.Keys)
                objectData.AddRange(SaveChunk(currChunk));

            return objectData;
        }

        /// <summary>
        /// Position (x,y,z), [Voxel Position, Voxel Flags]
        /// </summary>
        /// <param name="chunkPos"></param>
        /// <returns></returns>
        private List<byte> SaveChunk(Vector3Int chunkPos)
        {
            List<byte> chunkData = new List<byte>();
            DataHelper.AddVector3(chunkPos, chunkData);

            byte[,,] currVoxelData = voxelData[chunkPos];
            chunkData.AddRange(currVoxelData.Cast<byte>());

            return chunkData;
        }
    }

    public enum SetVoxelState
    {
        UpdateNone,
        UpdateMesh,
        UpdatePhysics,
        UpdateAll
    }
}