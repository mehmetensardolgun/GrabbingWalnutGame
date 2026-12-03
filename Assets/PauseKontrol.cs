using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PauseKontrol : MonoBehaviour
{
    public GameObject pausePaneli;
    private bool oyunDuraklatildiMi = false;

    void Update()
    {
        // Klavyeden ESC tuþuna basýldýðýnda menüyü açar veya kapatýr
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (oyunDuraklatildiMi)
            {
                OyunaDevamEt();
            }
            else
            {
                OyunuDuraklat();
            }
        }
    }

    public void OyunuDuraklat()
    {
        if (pausePaneli != null) pausePaneli.SetActive(true);
        Time.timeScale = 0f; // Oyundaki tüm fizik ve hareketleri dondurur
        oyunDuraklatildiMi = true;
    }

    public void OyunaDevamEt()
    {
        if (pausePaneli != null) pausePaneli.SetActive(false);
        Time.timeScale = 1f; // Oyunu normal hýzýnda devam ettirir
        oyunDuraklatildiMi = false;
    }

    public void BolumuYenidenBaslat()
    {
        Time.timeScale = 1f; // Sahne yenilenmeden önce zamaný mutlaka normale döndür
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    // Rubrik Þartý: Menüden Ses Seviyesi (Volume) Ayarý
    public void SesSeviyesiniAyarla(float yeniSeviye)
    {
        AudioListener.volume = yeniSeviye;
    }
}
