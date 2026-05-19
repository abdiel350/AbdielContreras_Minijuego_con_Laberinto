using System.Collections.Generic;
using UnityEngine;

public class MazeGenerator : MonoBehaviour
{
    [Header("Prefabs del Laberinto")]
    public GameObject wallPrefab;
    public GameObject floorPrefab;
    public GameObject holePrefab;
    public GameObject goalPrefab;
    public GameObject[] collectibles;

    [HideInInspector] public int width, height;

    private int[,] maze;

    // =========================================
    // 1. GENERACIÓN DEL LABERINTO
    // =========================================
    public void GenerateMaze(int w, int h)
    {
        width = w;
        height = h;

        maze = new int[width, height];

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                maze[x, y] = 0;
            }
        }

        List<Vector2Int> frontiers = new List<Vector2Int>();

        Vector2Int start = new Vector2Int(1, 1);

        maze[start.x, start.y] = 1;

        AddFrontiers(start, frontiers);

        while (frontiers.Count > 0)
        {
            int randIdx = Random.Range(0, frontiers.Count);

            Vector2Int f = frontiers[randIdx];

            frontiers.RemoveAt(randIdx);

            List<Vector2Int> neighbors = GetNeighbors(f);

            if (neighbors.Count > 0)
            {
                Vector2Int n = neighbors[Random.Range(0, neighbors.Count)];

                maze[f.x, f.y] = 1;

                maze[(f.x + n.x) / 2, (f.y + n.y) / 2] = 1;

                AddFrontiers(f, frontiers);
            }
        }
    }

    // =========================================
    // 2. ELEMENTOS ESPECIALES
    // =========================================
    public void PlaceSpecialElements(int level)
    {
        int goalX = width - 2;
        int goalY = height - 2;

        if (goalX <= 2 || goalY <= 2)
        {
            goalX = width - 1;
            goalY = height - 1;
        }

        maze[goalX, goalY] = 4;

        float holeChance = 0.05f + (level * 0.02f);
        float coinChance = 0.12f;

        int safeDistance = (level == 1) ? 4 : 6;

        // AGUJEROS
        for (int x = 1; x < width - 1; x++)
        {
            for (int y = 1; y < height - 1; y++)
            {
                if (maze[x, y] == 1 && (x + y > safeDistance))
                {
                    if (ContarCaminosVecinos(x, y) >= 3 && Random.value < holeChance)
                    {
                        maze[x, y] = 2;

                        if (!EsPosibleGanar())
                        {
                            maze[x, y] = 1;
                        }
                    }
                }
            }
        }

        // MONEDAS
        for (int x = 1; x < width - 1; x++)
        {
            for (int y = 1; y < height - 1; y++)
            {
                if (maze[x, y] == 1 && (x + y > safeDistance))
                {
                    if (!HayHoyoCerca(x, y) && Random.value < coinChance)
                    {
                        maze[x, y] = 3;
                    }
                }
            }
        }
    }

    // =========================================
    // 3. DIBUJAR LABERINTO
    // =========================================
    public void DrawMaze()
    {
        // BUSCAR CONTENEDOR
        Transform container = GameObject.Find("MazeContainer").transform;

        // LIMPIAR OBJETOS ANTERIORES
        foreach (Transform child in container)
        {
            Destroy(child.gameObject);
        }

        int contadorEsferas = 0;

        // CREAR LABERINTO
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                float posX = x - width / 2f;
                float posZ = y - height / 2f;

                bool esInicio = (x == 1 && y == 1);

                // =========================================
                // SUELO
                // =========================================
                if (maze[x, y] != 2 || esInicio)
                {
                    GameObject f = Instantiate(
                        floorPrefab,
                        new Vector3(posX, -0.5f, posZ),
                        Quaternion.identity,
                        container
                    );

                    // SOLAPE VISUAL
                    f.transform.localScale = new Vector3(1.1f, 1f, 1.1f);
                }

                // =========================================
                // MUROS
                // =========================================
                if (maze[x, y] == 0)
                {
                    Instantiate(
                        wallPrefab,
                        new Vector3(posX, 1f, posZ),
                        Quaternion.identity,
                        container
                    );
                }

                // =========================================
                // AGUJEROS
                // =========================================
                if (maze[x, y] == 2 && !esInicio)
                {
                    Instantiate(
                        holePrefab,
                        new Vector3(posX, -0.4f, posZ),
                        Quaternion.identity,
                        container
                    );
                }

                // =========================================
                // COLECCIONABLES
                // =========================================
                if (maze[x, y] == 3)
                {
                    Instantiate(
                        collectibles[Random.Range(0, collectibles.Length)],
                        new Vector3(posX, 0.5f, posZ),
                        Quaternion.identity,
                        container
                    );

                    contadorEsferas++;
                }

                // =========================================
                // META
                // =========================================
                if (maze[x, y] == 4)
                {
                    Instantiate(
                        goalPrefab,
                        new Vector3(posX, 0.5f, posZ),
                        Quaternion.identity,
                        container
                    );
                }
            }
        }

            // =========================================
        // ACTUALIZANDO GAME MANAGER
        // =========================================
        if (GameManager.instance != null)
        {
            GameManager.instance.SetTotalCoins(contadorEsferas);
        }
    }

    // =========================================
    // VERIFICAR SI EXISTE CAMINO A LA META
    // =========================================
    bool EsPosibleGanar()
    {
        Vector2Int inicio = new Vector2Int(1, 1);
        Vector2Int meta = new Vector2Int(width - 2, height - 2);

        Queue<Vector2Int> cola = new Queue<Vector2Int>();

        cola.Enqueue(inicio);

        bool[,] visitado = new bool[width, height];

        visitado[inicio.x, inicio.y] = true;

        while (cola.Count > 0)
        {
            Vector2Int actual = cola.Dequeue();

            if (actual == meta)
            {
                return true;
            }

            Vector2Int[] direcciones =
            {
                Vector2Int.up,
                Vector2Int.down,
                Vector2Int.left,
                Vector2Int.right
            };

            foreach (var dir in direcciones)
            {
                Vector2Int vecino = actual + dir;

                if (vecino.x >= 0 && vecino.x < width && vecino.y >= 0 && vecino.y < height)
                {
                    if (!visitado[vecino.x, vecino.y] && maze[vecino.x, vecino.y] != 0 && maze[vecino.x, vecino.y] != 2)
                    {
                        visitado[vecino.x, vecino.y] = true;

                        cola.Enqueue(vecino);
                    }
                }
            }
        }

        return false;
    }

    // =========================================
    // CONTAR CAMINOS
    // =========================================
    int ContarCaminosVecinos(int x, int y)
    {
        int caminos = 0;

        if (x > 0 && maze[x - 1, y] != 0) caminos++;
        if (x < width - 1 && maze[x + 1, y] != 0) caminos++;
        if (y > 0 && maze[x, y - 1] != 0) caminos++;
        if (y < height - 1 && maze[x, y + 1] != 0) caminos++;

        return caminos;
    }

    // =========================================
    // REVISAR HOYOS CERCANOS
    // =========================================
    bool HayHoyoCerca(int x, int y)
    {
        if (x > 0 && maze[x - 1, y] == 2) return true;
        if (x < width - 1 && maze[x + 1, y] == 2) return true;
        if (y > 0 && maze[x, y - 1] == 2) return true;
        if (y < height - 1 && maze[x, y + 1] == 2) return true;

        return false;
    }

    // =========================================
    // FRONTIERS
    // =========================================
    void AddFrontiers(Vector2Int p, List<Vector2Int> f)
    {
        if (p.x >= 3 && maze[p.x - 2, p.y] == 0)
            f.Add(new Vector2Int(p.x - 2, p.y));

        if (p.y >= 3 && maze[p.x, p.y - 2] == 0)
            f.Add(new Vector2Int(p.x, p.y - 2));

        if (p.x < width - 3 && maze[p.x + 2, p.y] == 0)
            f.Add(new Vector2Int(p.x + 2, p.y));

        if (p.y < height - 3 && maze[p.x, p.y + 2] == 0)
            f.Add(new Vector2Int(p.x, p.y + 2));
    }

    // =========================================
    // NEIGHBORS
    // =========================================
    List<Vector2Int> GetNeighbors(Vector2Int p)
    {
        List<Vector2Int> n = new List<Vector2Int>();

        if (p.x >= 3 && maze[p.x - 2, p.y] == 1)
            n.Add(new Vector2Int(p.x - 2, p.y));

        if (p.y >= 3 && maze[p.x, p.y - 2] == 1)
            n.Add(new Vector2Int(p.x, p.y - 2));

        if (p.x < width - 3 && maze[p.x + 2, p.y] == 1)
            n.Add(new Vector2Int(p.x + 2, p.y));

        if (p.y < height - 3 && maze[p.x, p.y + 2] == 1)
            n.Add(new Vector2Int(p.x, p.y + 2));

        return n;
    }
}