using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using System.Collections;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    [Header("Referencias")]
    public MazeGenerator mazeGen;
    public GameObject ball;
    public Transform mazeContainer;

    [Header("UI")]
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI livesText;
    public TextMeshProUGUI levelText; 
    public TextMeshProUGUI MensajeFaltaEsfera;
    public GameObject gameOverPanel;
    public GameObject winPanel;

    [Header("Estado")]
    public int score = 0;
    public int lives = 3;
    public int currentLevel = 1;
    public int coinsRemaining = 0;
    public bool canDie = false;

    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip coinSound;
    public AudioClip deathSound;
    public AudioClip winSound;
    public AudioClip sonidoVictoria;

    void Awake()
    {
        if (instance == null) instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        if (gameOverPanel) gameOverPanel.SetActive(false);
        if (winPanel) winPanel.SetActive(false);

        StartLevel();
    }

    public void StartLevel()
    {
        Time.timeScale = 1f;
        canDie = false;
        StopAllCoroutines();

        if (gameOverPanel) gameOverPanel.SetActive(false);

        // LIMPIAR LABERINTO
        foreach (Transform child in mazeContainer)
            Destroy(child.gameObject);

        int size = 5 + (currentLevel * 2);

        mazeGen.GenerateMaze(size, size);
        mazeGen.PlaceSpecialElements(currentLevel);
        mazeGen.DrawMaze();

        // RESET TABLERO
        mazeContainer.rotation = Quaternion.identity;
        mazeContainer.position = Vector3.zero;

        // RESET PELOTA
        Rigidbody rb = ball.GetComponent<Rigidbody>();

        float startPos = -size / 2f + 1.2f;
        ball.transform.position = new Vector3(startPos, 0.4f, startPos);
        ball.transform.rotation = Quaternion.identity;

        if (rb != null)
        {
            rb.velocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;

            rb.Sleep();
            rb.WakeUp();
        }

        UpdateUI();

        StartCoroutine(EnableDeathAfterDelay());
    }

    IEnumerator EnableDeathAfterDelay()
    {
        yield return new WaitForSeconds(0.5f);
        canDie = true;
    }

    // ---------------- GAME LOGIC ----------------

    public void AddScore(int points)
    {
        score += points;
        coinsRemaining--;
        UpdateUI();
        PlaySound(coinSound);
    }

    public void LoseLife()
    {
        if (!canDie) return;

        lives--;

        PlaySound(deathSound);

        if (lives <= 0)
        {
            lives = 0;
            GameOver();
        }
        else
        {
            StartLevel();
        }

        UpdateUI();
    }

    public void NextLevel()
    {
          Debug.Log("Saliendo del nivel: " + currentLevel);
        if (currentLevel < 5)
        {
            currentLevel++;
            StartLevel();
        }
        else
        {
             Debug.Log("¡ENTRANDO EN LÓGICA DE VICTORIA!");
            WinGame();
        }
    }

    public void SetTotalCoins(int amount)
    {
        coinsRemaining = amount;
        UpdateUI();
    }

    void UpdateUI()
    {
        if (scoreText) scoreText.text = "Puntos: " + score;
        if (livesText) livesText.text = "Vidas: " + lives;
        if (levelText != null) levelText.text = "Nivel: " + currentLevel;

        if (MensajeFaltaEsfera)
        {
            if (coinsRemaining > 0)
                MensajeFaltaEsfera.text = "Faltan: " + coinsRemaining;
            else
                MensajeFaltaEsfera.text = "¡META ABIERTA!";
        }
    }

    void GameOver()
    {
        canDie = false;
        if (gameOverPanel) gameOverPanel.SetActive(true);
        Time.timeScale = 0;
    }

void WinGame() {
    canDie = false;
    // 1. Sonido 
    if (sonidoVictoria != null) {
        AudioSource.PlayClipAtPoint(sonidoVictoria, Camera.main.transform.position);
    }

    // 2. Activar Panel
    if (winPanel != null) {
        winPanel.SetActive(true);
        // Traer al frente
        winPanel.transform.SetAsLastSibling(); 
    }

    // 3. Pausar 
    Time.timeScale = 0; 
}

IEnumerator WinDelay()
{
    yield return new WaitForSecondsRealtime(1.2f);
    Time.timeScale = 0;
}


    void PlaySound(AudioClip clip)
    {
        if (audioSource && clip)
            audioSource.PlayOneShot(clip);
    }

   public void RestartGame() {
    Debug.Log("Reiniciando juego completo...");
    
    // 1.  Devolviendo el tiempo a la normalidad
    Time.timeScale = 1f; 
    
    // 2. RESETEAR VARIABLES (Para volver al Nivel 1)
    currentLevel = 1;
    score = 0;
    lives = 3;

    // 3. DESACTIVAR PANELES 
    if (winPanel != null) winPanel.SetActive(false);
    if (gameOverPanel != null) gameOverPanel.SetActive(false);
    
    // 3. Recargar la escena actual
    SceneManager.LoadScene(SceneManager.GetActiveScene().name);
}
}