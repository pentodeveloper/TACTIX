using UnityEngine;

public sealed class TACTIXDrone : MonoBehaviour
{
    private Vector3 origin;
    private float phase;
    private float elapsed;

    private void Start()
    {
        origin=transform.position;
        phase=Random.value*Mathf.PI*2f;
    }

    private void Update()
    {
        elapsed+=Time.deltaTime;
        transform.position=origin+Vector3.up*(Mathf.Sin(elapsed*1.7f+phase)*.45f);
        transform.Rotate(Vector3.up,42f*Time.deltaTime,Space.World);
    }
}
