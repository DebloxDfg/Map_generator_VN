using UnityEngine;
using UnityEngine.Tilemaps;
using Unity.Mathematics;
using Random = UnityEngine.Random;

public class WorldGenerator : MonoBehaviour
{
    [Header("Map settings")]
    public int mapWidth = 200;
    public int mapLenght = 100;
    public int waterLevel = 10;

    [Header("Tile settings")]
    public Tilemap tilemap;
    public TileBase jungleTile;
    public TileBase savannaTile;
    public TileBase desertTile;
    public TileBase wetForestTile;
    public TileBase forestTile;
    public TileBase stepeTile;
    public TileBase waterTile;

    [Header("Noise settings")]
    public int baseHeight = 20;
    public float baseTempuratureC = 20.5f;
    public float baseHumidity = 20.5f;
    public float noiseScale = .5f;

    [Header("Biome settings")]
    public float humidityLimit = 80f;
    public float humidityMiddle = 50f;
    public float temperatureLimitC = 34f;
    public float temperatureMiddleC = 15f;

    private bool[,] landMass;
    private float[,] temperature;
    private float[,] humididty;

    private float2 offset1;
    private float2 offset2;
    private float2 offset3;


    void Start()
    {
        GenerateChunk();
    }

    void GenerateChunk()
    {
        landMass = new bool[mapWidth, mapLenght];
        temperature = new float[mapWidth, mapLenght];
        humididty = new float[mapWidth, mapLenght];

        GenerateSeeds();
        GenerateTileData();
        DrawTiles();
    }

    void GenerateSeeds()
    {
        var seed = Random.Range(-1000, 1000);
        offset1 = new float2(seed, seed);

        seed = Random.Range(-1000, 1000);
        offset2 = new float2(seed, seed);

        seed = Random.Range(-1000, 1000);
        offset3 = new float2(seed, seed);
    }

    void GenerateTileData()
    {

        for(int x = 0; x < mapWidth ; x++)
        {
            //Land mass
            for(int z = 0; z < mapLenght ; z++)
            {
                var dx = (x + offset1.x) * noiseScale;
                var dz = (z + offset1.y) * noiseScale;

                var n = noise.snoise(new float2(dx, dz));
                var height = baseHeight + Mathf.RoundToInt(n * baseHeight);

                if(height > (waterLevel^5))
                {
                    landMass[x, z] = true;
                }
            }
            
            //Temperature
            for(int z = 0; z < mapLenght ; z++)
            {
                var dx = (x + offset2.x) * noiseScale;
                var dz = (z + offset2.y) * noiseScale;

                var n = noise.snoise(new float2(dx, dz));
                var temp = baseTempuratureC + Mathf.RoundToInt(n * baseTempuratureC);

                print($"Temperature: {temp}");
                temperature[x, z] = temp;
            }

            //Humidity
            for(int z = 0; z < mapLenght ; z++)
            {
                var dx = (x + offset3.x) * noiseScale;
                var dz = (z + offset3.y) * noiseScale;

                var n = noise.snoise(new float2(dx, dz));
                var humid = baseHumidity + Mathf.Abs(Mathf.RoundToInt(n * (baseHumidity * 3)));

                print($"Humidity: {humid}");
                temperature[x, z] = humid;
            }
        }
    }

    void DrawTiles()
    {
        //Inbetween biome generation doesn't work and only generates the last tile in the if ladder
        //dunno why it doesn't work lol
        for(int x = 0; x < mapWidth ; x++)
        {
            for(int z = 0; z < mapLenght ; z++)
            {
                if(landMass[x, z])
                {
                    if(temperature[x, z] > temperatureLimitC)
                    {
                        if(humididty[x, z] >= humidityLimit)
                        {
                            tilemap.SetTile(new Vector3Int(x, z, 0), jungleTile);
                        }
                        else if(humididty[x, z] > humidityLimit && humididty[x, z] < humidityMiddle )
                        {
                            tilemap.SetTile(new Vector3Int(x, z, 0), savannaTile);
                        }
                        else
                        {
                            tilemap.SetTile(new Vector3Int(x, z, 0), desertTile);
                        }
                    }
                    else if(temperature[x, z] > temperatureMiddleC && temperature[x, z] < temperatureLimitC - 1)
                    {
                        if(humididty[x, z] <= humidityLimit)
                        {
                            tilemap.SetTile(new Vector3Int(x, z, 0), wetForestTile);
                        }
                        else if(humididty[x, z] > humidityLimit && humididty[x, z] < humidityMiddle )
                        {
                            tilemap.SetTile(new Vector3Int(x, z, 0), forestTile);
                        }
                        else
                        {
                            tilemap.SetTile(new Vector3Int(x, z, 0), stepeTile);
                        }
                    }
                }
                else
                {
                    tilemap.SetTile(new Vector3Int(x, z, 0), waterTile);
                }
            }
        }
    }
}
