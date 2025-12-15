using UnityEngine;

public class PelaajanKierrokset : MonoBehaviour
{

    public int kaikkiCheckpointit = 3;

    // Tarkistaa, onko portit käyty läpi tällä kierroksella
    private bool[] visited;
    private int visitedCount = 0;


    public void Start()
    {
        visited = new bool[kaikkiCheckpointit];
    }

    public void MarkVisited(int index)
    {
        if (!visited[index])
        {
            visited[index] = true;
            visitedCount++;
            Debug.Log($"Olen mennyt läpi yhteensä {visitedCount} portista.");
        }
    }

    // Tarkistetaan onko kaikki checkpointit käyty
    public bool AllVisitedThisLap => visitedCount == kaikkiCheckpointit;
}
