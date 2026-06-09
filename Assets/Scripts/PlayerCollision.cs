using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PlayerCollision : MonoBehaviour
{
    [Header("UI Panelleri")]
    public GameObject winPanel;
    public GameObject gameOverPanel;
    public Text timerText;

    [Header("Ses Ayarlarý")]
    public AudioSource caughtAudioSource;  // Yakalanma sesi için ilk hoparlör
    public AudioSource tensionAudioSource; // Yakýnlaþma sesi için ikinci hoparlör
    public AudioClip caughtClip;           // Assets'teki yakalanma_sesi dosyasý
    public AudioClip tensionClip;          // Assets'teki gerilim_sesi dosyasý

    private Transform enemyTransform;
    private float startTime;
    private bool isGameFinished = false;
    private bool isTensionPlaying = false;

    void Start()
    {
        startTime = Time.time;

        // Sahnede düþmaný bulup konumunu takibe alýyoruz (Mesafe ölçmek için)
        GameObject enemy = GameObject.Find("Enemy");
        if (enemy != null)
        {
            enemyTransform = enemy.transform;
        }

        // Baþlangýçta seslerin kliplerini hoparlörlere tanýmlýyoruz
        if (caughtAudioSource != null) caughtAudioSource.clip = caughtClip;
        if (tensionAudioSource != null) tensionAudioSource.clip = tensionClip;
    }

    void Update()
    {
        if (isGameFinished)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            return; // Oyun bittiyse mesafe ölçmeyi býrak
        }

        // MESAFE KONTROLÜ (20 Metreden yakýnsa gerilim müziðini baþlat)
        if (enemyTransform != null && tensionAudioSource != null)
        {
            float distance = Vector3.Distance(transform.position, enemyTransform.position);

            if (distance <= 20f)
            {
                // Eðer ses zaten çalmýyorsa baþlat
                if (!isTensionPlaying)
                {
                    tensionAudioSource.Play();
                    isTensionPlaying = true;
                }
            }
            else
            {
                // 20 metreden uzaklaþtýysa sesi durdur
                if (isTensionPlaying)
                {
                    tensionAudioSource.Stop();
                    isTensionPlaying = false;
                }
            }
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (isGameFinished) return;

        // KAZANMA DURUMU
        if (other.CompareTag("Finish"))
        {
            isGameFinished = true;
            if (tensionAudioSource != null) tensionAudioSource.Stop(); // Gerilimi sustur
            Time.timeScale = 0f;
            winPanel.SetActive(true);

            float timePassed = Time.time - startTime;
            string minutes = ((int)timePassed / 60).ToString("00");
            string seconds = (timePassed % 60).ToString("00");
            if (timerText != null) timerText.text = "Süre: " + minutes + ":" + seconds;
        }

        // KAYBETME DURUMU (DÜÞMAN YAKALADIÐI AN)
        if (other.gameObject.name == "Enemy" || other.CompareTag("Enemy"))
        {
            isGameFinished = true;

            if (tensionAudioSource != null) tensionAudioSource.Stop(); // Gerilimi sustur

            // YAKALANMA SESÝNÝ PATLAT
            if (caughtAudioSource != null)
            {
                caughtAudioSource.Play();
            }

            // Oyun donmadan önce sesin duyulabilmesi için zamaný tamamen durdurmak yerine 
            // sadece paneli açýp karakter hareketlerini deaktif etmek daha iyidir.
            // Ama senin eski düzeni bozmamak için direkt paneli açýyoruz:
            gameOverPanel.SetActive(true);
            Time.timeScale = 0f; // Zamaný donduruyoruz
        }
    }

    public void TryAgain()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}