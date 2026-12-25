using UnityEngine;

namespace StreetKings3D
{
    /// <summary>
    /// Creates a lightweight placeholder grid of roads and buildings at runtime.
    /// Replace generated primitives with authored art before release.
    /// </summary>
    public sealed class ProceduralCityBlock : MonoBehaviour
    {
        [SerializeField, Min(1)] private int blocksPerSide = 4;
        [SerializeField, Min(10f)] private float blockSize = 30f;
        [SerializeField, Min(4f)] private float roadWidth = 8f;
        [SerializeField] private int randomSeed = 1234;
        [SerializeField] private Material roadMaterial;
        [SerializeField] private Material buildingMaterial;

        [ContextMenu("Generate Placeholder City")]
        public void Generate()
        {
            ClearGenerated();
            Random.State oldState = Random.state;
            Random.InitState(randomSeed);
            float span = blocksPerSide * blockSize;
            for (int x = 0; x <= blocksPerSide; x++)
                CreatePrimitive("Road X " + x, PrimitiveType.Cube,
                    new Vector3(x * blockSize - span * 0.5f, -0.1f, 0f),
                    new Vector3(roadWidth, 0.2f, span + blockSize), roadMaterial);
            for (int z = 0; z <= blocksPerSide; z++)
                CreatePrimitive("Road Z " + z, PrimitiveType.Cube,
                    new Vector3(0f, -0.1f, z * blockSize - span * 0.5f),
                    new Vector3(span + blockSize, 0.2f, roadWidth), roadMaterial);

            for (int x = 0; x < blocksPerSide; x++)
            for (int z = 0; z < blocksPerSide; z++)
            {
                float cx = (x + 0.5f) * blockSize - span * 0.5f;
                float cz = (z + 0.5f) * blockSize - span * 0.5f;
                for (int i = 0; i < 3; i++)
                {
                    Vector3 position = new Vector3(cx + Random.Range(-7f, 7f), 0f,
                        cz + Random.Range(-7f, 7f));
                    float height = Random.Range(7f, 24f);
                    CreatePrimitive("Building", PrimitiveType.Cube, position + Vector3.up * height * 0.5f,
                        new Vector3(Random.Range(5f, 9f), height, Random.Range(5f, 9f)), buildingMaterial);
                }
            }
            Random.state = oldState;
        }

        private void CreatePrimitive(string objectName, PrimitiveType type, Vector3 position,
            Vector3 scale, Material material)
        {
            GameObject item = GameObject.CreatePrimitive(type);
            item.name = objectName;
            item.transform.SetParent(transform, false);
            item.transform.localPosition = position;
            item.transform.localScale = scale;
            if (material != null) item.GetComponent<Renderer>().sharedMaterial = material;
        }

        private void ClearGenerated()
        {
            for (int i = transform.childCount - 1; i >= 0; i--)
            {
                GameObject child = transform.GetChild(i).gameObject;
#if UNITY_EDITOR
                if (!Application.isPlaying) DestroyImmediate(child);
                else Destroy(child);
#else
                Destroy(child);
#endif
            }
        }
    }
}
