using UnityEngine;

public sealed class BoardController : MonoBehaviour
{
    [SerializeField, Min(1)] private int columns = 8;
    [SerializeField, Min(1)] private int rows = 6;

    public bool IsAdjacent(int from, int to)
    {
        if (from < 0 || from >= columns * rows || to < 0 || to >= columns * rows)
            return false;

        int rowDistance = Mathf.Abs(to / columns - from / columns);
        int columnDistance = Mathf.Abs(to % columns - from % columns);

        return rowDistance <= 1 && columnDistance <= 1 &&
               (rowDistance != 0 || columnDistance != 0);
    }

    public bool IsValidMove(int from, int to)
    {
        if (to < 0 || to >= columns * rows)
            return false;

        if (Mathf.Abs(to % columns - from % columns) > 1)
            return false;

        return true;
    }
}
