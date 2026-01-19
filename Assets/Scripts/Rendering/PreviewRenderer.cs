using UnityEngine.SceneManagement;
using System.Collections.Generic;
using UnityEngine.Events;
using UnityEngine;
using Voxels;

namespace Rendering
{
    public class PreviewRenderer : MonoBehaviour
    {
        public static readonly Dictionary<Voxel.Type, Texture2D> voxelTextures = new Dictionary<Voxel.Type, Texture2D>();

        public static readonly UnityEvent onPreviewsRendered = new UnityEvent();

        public int voxelSize = 3;
        public Vector2Int renderSize;

        public Camera cam;
        private void Start()
        {
            if(voxelTextures.Count > 0) 
                return;
            
            float correctedScale = 3 / (float) voxelSize;
            transform.localScale = new Vector3(correctedScale,correctedScale,correctedScale);

            foreach (Voxel voxel in VoxelData.InitVoxels())
            {
                VoxelObject voxelObject = CreateObjectToWorld(voxel.name,GetVoxelArray(voxelSize, voxel));

                Rect rect = new Rect(0, 0, renderSize.x,renderSize.y);
                RenderTexture renderTexture = new RenderTexture((int)rect.width, (int) rect.height, 24);
                Texture2D image = new Texture2D(renderTexture.width, renderTexture.height, TextureFormat.RGBA32, false);
                
                cam.targetTexture = renderTexture;
                cam.Render();

                RenderTexture.active = renderTexture;
                image.ReadPixels(rect, 0, 0);
                
                cam.targetTexture = null;
                RenderTexture.active = null;

                Destroy(renderTexture);
                image.Apply();
                voxelTextures.Add(voxel.type, image);
                voxelObject.transform.position = new Vector3(0, -1000, 0);
                DestroyImmediate(voxelObject.gameObject);
            }
            
            // Finalizing
            Debug.Log("Initialized previews");
            AsyncOperation operation = SceneManager.UnloadSceneAsync("CubeRender");
            System.Diagnostics.Debug.Assert(operation != null, nameof(operation) + " != null");
            operation.completed += (_) => onPreviewsRendered.Invoke();

            Destroy(this);
        }


        private byte[,,] GetVoxelArray(int size, Voxel voxel)
        {
            byte[,,] arr = new byte[size, size, size];

            for (int x = 0; x < size; ++x)
            for (int y = 0; y < size; ++y)
            for (int z = 0; z < size; ++z)
                arr[x, y, z] = VoxelData.GetIDFromVoxel(voxel);

            return arr;
        }

        private VoxelObject CreateObjectToWorld(string name, byte[,,] voxels)
        {
            GameObject voxelObject = new GameObject(name);
            VoxelObject voxelObjectScript = voxelObject.AddComponent<VoxelObject>();

            voxelObjectScript.Initialize(voxels, true);
            voxelObjectScript.SetPreviewMaterial();

            voxelObject.transform.SetParent(transform, false);
            voxelObject.transform.position = transform.position;
            return voxelObjectScript;
        }
    }
}