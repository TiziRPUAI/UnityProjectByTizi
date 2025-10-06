using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using UnityEngine.SceneManagement; // Asegúrate de tener esto para cargar escenas

public class PlayerController : MonoBehaviour
{
    public TMP_Text countText;
    public TMP_Text WinText;

    public float speed = 10.0f;
    private Rigidbody rb;
    private int count;

    private float movementX;
    private float movementY;

    public GameObject ground2;
    public GameObject ExtraWalls; // Cambia esto a GameObject
    public MazeGenerator mazeGenerator;

    void Start()
    {
        count = 0;
        SetCountText();
        rb = GetComponent<Rigidbody>();
        WinText.gameObject.SetActive(false);
    }

    void OnMove(InputValue movementvalue)
    {
        Vector2 movementvector = movementvalue.Get<Vector2>();
        movementX = movementvector.x;
        movementY = movementvector.y;
    }
 
    void FixedUpdate()
    {
        Vector3 movement = new Vector3(movementX, 0.0f, movementY);
        rb.AddForce(movement * speed);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("PickUp"))
        {
            other.gameObject.SetActive(false);
            count++;
            SetCountText();

            if (other.gameObject.name == "PickUp (9)")
            {
                if (ground2 != null) ground2.SetActive(true);
                if (ExtraWalls != null) ExtraWalls.SetActive(true);
            }
        }
    }

    void SetCountText()
    {
        countText.text = "Count: " + count.ToString();
        if (count >= 12)
        {
            WinText.gameObject.SetActive(true);
        }
    }

    void Update()
    {
        // Reinicia si el jugador cae por debajo de Y = -5
        if (transform.position.y < -5f)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }
}

