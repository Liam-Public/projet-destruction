using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using Rendering;
using Managers;
using Voxels;
using System;
using Utils;

namespace Stress
{
    /// <summary>
    /// The class used to calculate the stress on each of the VoxelObject's voxel. This is done by building a tree from the anchor to each voxel,
    /// the vertecies of the tree representing a transfer of stress (dependency) and the vertexes representing a voxel. For performance reason, the
    /// stress is not calculated automatically and should be updated manually by the parent VoxelObject using the appropriate methods.
    /// </summary>
    public class Structure
    {
        private Node[] anchors;

        private readonly Dictionary<Vector3Int, Node> calculatedNodes = new Dictionary<Vector3Int, Node>();
        private readonly Queue<Node> nodeQueue = new Queue<Node>();
        private readonly Dictionary<Vector3Int, HashSet<Force>> externalForces = new Dictionary<Vector3Int, HashSet<Force>>();
        public readonly VoxelObject voxelObject;


        public Structure(VoxelObject voxelObject)
        {
            this.voxelObject = voxelObject;
        }

        /// <summary>
        ///     Gets the compressive and tensile stress respectively for a given voxel.
        ///     Returns false if there was no node.
        /// </summary>
        public bool GetStressAt(Vector3Int position, out Vector3? compressiveStress, out Vector3? tensileStress)
        {
            compressiveStress = null;
            tensileStress = null;

            if (!HasNode(position) || !calculatedNodes.TryGetValue(position, out var node))
                return false;
            compressiveStress = node.GetCompressiveStress();
            tensileStress = node.GetTensileStress();

            return true;
        }

        public void Reset()
        {
            LineManager.instance.ClearLines();

            nodeQueue.Clear();
            calculatedNodes.Clear();
            InitialiseNodes();
        }

        private void InitialiseNodes()
        {
            HashSet<Node> anchorsList = new HashSet<Node>();
            foreach (Vector3Int anchorPos in FindAnchors())
            {
                //Initialises anchor node and all of its dependencies
                Node anchor = new Node(anchorPos, this, externalForces.GetValueOrDefault(anchorPos, null));
                calculatedNodes[anchorPos] = anchor;
                nodeQueue.Enqueue(anchor);
                anchorsList.Add(anchor);
                anchor.anchorPivot = anchor;
            }

            //Calculate dependencies using a bfs
            while (nodeQueue.Count > 0)
            {
                Node dNode = nodeQueue.Dequeue();
                dNode.GenerateDependencies();
            }

            anchors = anchorsList.ToArray();
        }


        public void AddExternalForce(Vector3 forceValue, float time, EasingFunction easingFunction, Vector3Int position)
        {
            Force force = new Force(time, forceValue, easingFunction);
            AddExternalForce(force, position);
        }

        private void AddExternalForce(Force force, Vector3Int position)
        {
            if (!externalForces.ContainsKey(position))
            {
                externalForces.Add(position, new HashSet<Force>());
            }

            externalForces[position].Add(force);
            if (calculatedNodes.TryGetValue(position, out Node node))
            {
                node.AddExternalForce(force);
            }
        }

        public void AddExternalForces(HashSet<Force> forces, Vector3Int position)
        {
            foreach (Force force in forces)
            {
                AddExternalForce(force, position);
            }
        }

        public HashSet<Force> PopExternalForce(Vector3Int pos)
        {
            HashSet<Force> returnHashSet = externalForces.GetValueOrDefault(pos, new HashSet<Force>());
            externalForces[pos] = new HashSet<Force>();
            return returnHashSet;
        }

        public bool HasExternalForcesToUpdate() => externalForces.Count > 0;

        /// <summary>
        /// 
        /// </summary>
        /// <returns>True if the mesh needs to be updated</returns>
        public bool CalculateStress()
        {
            Stack<Node> stressStack = new Stack<Node>();
            foreach (Node anchor in anchors)
                nodeQueue.Enqueue(anchor);

            //Put all the nodes in the stack with bfs
            while (nodeQueue.Count > 0)
            {
                Node node = nodeQueue.Dequeue();
                node.EnqueueDependencies();
                stressStack.Push(node);
            }

            Node brokenNode = null;
            foreach (Node currNode in stressStack)
            {
                if (currNode.CalculateStress())
                {
                    //The node broke, we have to exit the stress stack before doing something
                    brokenNode = currNode;
                    break;
                }
            }

            if (brokenNode != null)
            {
                //Removing the node will force VoxelObject to perform a split check
                HashSet<Vector3Int> detachedNeighbors = Node.GetNeighborPositions(brokenNode.pos);
                detachedNeighbors.ExceptWith(brokenNode.GetDependenciesPositions());
                detachedNeighbors.RemoveWhere(pos => voxelObject.IsVoxelAirOrMissing(pos));
                voxelObject.Detach(brokenNode.pos, detachedNeighbors);
                //voxelObject.SetVoxel(brokenNode.pos, VoxelData.FetchVoxelByType(Voxel.Type.Air), false);
                return true;
            }

            return false;
        }

