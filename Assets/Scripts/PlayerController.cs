using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour
{
    // Rigidbody of the player.
    private Rigidbody rb;

    // Variable to keep track of collected "PickUp" objects.
    private int count;

    // Movement along X and Y axes.
    private float movementX;
    private float movementY;

    // Speed at which the player moves.
    public float speed = 0;

    // Сила стрибка
    public float jumpForce = 5.0f;

    // Перевірка, чи гравець на землі
    private bool isGrounded;

    // Множник швидкості при прискоренні
    public float sprintMultiplier = 1.5f;

    // Перевірка чи затиснутий Shift
    private bool isSprinting;

    // UI text component to display count of "PickUp" objects collected.
    public TextMeshProUGUI countText;

    // Змінна для зберігання префабу ефекту
    public GameObject pickupParticlePrefab;

    // Змінна для звукового файлу
    public AudioClip pickupSound;

    // Посилання на компонент AudioSource
    private AudioSource audioSource;

    [Header("Game Over UI")]
    public GameObject winPanel;
    public GameObject losePanel;
    public TextMeshProUGUI winCountText;
    public TextMeshProUGUI winTimeText;
    public TextMeshProUGUI loseCountText;
    public TextMeshProUGUI loseTimeText;

    private float timer; 
    private bool isGameFinished = false; 
    public int totalPickups = 10;

    [Header("Audio & Effects (Win/Lose)")]
    public AudioSource bgmSource; 
    public AudioClip winSound;    
    public AudioClip loseSound;   


    [Header("Player Visuals")]
    public Mesh sphereMesh;
    public Mesh cylinderMesh;
    public Mesh capsuleMesh;

    // Start is called before the first frame update.
    void Start()
    {
        // Get and store the Rigidbody component attached to the player.
        rb = GetComponent<Rigidbody>();

        rb.sleepThreshold = 0f;

        audioSource = GetComponent<AudioSource>();

        // Initialize count to zero.
        count = 0;

        // Update the count display.
        SetCountText();

        speed = PlayerPrefs.GetFloat("PlayerSpeed", 10f);

        isGrounded = true;

        CapsuleCollider capCollider = GetComponent<CapsuleCollider>();

        Vector3 currentPos = transform.position;

        int colorIndex = PlayerPrefs.GetInt("PlayerColor", 2);
        MeshRenderer renderer = GetComponent<MeshRenderer>();

        if (colorIndex == 0) renderer.material.color = Color.red;
        else if (colorIndex == 1) renderer.material.color = Color.green;
        else if (colorIndex == 2) renderer.material.color = Color.blue;

        int shapeIndex = PlayerPrefs.GetInt("PlayerShape", 0);
        MeshFilter filter = GetComponent<MeshFilter>();

        if (shapeIndex == 0)
        {
            filter.mesh = sphereMesh;
            rb.constraints = RigidbodyConstraints.None;
            if (capCollider != null) capCollider.height = 1f;

            currentPos.y = 0.5f;
        }
        else if (shapeIndex == 1)
        {
            filter.mesh = cylinderMesh;
            rb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
            if (capCollider != null) capCollider.height = 2f;

            currentPos.y = 1.1f;
        }
        else if (shapeIndex == 2)
        {
            filter.mesh = capsuleMesh;
            rb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;

            if (capCollider != null) capCollider.height = 2f;

            currentPos.y = 1.0f;
        }
    }

    // This function is called when a move input is detected.
    void OnMove(InputValue movementValue)
    {
        // Convert the input value into a Vector2 for movement.
        Vector2 movementVector = movementValue.Get<Vector2>();

        // Store the X and Y components of the movement.
        movementX = movementVector.x;
        movementY = movementVector.y;
    }

    // Метод для обробки стрибка при натисканні пробілу
    void OnJump(InputValue value)
    {
        if (value.isPressed && isGrounded)
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            isGrounded = false;
        }
    }

    // Метод для обробки прискорення
    void OnSprint(InputValue value)
    {
        isSprinting = value.isPressed;
    }

    // FixedUpdate is called once per fixed frame-rate frame.
    void FixedUpdate()
    {
        // Create a 3D movement vector using the X and Y inputs.
        Vector3 movement = new Vector3(movementX, 0.0f, movementY);

        float currentSpeed = speed;

        if (isSprinting)
        {
            currentSpeed = speed * sprintMultiplier;
        }

        if (isGrounded)
        {
            rb.AddForce(movement * currentSpeed);
        }
        else
        {
            rb.AddForce(movement * (currentSpeed * 0.1f));
        }
    }

    
    void Update()
    {
        if (!isGameFinished)
        {
            timer += Time.deltaTime;
        }
    }


    void OnTriggerEnter(Collider other)
    {
        // Check if the object the player collided with has the "PickUp" tag.
        if (other.gameObject.CompareTag("PickUp"))
        {
            Instantiate(pickupParticlePrefab, other.transform.position, Quaternion.identity);

            audioSource.PlayOneShot(pickupSound);

            // Deactivate the collided object (making it disappear).
            other.gameObject.SetActive(false);

            // Increment the count of "PickUp" objects collected.
            count = count + 1;

            // Update the count display.
            SetCountText();

            // Перевірка перемоги
            if (count >= totalPickups)
            {
                GameOver(true);
            }
        }

        // Перевірка зіткнення з ворогом
        if (other.gameObject.CompareTag("Enemy") && !isGameFinished)
        {
            GameOver(false);
        }
    }

    // Function to update the displayed count of "PickUp" objects collected.
    void SetCountText()
    {
        // Update the count text with the current count.
        countText.text = "Count: " + count.ToString();
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            GameOver(false);
        }

        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
        }

    }

    void GameOver(bool won)
    {
        isGameFinished = true;

        if (bgmSource != null)
        {
            bgmSource.Stop();
        }

        if (won)
        {
            // ПЕРЕМОГА
            audioSource.PlayOneShot(winSound);

            GameObject enemy = GameObject.FindGameObjectWithTag("Enemy");
            if (enemy != null)
            {
                enemy.SetActive(false);
            }

            winPanel.SetActive(true);
            winCountText.text = "PickUps: " + count.ToString() + " / " + totalPickups;
            winTimeText.text = "Time: " + timer.ToString("F2") + "s";
        }
        else
        {
            // ПОРАЗКА
            audioSource.PlayOneShot(loseSound);

            GetComponent<MeshRenderer>().enabled = false;

            losePanel.SetActive(true);
            loseCountText.text = "PickUps: " + count.ToString() + " / " + totalPickups;
            loseTimeText.text = "Time: " + timer.ToString("F2") + "s";
        }

        // Зупиняємо час у грі
        Time.timeScale = 0f;
    }

    public void ReturnToMenu()
    {
        Time.timeScale = 1f;
        MenuManager.openLevelsMenu = true;
        SceneManager.LoadScene("MainMenu");
    }
}