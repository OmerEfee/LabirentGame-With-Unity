using System.Collections.Generic;
using UnityEngine;

public class MazeGenerator : MonoBehaviour
{
    [Header("Labirent Boyutlarý")]
    public int width = 16;  // Çift sayý olmasý köþelerin hesaplanmasýný kolaylaþtýrýr
    public int height = 16;
    public float cellSize = 3f; // Karakterin rahat geçmesi için hücre boyutu (3 idealdir)

    [Header("Gerekli Prefablar")]
    public GameObject wallPrefab; // Ýnce duvar prefabýn
    public GameObject floorMesh;  // Zemin (zemin)
    public GameObject finishObject; // Finish küpü

    [Header("Karakter ve Noktalar")]
    public GameObject player;
    public Transform[] spawnPoints; // Sahnede oluþturduðun 3 SpawnPoint'i buraya sürükle
    public GameObject Enemy;

    // Labirent hücre yapýsý
    private class Cell
    {
        public int x, z;
        public bool visited = false;
        // Duvarlar: 0 = Kuzey, 1 = Doðu, 2 = Güney, 3 = Batý
        public bool[] walls = { true, true, true, true };

        public Cell(int x, int z)
        {
            this.x = x;
            this.z = z;
        }
    }

    private Cell[,] grid;

    void Start()
    {
        GenerateMazeWithGuaranteedPath();
    }

    void GenerateMazeWithGuaranteedPath()
    {
        // 1. Izgarayý (Grid) oluþtur
        grid = new Cell[width, height];
        for (int x = 0; x < width; x++)
        {
            for (int z = 0; z < height; z++)
            {
                grid[x, z] = new Cell(x, z);
            }
        }

        // 2. DFS Algoritmasý ile çýkýþý olan yolu kazý
        Stack<Cell> stack = new Stack<Cell>();
        Cell current = grid[0, 0];
        current.visited = true;
        int visitedCells = 1;
        int totalCells = width * height;

        while (visitedCells < totalCells)
        {
            List<Cell> neighbors = GetUnvisitedNeighbors(current);

            if (neighbors.Count > 0)
            {
                Cell next = neighbors[Random.Range(0, neighbors.Count)];
                RemoveWallsBetween(current, next);
                stack.Push(current);
                current = next;
                current.visited = true;
                visitedCells++;
            }
            else if (stack.Count > 0)
            {
                current = stack.Pop();
            }
            else
            {
                break;
            }
        }

        // 3. Bitiþ Alanýný Temizle (Finish etrafýnda duvar olmasýn)
        // Sað üst köþedeki (width-1, height-1) hücrenin tüm iç duvarlarýný kaldýrýyoruz
        grid[width - 1, height - 1].walls[2] = false; // Güneyini aç
        grid[width - 1, height - 1].walls[3] = false; // Batýsýný aç

        // 4. Duvarlarý Sahnede Oluþtur (Spawn Et)
        DrawMaze();

        // 5. Oyuncuyu ve Noktalarý Doðru Konumlara Yerleþtir
        PositionGameElements();
    }

    void DrawMaze()
    {
        for (int x = 0; x < width; x++)
        {
            for (int z = 0; z < height; z++)
            {
                Vector3 cellPos = new Vector3(x * cellSize, 0, z * cellSize);

                // Kuzey Duvarý
                if (grid[x, z].walls[0])
                {
                    GameObject w = Instantiate(wallPrefab, cellPos + new Vector3(0, 1f, cellSize / 2f), Quaternion.Euler(0, 90, 0), transform);
                    w.transform.localScale = new Vector3(cellSize, 2f, 0.1f);
                }
                // Doðu Duvarý
                if (grid[x, z].walls[1])
                {
                    GameObject w = Instantiate(wallPrefab, cellPos + new Vector3(cellSize / 2f, 1f, 0), Quaternion.identity, transform);
                    w.transform.localScale = new Vector3(0.1f, 2f, cellSize);
                }
                // Güney Duvarý (Sadece en alt sýnýr için dýþ çerçeve)
                if (z == 0 && grid[x, z].walls[2])
                {
                    GameObject w = Instantiate(wallPrefab, cellPos + new Vector3(0, 1f, -cellSize / 2f), Quaternion.Euler(0, 90, 0), transform);
                    w.transform.localScale = new Vector3(cellSize, 2f, 0.1f);
                }
                // Batý Duvarý (Sadece en sol sýnýr için dýþ çerçeve)
                if (x == 0 && grid[x, z].walls[3])
                {
                    GameObject w = Instantiate(wallPrefab, cellPos + new Vector3(-cellSize / 2f, 1f, 0), Quaternion.identity, transform);
                    w.transform.localScale = new Vector3(0.1f, 2f, cellSize);
                }
            }


           /* // ÖRNEK: Kuzey duvarýnýn oluþturulduðu yerin hemen altýna ekle:
            if (grid[x, z].walls[0])
            {
                GameObject w = Instantiate(wallPrefab, cellPos + new Vector3(0, 1f, cellSize / 2f), Quaternion.Euler(0, 90, 0), transform);
                w.transform.localScale = new Vector3(cellSize, 2f, 0.1f);

                // KODLA STATÝK YAPMA: (Bunu tüm duvar Instantiate satýrlarýnýn altýna ekleyebilirsin)
                w.isStatic = true;
            }*/
        }

       /* // Zemini labirent boyutuna göre tam oturtalým
        if (floorMesh != null)
        {
            floorMesh.transform.position = new Vector3((width * cellSize) / 2f - (cellSize / 2f), 0, (height * cellSize) / 2f - (cellSize / 2f));
            // Küp zemin kullandýðýný varsayarak tam ölçekleme:
            floorMesh.transform.localScale = new Vector3(width * cellSize, 0.1f, height * cellSize);
        }  */
    }

