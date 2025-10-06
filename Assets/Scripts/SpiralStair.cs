using UnityEngine;

public class SpiralStair : MonoBehaviour
{
    public GameObject stepPrefab;
    public int steps = 30;
    public float radius = 3f;
    public float height = 5f;
    public float anglePerStep = 15f;
    public Vector3 offset = new Vector3(6, 0, 6); 

    void Start()
    {
        for (int i = 0; i < steps; i++)
        {
            float angle = i * anglePerStep * Mathf.Deg2Rad;
            float y = (i / (float)steps) * height;

            Vector3 pos = new Vector3(Mathf.Cos(angle) * radius, y, Mathf.Sin(angle) * radius);
            pos += offset; 

            GameObject step = Instantiate(stepPrefab, pos, Quaternion.identity, transform);
            step.transform.rotation = Quaternion.Euler(0, -i * anglePerStep, 0);
        }
    }
}

