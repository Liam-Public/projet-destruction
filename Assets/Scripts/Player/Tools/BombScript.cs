using Managers;
using Menus;
using Mesh;
using UnityEngine;
using Utils;
using Voxels;

namespace Player.Tools
{
    /// <summary>
    /// A bomb hat has been thrown by the player
    /// </summary>
    public class BombScript : MonoBehaviour
    {
        [Header("Settings")]
        [SerializeField] private float bombStrength;
        [SerializeField] private float bombRadius;

        [Header("Attributes")]
        [SerializeField] private AudioClip sound;
        [SerializeField] private new Collider collider;
        [SerializeField] private GameObject explosionPrefab;

        private bool hasCollided;
        //just give up already if you have more than
        private readonly Collider[] overlapSphereResults = new Collider[500];

        private void Update()
        {
            if (transform.position.y <= -500) 
                Destroy(gameObject);
        }

        private void OnCollisionEnter(Collision collision) //TODO enlever calcul stress fondation
        {
            if (hasCollided) return;
            if (!collision.collider.transform.TryGetComponent(out ChunkMesh _)) return;
            hasCollided = true;

            Explode(transform.position);

            // Explosion effect
            if (Settings.instance.IsParticleEnabled())
            {
                GameObject explosion = Instantiate(explosionPrefab);
                explosion.transform.position = transform.position;
                //explosion.transform.localScale = new Vector3(bombRadius, bombRadius, bombRadius);

                Destroy(explosion, 1f);
            }

            MusicManager.instance.PlaySoundAt(transform.position, sound);

            Destroy(gameObject);
        }

        private void Explode(Vector3 explosionPosition)
        {
            int size = Physics.OverlapSphereNonAlloc(explosionPosition, bombRadius, overlapSphereResults);
            for (int i = 0; i < size; i++)
            {
                var hitCol = overlapSphereResults[i];
                Rigidbody component = hitCol.gameObject.transform.parent?.parent?.GetComponent<Rigidbody>() ?? hitCol.GetComponent<Rigidbody>();
                if (component != null)
                {
                    VoxelObject voxelObject = component.GetComponent<VoxelObject>();
                    if (voxelObject != null)
                    {
                        if (!voxelObject.isFoundation)
                        {
                            for (int x = 0; x + 0.5 < hitCol.bounds.max.x; x++)
                            {
                                for (int y = 0; y + 0.5 < hitCol.bounds.max.y; y++)
                                {
                                    for (int z = 0; z + 0.5 < hitCol.bounds.max.z; z++)
                                    {
                                        Vector3 direction = hitCol.transform.TransformPoint(x + .5f, y + +.5f, z + .5f) - explosionPosition;
                                        if (direction.magnitude <= bombRadius && Physics.Raycast(explosionPosition, direction, out RaycastHit hit, bombRadius))
                                        {
                                            Vector3Int position = voxelObject.WorldToObjectRelative(hit.point + direction.normalized);
                                            voxelObject.AddExternalForce(
                                                bombStrength / (4 * Mathf.PI * Mathf.Pow(hit.distance, 2)) * -direction,
                                                Time.fixedDeltaTime * 10,
                                                EasingFunction.EaseInOutSine,
                                                position
                                            );
                                        }
                                    }
                                }
                            }
                        }
                    }
                    else
                    {
                        component.AddExplosionForce(bombStrength, explosionPosition, bombRadius, 1, ForceMode.Impulse);
                    
                    }
                }
            }
        }

        private void OnDrawGizmos()
        {
            Gizmos.DrawWireSphere(transform.position, bombRadius * transform.localScale.magnitude);
        }
    }
}