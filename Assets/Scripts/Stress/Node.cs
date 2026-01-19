using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Rendering;
using Voxels;
using Debug = System.Diagnostics.Debug;

namespace Stress
{
    /// <summary>
    /// A singular voxel as used in Structure to calculate the stress. This can be viewed as a node in a graph representing the dependencies of the voxels.
    /// </summary>
    public class Node
    {
        //STRESSES
        private Vector3? tensileStress;
        private Vector3? compressiveStress;
        private readonly HashSet<Force> externalForces;

        //DEPENDENCIES
        private Node[] dependencies; //Nodes required to calculate stress
        private int nonDependenciesNeighbours;

        //POSITIONS
        public Vector3Int pos;
        public Node anchorPivot;

        //STRUCTURE & VOXEL
        private readonly Structure structure;
        private readonly VoxelObject voxelObject;
        private readonly Voxel voxel;

        public Node(Vector3Int pos, Structure structure, HashSet<Force> externalForces)
        {
            this.structure = structure;
            voxelObject = structure.voxelObject;
            voxelObject.GetVoxel(pos, out voxel);
            this.externalForces = externalForces ?? new HashSet<Force>();

            this.pos = pos;
        }


        //--------------------| STRESS CALCULATIONS |--------------------//

        /// <summary>
        /// Calculates the stress this node has by first checking the stress given on each of its
        /// neighbors and then projecting the sum of those stresses.
        /// </summary>
        /// <returns>If the current node should break</returns>
        public bool CalculateStress()
        {
            Vector3 stress = CalculateDependencyStress();

            //add external forces
            if (externalForces != null)
            {
                stress = externalForces.Aggregate(stress, (current, force) => current + force.GetAverageForceSinceLastCalculated());
            }

            //Add our own weight to the stress
            stress += voxel.weight * ((voxelObject.transform.rotation) * Vector3.down);
            
            Vector3 nearestAnchorDir = voxelObject.transform.rotation * (pos - anchorPivot.pos); 
            //We project the stress vector on the anchor plane to make an estimation of a lever
            tensileStress = Vector3.ProjectOnPlane(stress, nearestAnchorDir);
            compressiveStress = Vector3.Project(stress, nearestAnchorDir);
            DrawStress();
            
            bool shouldBreak = (tensileStress.Value + compressiveStress.Value).magnitude > voxel.maxStress 
                               && !(voxel.isAnchored || voxelObject.anchorPositions.Contains(pos));//Hack de la mort

            if (shouldBreak)
            {
                tensileStress = Vector3.zero;
                compressiveStress = Vector3.zero;
            }
            
            return shouldBreak;
        }

        public void AddExternalForce(Force force)
        {
            if (force != null)
            {
                externalForces.Add(force);
            }
        }

        /// <summary>
        ///  Gets the sum of the stress vectors of each of its dependencies.
        /// </summary>
        private Vector3 CalculateDependencyStress()
        {
            Vector3 stress = Vector3.zero;
            foreach (Node dependency in dependencies)
            {
                Vector3 dependencyStress = dependency.GetStress();
                //We divide by the amount of non dependency neighbours because they carry load evenly
                stress += dependencyStress / dependency.nonDependenciesNeighbours;
            }

            return stress;
        }

        /// <summary>
        /// Asks the line manager to render the arrows used for stress.
        /// <br/> Currently only shows the total stress.
        /// </summary>
        private void DrawStress()
        {
            if (anchorPivot == this)
                return;
            Debug.Assert(tensileStress != null, nameof(tensileStress) + " != null");
            Debug.Assert(compressiveStress != null, nameof(compressiveStress) + " != null");
            LineManager.instance.DrawStressArrow(
                voxelObject.ObjectToWorldRelative(pos, true),
                Quaternion.Inverse(voxelObject.transform.rotation) * (tensileStress.Value + (compressiveStress.Value + tensileStress.Value)).normalized,
                (tensileStress.Value + (compressiveStress.Value + tensileStress.Value)).magnitude
            );
        }

        //--------------------| DEPENDENCY STUFF |--------------------//
        /// <summary>
        /// Checks every neighbour. If we find one that does not have any dependencies, we add it to ours.
        /// We also check if the node was already checked before, if it wasn't we add it to the queue.
        /// </summary>
        public void GenerateDependencies()
        {
            HashSet<Vector3Int> neighbors = GetNeighborPositions(pos);
            HashSet<Node> dependenciesList = new HashSet<Node>();
            foreach (Vector3Int neighborPos in neighbors)
            {
                if (!voxelObject.GetVoxel(neighborPos, out Voxel neighborVoxel) || !neighborVoxel.isSolid)
                    continue;
                
                bool hadNode = structure.HasNode(neighborPos); //Needed to know if we have to enqueue
                Node node = structure.GetOrCreateNode(neighborPos);

                if (node.dependencies == null) //Needed because we don't want circular dependencies
                {
                    node.anchorPivot = anchorPivot;
                    dependenciesList.Add(node);
                }
                else
                {
                    nonDependenciesNeighbours++; //Used for math in CalculateStress()
                }

                //If we haven't looked at this neighbor, we enqueue it.
                if (!hadNode) structure.AddNodeToQueue(node);
            }

            dependencies = dependenciesList.ToArray();
        }

        public void EnqueueDependencies()
        {
            foreach (Node node in dependencies) 
                structure.AddNodeToQueue(node);
        }

        //--------------------| GETTERS |--------------------//

        private Vector3 GetStress()
        {
            // Check if stress was already calculated
            if (tensileStress.HasValue && compressiveStress.HasValue)
                return tensileStress.Value + compressiveStress.Value;
            
            CalculateStress();
            Debug.Assert(tensileStress != null, nameof(tensileStress) + " != null");
            Debug.Assert(compressiveStress != null, nameof(compressiveStress) + " != null");
            return tensileStress.Value + compressiveStress.Value;
        }
        
        public Vector3? GetCompressiveStress()
        {
            return compressiveStress;
        }

        public Vector3? GetTensileStress()
        {
            return tensileStress;
        }

        public HashSet<Vector3Int> GetDependenciesPositions()
        {
            HashSet<Vector3Int> dependenciesSet = new HashSet<Vector3Int>();
            foreach (Node dependency in dependencies)
            {
                dependenciesSet.Add(dependency.pos);
            }
            return dependenciesSet;
        }

        public static HashSet<Vector3Int> GetNeighborPositions(Vector3Int pos)
        {
            return new HashSet<Vector3Int>
            {
                pos + Vector3Int.forward,
                pos + Vector3Int.back,
                pos + Vector3Int.left,
                pos + Vector3Int.right,
                pos + Vector3Int.up,
                pos + Vector3Int.down
            };
        }
        
        public static Vector3Int[] GetNeighborPositionsArray(Vector3Int pos)
        {
            return new []
            {
                pos + Vector3Int.forward,
                pos + Vector3Int.back,
                pos + Vector3Int.left,
                pos + Vector3Int.right,
                pos + Vector3Int.up,
                pos + Vector3Int.down
            };
        }
    }
}