    void PositionGameElements()
    {
        if (spawnPoints == null || spawnPoints.Length < 3) return;

        // 1. Baþlangýç noktalarýný köþelere yerleþtir
        spawnPoints[0].position = new Vector3(0, 0.8f, 0);
        spawnPoints[1].position = new Vector3((width - 1) * cellSize, 0.8f, 0);
        spawnPoints[2].position = new Vector3(0, 0.8f, (height - 1) * cellSize);

        // 2. Oyuncuyu rastgele doður
        int randomIndex = Random.Range(0, spawnPoints.Length);
        if (player != null)
        {
            player.transform.position = spawnPoints[randomIndex].position;
        }

        // 3. DÜÞMANI OYUNCUNUN ARKASINDA VE HAFÝF HAVADA DOÐURMA
        if (Enemy != null)
        {
            Vector3 EnemySpawnOffset = Vector3.zero;

            // Oyuncunun doðduðu yere göre düþmaný haritanýn dýþýna taþmayacak þekilde arkasýna koyuyoruz
            if (randomIndex == 0) // Sol Alt
                EnemySpawnOffset = new Vector3(-cellSize, 1.5f, -cellSize);
            else if (randomIndex == 1) // Sað Alt
                EnemySpawnOffset = new Vector3(cellSize, 1.5f, -cellSize);
            else if (randomIndex == 2) // Sol Üst
                EnemySpawnOffset = new Vector3(-cellSize, 1.5f, cellSize);

            // Düþmanýn Rigidbody'si varsa yerçekimini kapatýyoruz ki havada kalsýn
            Rigidbody EnemyRb = Enemy.GetComponent<Rigidbody>();
            if (EnemyRb != null) EnemyRb.useGravity = false;

            Enemy.transform.position = player.transform.position + EnemySpawnOffset;
        }

        // 4. En uzak köþeye Finish koyma
        if (finishObject != null)
        {
            Vector3 finishPos = Vector3.zero;
            if (randomIndex == 0) finishPos = new Vector3((width - 1) * cellSize, 0.5f, (height - 1) * cellSize);
            else if (randomIndex == 1) finishPos = new Vector3(0, 0.5f, (height - 1) * cellSize);
            else if (randomIndex == 2) finishPos = new Vector3((width - 1) * cellSize, 0.5f, 0);

            finishObject.transform.position = finishPos;
        }
    }



    /* void PositionGameElements()
    {
        if (spawnPoints == null || spawnPoints.Length < 3) return;

        // 3 adet baþlangýç noktasýný labirentin 3 farklý köþesine dinamik olarak taþýyoruz
        // Y yüksekliðini 0.5f ya da 1f yapýyoruz ki karakter yere çakýlsýn, aþaðý düþmesin!
        spawnPoints[0].position = new Vector3(0, 0.8f, 0); // Sol Alt Köþe
        spawnPoints[1].position = new Vector3((width - 1) * cellSize, 0.8f, 0); // Sað Alt Köþe
        spawnPoints[2].position = new Vector3(0, 0.8f, (height - 1) * cellSize); // Sol Üst Köþe

        // Karakteri bu 3 noktadan birinde rastgele doður
        int randomIndex = Random.Range(0, spawnPoints.Length);
        if (player != null)
        {
            player.transform.position = spawnPoints[randomIndex].position;
        }

        // Bitiþ (Finish) objesini tam karþý köleye (Sað Üst Köþe) yerleþtir
        if (finishObject != null)
        {
            // Duvara denk gelmesin diye tam hücre merkezine alýyoruz
            finishObject.transform.position = new Vector3((width - 1) * cellSize, 0.5f, (height - 1) * cellSize);
        }
    } */

    // Algoritma Yardýmcý Fonksiyonlarý
    List<Cell> GetUnvisitedNeighbors(Cell c)
    {
        List<Cell> neighbors = new List<Cell>();

        if (c.z + 1 < height && !grid[c.x, c.z + 1].visited) neighbors.Add(grid[c.x, c.z + 1]); // Kuzey
        if (c.x + 1 < width && !grid[c.x + 1, c.z].visited) neighbors.Add(grid[c.x + 1, c.z]); // Doðu
        if (c.z - 1 >= 0 && !grid[c.x, c.z - 1].visited) neighbors.Add(grid[c.x, c.z - 1]); // Güney
        if (c.x - 1 >= 0 && !grid[c.x - 1, c.z].visited) neighbors.Add(grid[c.x - 1, c.z]); // Batý

        return neighbors;
    }

    void RemoveWallsBetween(Cell a, Cell b)
    {
        if (a.x == b.x)
        {
            if (a.z < b.z) { a.walls[0] = false; b.walls[2] = false; } // b kuzeyde
            else { a.walls[2] = false; b.walls[0] = false; } // b güneyde
        }
        else if (a.z == b.z)
        {
            if (a.x < b.x) { a.walls[1] = false; b.walls[3] = false; } // b doðuda
            else { a.walls[3] = false; b.walls[1] = false; } // b batýda
        }
    }
}