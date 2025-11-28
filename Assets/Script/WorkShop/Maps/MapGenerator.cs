using UnityEngine;

public class MapGenerator : MonoBehaviour
{
    [Header("Ground Settings")]
    public Material groundMaterial;
    public Vector3 groundCenter = Vector3.zero;
    public Vector3 groundScale = new Vector3(200f, 200f, 200f);

    [Header("Nature Prefabs")]
    public GameObject[] treePrefabs;
    public GameObject[] grassPrefabs;
    public GameObject[] flowerPrefabs;
    public GameObject[] rockPrefabs;
    public GameObject[] mushroomPrefabs;
    public GameObject[] housePrefabs;

    [Header("Spawn Settings")]
    public int objectsPerType = 100;
    public int houseCount = 10;

    private float halfWidth;
    private float halfDepth;

    private void Start()
    {
        SetupGround();
        CalculateBounds();

        PlaceDecorations(treePrefabs, objectsPerType, 0.6f);
        PlaceDecorations(grassPrefabs, objectsPerType, 0.5f);
        PlaceDecorations(flowerPrefabs, objectsPerType, 0.4f);
        PlaceDecorations(rockPrefabs, objectsPerType, 0.35f);
        PlaceDecorations(mushroomPrefabs, objectsPerType, 0.3f);
        PlaceDecorations(housePrefabs, houseCount, 0.2f);
    }

    private void SetupGround()
    {
        GameObject quad = GameObject.CreatePrimitive(PrimitiveType.Quad);
        quad.name = "GroundQuad";
        quad.transform.position = groundCenter;
        quad.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
        quad.transform.localScale = groundScale;

        if (quad.GetComponent<Collider>() == null)
        {
            quad.AddComponent<MeshCollider>();
        }

        if (groundMaterial != null)
        {
            Renderer r = quad.GetComponent<Renderer>();
            r.sharedMaterial = groundMaterial;
        }
    }

    private void CalculateBounds()
    {
        halfWidth = groundScale.x * 0.5f;
        halfDepth = groundScale.z * 0.5f;
    }

    private Vector3 GetRandomPoint()
    {
        float x = Random.Range(-halfWidth, halfWidth);
        float z = Random.Range(-halfDepth, halfDepth);
        return new Vector3(groundCenter.x + x, 100f, groundCenter.z + z);
    }

    private void PlaceDecorations(GameObject[] prefabs, int count, float noiseThreshold)
    {
        if (prefabs == null || prefabs.Length == 0 || count <= 0) return;

        int placed = 0;
        int guard = 0;
        int guardLimit = count * 10;

        while (placed < count && guard < guardLimit)
        {
            guard++;
            Vector3 rayOrigin = GetRandomPoint();
            RaycastHit hit;

            if (Physics.Raycast(rayOrigin, Vector3.down, out hit, 200f))
            {
                Vector3 pos = hit.point;

                float noise = Mathf.PerlinNoise(pos.x * 0.05f, pos.z * 0.05f);
                if (noise < noiseThreshold) continue;

                int index = Random.Range(0, prefabs.Length);
                GameObject obj = Instantiate(prefabs[index], pos, Quaternion.Euler(0, Random.Range(0f, 360f), 0));
                float scale = Random.Range(0.9f, 1.1f);
                obj.transform.localScale *= scale;

                placed++;
            }
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Vector3 size = new Vector3(groundScale.x, 0.01f, groundScale.z);
        Gizmos.DrawWireCube(groundCenter + Vector3.up * 0.01f, size);
    }
}
