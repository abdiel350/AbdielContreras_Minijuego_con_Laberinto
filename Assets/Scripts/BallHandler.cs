using UnityEngine;
using System.Collections; // Necesario para que funcione el StartCoroutine

public class BallHandler : MonoBehaviour {
    
    private bool isDead = false; // El "seguro" para evitar que reste vidas infinitas

    void Update() {
        // DETECTIVE: Si la pelota cae por debajo del nivel -5
        if (transform.position.y < -4f && GameManager.instance.canDie && !isDead) {
            
            // Imprime en rojo la posición exacta de la caída
            Debug.LogError("¡PELOTA CAYÓ AL VACÍO! Posición: " + transform.position);    
            
                StartCoroutine(HandleDeath());
        }
    }

    void OnTriggerEnter(Collider other) {
        // Si ya estamos muriendo, ignoramos cualquier otro contacto
        if (isDead) return;

        // Monedas
        if (other.CompareTag("Coin1")) { GameManager.instance.AddScore(10); Destroy(other.gameObject); }
        if (other.CompareTag("Coin2")) { GameManager.instance.AddScore(20); Destroy(other.gameObject); }
        if (other.CompareTag("Coin3")) { GameManager.instance.AddScore(50); Destroy(other.gameObject); }

        // Agujero (Hole)
        if (other.CompareTag("Hole")) {
            if (GameManager.instance.canDie) {
                Debug.LogWarning("¡MUERTE POR AGUJERO! Objeto detectado: " + other.gameObject.name);
                StartCoroutine(HandleDeath());
            }
        }

        // Meta (Goal)
        if (other.CompareTag("Goal")) {
            if (GameManager.instance.coinsRemaining > 0) {
                Debug.Log("Meta bloqueada: Faltan " + GameManager.instance.coinsRemaining + " esferas.");
            }
            else {
                Debug.Log("¡META ALCANZADA! Pasando de nivel...");
                GameManager.instance.NextLevel();
            }
        }
    }

    // FUNCIÓN DE MUERTE: Maneja la resta de vida y el tiempo de espera
    IEnumerator HandleDeath() {
        isDead = true; // Activamos el seguro
        
        GameManager.instance.LoseLife();
        
        // Esperamos medio segundo para que la pelota se teletransporte al inicio 
        // y la física se estabilice antes de permitir otra muerte.
        yield return new WaitForSeconds(0.5f);
        
        isDead = false; // Desactivamos el seguro
    }
}