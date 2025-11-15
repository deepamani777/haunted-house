using UnityEngine;

public class FloatFollow : MonoBehaviour
{
    public Transform player;        
    public float followSpeed = 3f;  
    public float floatAmplitude = 0.2f;
    public float floatFrequency = 2f;

    public Vector3 offset = new Vector3(0f, 1.5f, 1f); // FRONT

    private float baseY;

    void Start()
    {
        baseY = transform.position.y;
    }

    void Update()
    {
        // Follow player with offset (in front)
        Vector3 targetPos = player.position + player.forward * offset.z + new Vector3(0, offset.y, 0);
        transform.position = Vector3.Lerp(transform.position, targetPos, followSpeed * Time.deltaTime);

        // Float effect
        float floatY = Mathf.Sin(Time.time * floatFrequency) * floatAmplitude;
        transform.position = new Vector3(transform.position.x, baseY + floatY, transform.position.z);
    }
}