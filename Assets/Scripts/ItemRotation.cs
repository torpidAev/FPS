using UnityEngine;

public class ObjectRotator : MonoBehaviour
{
    public Vector3 rotationSpeed = new Vector3(0f, 50f, 0f);

    public bool useWorldSpace = false;

    void Update()
    {
        Space space = useWorldSpace ? Space.World : Space.Self;
        transform.Rotate(rotationSpeed * Time.deltaTime, space);
    }
}