        public void UpdateExternalForces(bool applyToRigidbody)
        {
            voxelObject.rigidbody.maxLinearVelocity = 25;
            HashSet<Vector3Int> keysToRemove = new HashSet<Vector3Int>();
            Vector3 forceResultant = Vector3.zero;
            foreach (var forceSet in externalForces)
            {
                HashSet<Force> forcesToRemove = new HashSet<Force>();
                foreach (Force force in forceSet.Value)
                {
                    Vector3 forceVector = force.GetAverageForceSinceLastCalculated();
                    forceResultant += forceVector;
                    if (applyToRigidbody)
                    {
                        Vector3 pos = voxelObject.ObjectToWorldRelative(forceSet.Key, true);
                        LineManager.instance.DrawStressArrow(pos, forceVector, forceVector.magnitude,
                            LineObject.LineState.Ephemeral);
                        voxelObject.rigidbody.AddForceAtPosition(forceVector, pos, ForceMode.Impulse);
                    }

                    force.ConsiderCalculated();
                    if (force.isExpired)
                    {
                        forcesToRemove.Add(force);
                    }
                }

                forceSet.Value.ExceptWith(forcesToRemove);

                if (forceSet.Value.Count == 0)
                {
                    keysToRemove.Add(forceSet.Key);
                }
            }

            foreach (Vector3Int key in keysToRemove)
            {
                externalForces.Remove(key);
            }

            if (applyToRigidbody)
            {
                //add gravity
                Vector3 forceGravite = 9.81f * voxelObject.totalMass * Vector3.down;

                LineManager.instance.DrawArrow(voxelObject.transform.TransformPoint(voxelObject.centerOfMass),
                    4 * forceGravite.normalized, Color.yellow, LineObject.LineState.Ephemeral);

                voxelObject.rigidbody.AddForceAtPosition(forceGravite,
                    voxelObject.transform.TransformPoint(voxelObject.centerOfMass));
                forceResultant += forceGravite;
                if (WorldManager.instance.voxelObjects.Count < 10)
                {
                    ApplyNormalsToRigidBody(forceResultant);
                }
            }
        }

        private void ApplyNormalsToRigidBody(Vector3 forceResultante)
        {
            /*
             * On prend la force résultante et on l'annule dans toutes les directions où le produit scalaire entre la force et la normale de la colision est positive.
             * On distribue la force inverse à appliquer selon la grandeur du produit scalaire parmis les points de contacts.
             */
            List<Vector3> contactNormals = new List<Vector3>();
            List<Vector3> contactPoints = new List<Vector3>();
            foreach (Collision collision in voxelObject.collisions)
            {
                for (int i = 0; i < collision.contactCount; i++)
                {
                    ContactPoint contact = collision.GetContact(i);
                    contactNormals.Add(contact.normal * -1);
                    contactPoints.Add(contact.point);
                }
            }

            float[] relativeNormalStrengths = new float[contactNormals.Count];
            float totalNormalStrength = 0;
            for (int i = 0; i < contactNormals.Count; i++)
            {
                float normalStrength = Math.Max(0, Vector3.Dot(contactNormals[i], forceResultante));
                relativeNormalStrengths[i] = normalStrength;
                totalNormalStrength += normalStrength;
            }

            if (totalNormalStrength != 0)
            {
                totalNormalStrength /= (forceResultante.magnitude * 0.95f);
                for (int i = 0; i < relativeNormalStrengths.Length; i++)
                {
                    relativeNormalStrengths[i] /= totalNormalStrength;
                }

                Vector3 totalNormal = Vector3.zero;
                for (int i = 0; i < contactPoints.Count; i++)
                {
                    Vector3 project = Vector3.Project(contactNormals[i] * (relativeNormalStrengths[i] * -1),
                        contactNormals[i]);
                    totalNormal += project;
                    //voxelObject.rigidbody.AddForceAtPosition(project, contactPoints[i]);

                    LineManager.instance.DrawArrow((contactPoints[i]), 2 * project.normalized, Color.red,
                        LineObject.LineState.Ephemeral);
                    // If we have more that 3 contact points, we consider the object stable enough and we let it settle
                    if (contactPoints.Count < 3)
                    {
                        voxelObject.rigidbody.AddForceAtPosition(project, contactPoints[i]);
                    }
                }

                if (contactPoints.Count >= 3)
                {
                    voxelObject.rigidbody.AddForce(forceResultante);
                }
            }
        }

        public bool HasNode(Vector3Int nodePos)
        {
            return calculatedNodes.ContainsKey(nodePos);
        }

        public Node GetOrCreateNode(Vector3Int nodePos)
        {
            if (calculatedNodes.TryGetValue(nodePos, out Node node)) return node;
            
            node = new Node(nodePos, this, externalForces.GetValueOrDefault(nodePos, null));
            calculatedNodes[nodePos] = node;

            return node;
        }

        private HashSet<Vector3Int> FindAnchors()
        {
            //TODO figure out how to find anchors (Ideally not start from the ground since it's pointless calculations)
            return voxelObject.anchorPositions;
        }

        public void AddNodeToQueue(Node node)
        {
            if (!nodeQueue.Contains(node))
                nodeQueue.Enqueue(node);
        }

        public Node FindNearestAnchor(Node node)
        {
            Node nearestAnchor = null;
            foreach (Node anchor in anchors)
            {
                if (nearestAnchor == null ||
                    (nearestAnchor.pos - node.pos).sqrMagnitude > (anchor.pos - node.pos).sqrMagnitude)
                {
                    nearestAnchor = anchor;
                }
            }

            return nearestAnchor;
        }
    }
}