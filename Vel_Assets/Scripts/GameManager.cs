using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using TMPro; // ✅ Importante para usar TextMeshProUGUI

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    public GameObject player;
    public GameObject meteorPrefab;
    public Vector2 spawnRangeX = new Vector2(-10f, 10f);
    public float spawnHeight = 8f;
    public float spawnInterval = 2f;

    [Header("UI")]
    public TextMeshProUGUI tiempoText;  // ⏱ Texto TMP del tiempo
    public TextMeshProUGUI nombreText;  // 👤 Texto TMP del nombre del jugador

    private bool isGameOver = false;
    private float survivalTime = 0f;
    private float spawnTimer = 0f;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        // Mostrar nombre del jugador al iniciar la partida
        if (nombreText != null)
        {
            string nombre = PlayerPrefs.GetString("PlayerName", "Jugador");
            nombreText.text = $" {nombre}";
        }
    }

    void Update()
    {
        if (!isGameOver && player != null)
        {
            // ⏱ Acumular tiempo y actualizar UI
            survivalTime += Time.deltaTime;
            if (tiempoText != null)
                tiempoText.text = $"{survivalTime:F2} s";

            // ☄️ Generar meteoritos
            spawnTimer += Time.deltaTime;
            if (spawnTimer >= spawnInterval)
            {
                SpawnMeteor();
                spawnTimer = 0f;
            }

            // 💀 Detectar caída o reinicio
            if (player.transform.position.y < -10f ||
                (Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame))
            {
                PlayerDied();
            }
        }
    }

    public void PlayerDied()
    {
        if (!isGameOver)
        {
            isGameOver = true;

            PlayerPrefs.SetFloat("SurvivalTime", survivalTime);
            PlayerPrefs.Save();

            // 🔹 Guardar datos en Firestore
            FindFirstObjectByType<Firestore>()?.AddDataToCollection();

            Invoke(nameof(LoadEndMenu), 1.5f);
        }
    }


    private void LoadEndMenu()
    {
        SceneManager.LoadScene("EndMenu");
    }

    void SpawnMeteor()
    {
        if (meteorPrefab == null) return;

        float randomX = Random.Range(spawnRangeX.x, spawnRangeX.y);
        Vector3 spawnPos = new Vector3(randomX, spawnHeight, 0f);
        GameObject meteor = Instantiate(meteorPrefab, spawnPos, Quaternion.identity);

        Destroy(meteor, 1.65f);
    }
}
