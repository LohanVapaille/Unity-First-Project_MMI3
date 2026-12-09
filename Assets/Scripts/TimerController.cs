using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class TimerController : MonoBehaviour
{
    [Header("Timer")]
    [SerializeField] private float startingTime = 60f;   // temps de départ en secondes

    [Header("UI")]
    [SerializeField] private TextMeshProUGUI timerText;  // référence au texte TMP

    private float currentTime;
    private bool isPaused = false;

    void Start()
    {
        currentTime = startingTime;
        UpdateTimerText();
    }

    // Update is called once per frame
    void Update()
    {
        // Touche P pour pause / reprise (nouvel Input System)
        if (Keyboard.current != null && Keyboard.current.pKey.wasPressedThisFrame)
        {
            TogglePause();
        }

        if (isPaused || currentTime <= 0f) return;

        // Décrémente le temps
        currentTime -= Time.deltaTime;

        if (currentTime <= 0f)
        {
            currentTime = 0f;
            Debug.Log("Temps écoulé !");
        }

        // Affiche le temps dans le TextMeshProUGUI
        UpdateTimerText();
    }

    private void UpdateTimerText()
    {
        int minutes = Mathf.FloorToInt(currentTime / 60f);
        int seconds = Mathf.FloorToInt(currentTime % 60f);
        timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
    }

    // Met en pause / reprend le timer (utilisable depuis un bouton UI)
    public void TogglePause()
    {
        isPaused = !isPaused;
    }

    public void Pause()  { isPaused = true; }
    public void Resume() { isPaused = false; }
}