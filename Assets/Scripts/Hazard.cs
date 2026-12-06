using UnityEngine;

public sealed class Hazard : MonoBehaviour
{
    [SerializeField, Min(1)] private int penalty = 1;

    public int Penalty => penalty;
}
