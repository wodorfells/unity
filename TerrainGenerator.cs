using UnityEngine;

[RequireComponent(typeof(Terrain))]
public class TerrainGenerator : MonoBehaviour
{
    public int heightmapResolution = 257;
    public int terrainSize = 256;
    public float terrainHeight = 20f;
    public float noiseScale = 20f;

    void Start()
    {
        Terrain terrain = GetComponent<Terrain>();

        TerrainData terrainData = new TerrainData();
        terrainData.heightmapResolution = heightmapResolution;
        terrainData.size = new Vector3(terrainSize, terrainHeight, terrainSize);

        terrainData.SetHeights(0, 0, GenerateHeights());

        terrain.terrainData = terrainData;
    }

    float[,] GenerateHeights()
    {
        float[,] heights = new float[heightmapResolution, heightmapResolution];

        float offsetX = Random.Range(0f, 10000f);
        float offsetY = Random.Range(0f, 10000f);

        for (int y = 0; y < heightmapResolution; y++)
        {
            for (int x = 0; x < heightmapResolution; x++)
            {
                float xCoord = (float)x / (heightmapResolution - 1) * noiseScale + offsetX;
                float yCoord = (float)y / (heightmapResolution - 1) * noiseScale + offsetY;

                heights[y, x] = Mathf.PerlinNoise(xCoord, yCoord);
            }
        }

        return heights;
    }
}