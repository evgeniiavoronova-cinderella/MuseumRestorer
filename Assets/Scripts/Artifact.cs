using UnityEngine;

public enum ArtifactType
{
    Empty,
    Authentic,
    Fake
}

public sealed class Artifact : MonoBehaviour
{
    [SerializeField] private ArtifactType type;

    public ArtifactType Type => type;

    public void SetType(ArtifactType value)
    {
        type = value;
    }
}
