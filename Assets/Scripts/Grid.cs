using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Grid : MonoBehaviour
{
    public LayerMask unwalkableMask;
    public Vector2 gridWorldSize;
    public float nodeRadius;
    Node[,] grid;

    float nodeDiameter;
    int gridSizeX, gridSizeY;

    private void Start()
    {
        nodeDiameter = nodeRadius * 2;
        gridSizeX = Mathf.RoundToInt(gridWorldSize.x/nodeDiameter);
        gridSizeY = Mathf.RoundToInt(gridWorldSize.y/nodeDiameter);
        CreateGrid();
    }

    void CreateGrid()
    {
        grid = new Node[gridSizeX, gridSizeY];
        Vector3 worldBottomLeft = transform.position - Vector3.right * gridWorldSize.x / 2 - Vector3.forward * gridWorldSize.y / 2;

        for (int x = 0; x < gridSizeX; x++) {
            for (int y = 0; y < gridSizeY; y++) { 
                Vector3 worldPoint = worldBottomLeft + Vector3.right * (x * nodeDiameter + nodeRadius) + Vector3.forward * (y * nodeDiameter + nodeRadius);
                bool walkable = !(Physics.CheckSphere(worldPoint, nodeRadius, unwalkableMask));
                grid[x, y] = new Node(walkable, worldPoint, x, y);
            }
        }
    }

    public List<Node> GetNeighbours(Node node)
    {
        List<Node> neighbours = new List<Node>();

        for (int x = -1; x <= 1; x++) 
        {
            for (int y = -1; y <= 1; y++)
            {
                if(x == 0 && y == 0)
                    continue;

                int checkX = node.gridX + x;
                int checkY = node.gridY + y;

                if (checkX >= 0 && checkX < gridSizeX && checkY >= 0 && checkY < gridSizeY) 
                {
                    neighbours.Add(grid[checkX, checkY]);
                }
            }
        }
        return neighbours;
    }
    
    public Node NodeFromWorldPoint(Vector3 worldPosition)
    {
        float percentX = (worldPosition.x + gridWorldSize.x/2) / gridWorldSize.x;
        float percentY = (worldPosition.z + gridWorldSize.y/2) / gridWorldSize.y;
        percentX = Mathf.Clamp01(percentX);
        percentY = Mathf.Clamp01(percentY);

        int x = Mathf.RoundToInt((gridSizeX - 1) * percentX);
        int y =Mathf.RoundToInt((gridSizeY - 1) * percentY);

        return grid[x, y];
    }

    public GameObject cube;
    public GameObject gridContainer;
    private List<GameObject> cubes = new();

    public GameObject text;
    public GameObject textContainer;
    private List<GameObject> texts = new();

    public void DrawGrid()
    {
        foreach (Node n in grid)
        {
            GameObject c;
            c = Instantiate(cube, n.worldPosition, transform.rotation, gridContainer.transform);
            cubes.Add(c);

            c.GetComponent<Renderer>().material.color = (n.walkable ? Color.white : Color.black);

            if (pathOpen != null)
                if (pathOpen.Contains(n))
                    c.GetComponent<Renderer>().material.color = Color.red;

            if (pathClosed != null)
                if (pathClosed.Contains(n))
                    c.GetComponent<Renderer>().material.color = Color.yellow;

            if (path != null)
                if (path.Contains(n))
                    c.GetComponent<Renderer>().material.color = Color.blue;

            GameObject t;
            t = Instantiate(text, n.worldPosition + Vector3.up / 2, text.transform.rotation, textContainer.transform);
            texts.Add(t);
        }
    }

    public void UpdateGrid()
    {
        int i = 0;
        foreach (Node n in grid)
        {
            cubes[i].GetComponent<Renderer>().material.color = (n.walkable ? Color.white : Color.black);

            if (pathOpen != null)
            {
                if (pathOpen.Contains(n))
                    cubes[i].GetComponent<Renderer>().material.color = Color.magenta;
            }
            if (pathClosed != null)
            {
                if (pathClosed.Contains(n))
                    cubes[i].GetComponent<Renderer>().material.color = Color.yellow;
            }
            if (path != null)
            {
                if (path.Contains(n))
                    cubes[i].GetComponent<Renderer>().material.color = Color.blue;
            }

            texts[i].GetComponent<TextMeshProUGUI>().text = "<size=60%>G: " + n.gCost + " H: " + n.hCost + "\n <size=100%>F: " + n.fCost;

            i++;
        }
    }

    public List<Node> path;
    public List<Node> pathOpen;
    public HashSet<Node> pathClosed;
}
