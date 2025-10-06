using UnityEngine;

public class MazeGenerator : MonoBehaviour
{
    public GameObject wallPrefab;
    public Transform ground2;

    // Ajusta estos valores según el tamaño real de tu plataforma
    public int segmentsPerSide = 10; // Cuántos muros por lado
    public float wallHeight = 0.4f;
    public float wallThickness = 0.06f;

    public void GenerateBorder()
    {
        if (ground2 == null || wallPrefab == null)
        {
            Debug.LogError("Asigna ground2 y wallPrefab en el inspector.");
            return;
        }

        // Obtén el tamaño real de la plataforma
        float width = ground2.localScale.x;
        float length = ground2.localScale.z;
        Vector3 center = ground2.position;

        float segmentWidth = width / segmentsPerSide;
        float segmentLength = length / segmentsPerSide;

        float y = center.y + wallHeight / 2f;

        // Lado inferior y superior
        for (int i = 0; i < segmentsPerSide; i++)
        {
            float x = center.x - width / 2f + segmentWidth / 2f + i * segmentWidth;
            // Inferior
            Vector3 posBottom = new Vector3(x, y, center.z - length / 2f - wallThickness / 2f);
            CreateWall(posBottom, new Vector3(segmentWidth, wallHeight, wallThickness), Quaternion.identity);
            // Superior
            Vector3 posTop = new Vector3(x, y, center.z + length / 2f + wallThickness / 2f);
            CreateWall(posTop, new Vector3(segmentWidth, wallHeight, wallThickness), Quaternion.identity);
        }

        // Lado izquierdo y derecho
        for (int i = 0; i < segmentsPerSide; i++)
        {
            float z = center.z - length / 2f + segmentLength / 2f + i * segmentLength;
            // Izquierda
            Vector3 posLeft = new Vector3(center.x - width / 2f - wallThickness / 2f, y, z);
            CreateWall(posLeft, new Vector3(wallThickness, wallHeight, segmentLength), Quaternion.identity);
            // Derecha
            Vector3 posRight = new Vector3(center.x + width / 2f + wallThickness / 2f, y, z);
            CreateWall(posRight, new Vector3(wallThickness, wallHeight, segmentLength), Quaternion.identity);
        }
    }

    private void CreateWall(Vector3 pos, Vector3 scale, Quaternion rot)
    {
        GameObject w = Instantiate(wallPrefab, pos, rot, transform);
        w.transform.localScale = scale;
        if (w.GetComponent<Collider>() == null) w.AddComponent<BoxCollider>();
    }
}
