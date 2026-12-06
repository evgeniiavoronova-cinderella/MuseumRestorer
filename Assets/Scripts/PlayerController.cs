using UnityEngine;

public sealed class PlayerController : MonoBehaviour
{
    [SerializeField, Min(0)] private int currentCell;

    public int CurrentCell => currentCell;

    public void SetCell(int cellIndex)
    {
        currentCell = Mathf.Max(0, cellIndex);
    }
}
