using UnityEngine;
using System.Collections;
using TMPro;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    public int cocukCan = 5;
    public int toplananCeviz = 0;
    public int toplamAtilanCeviz = 0;
    public bool oyunBitti = false;

    public TextMeshProUGUI skorMetni;
    public TextMeshProUGUI canMetni;
    public TextMeshProUGUI atilanMetni;
    public GameObject oyunBittiPaneli;
    public TextMeshProUGUI durumMetni;

    public AudioSource fonMuzigi;
    public GameObject girisEkraniPaneli;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
    }

    void Start()
    {
        ArayuzuGuncelle();

        if (girisEkraniPaneli != null)
        {
            girisEkraniPaneli.SetActive(true);
            StartCoroutine(GirisEkraniKapatmaDongusu());
        }
    }

    IEnumerator GirisEkraniKapatmaDongusu()
    {
        yield return new WaitForSeconds(3f);

        if (girisEkraniPaneli != null)
        {
            girisEkraniPaneli.SetActive(false);
        }
    }

    public void CanAzalt()
    {
        if (oyunBitti) return;

        cocukCan--;
        ArayuzuGuncelle();

        if (cocukCan <= 0)
        {
            OyunKaybedildi("No lives left! You lost the game.");
        }
    }

    public void CevizKapti()
    {
        if (oyunBitti) return;

        toplananCeviz++;
        ArayuzuGuncelle();
        CevizKontrolEt();
    }

    public void CevizAtildi()
    {
        toplamAtilanCeviz++;
        ArayuzuGuncelle();
        if (toplamAtilanCeviz >= 20)
        {
            OyunSonuSkorHesapla();
        }
    }

    public void DusmeKontrol()
    {
        OyunKaybedildi("You fell from the terrace! You lost the game.");
    }

    void CevizKontrolEt()
    {
        if (toplananCeviz > 10)
        {
            OyunKazandi();
        }
    }

    void OyunSonuSkorHesapla()
    {
        if (oyunBitti) return;

        if (toplananCeviz > 10) OyunKazandi();
        else if (toplananCeviz == 10) OyunBerabere();
        else OyunKaybedildi("You collected fewer than 10 walnuts. You lost the game.");
    }

    void OyunKazandi()
    {
        oyunBitti = true;
        PanelAc("Congratulations!\nYou won the game!");
        Time.timeScale = 0;
    }

    void OyunBerabere()
    {
        oyunBitti = true;
        PanelAc("The game ended in a draw!\nThere is no winner.");
        Time.timeScale = 0;
    }

    public void OyunKaybedildi(string mesaj)
    {
        oyunBitti = true;
        PanelAc("GAME OVER!\n" + mesaj);
        Time.timeScale = 0;
    }

    void ArayuzuGuncelle()
    {
        if (skorMetni != null) skorMetni.text = "Grabbed Walnut: " + toplananCeviz;
        if (canMetni != null) canMetni.text = "Lives: " + cocukCan;
        if (atilanMetni != null) atilanMetni.text = "Thrown Walnut: " + toplamAtilanCeviz + " / 20";
    }

    void PanelAc(string text)
    {
        if (oyunBittiPaneli != null) oyunBittiPaneli.SetActive(true);
        if (durumMetni != null) durumMetni.text = text;

        if (fonMuzigi != null)
        {
            fonMuzigi.Stop();
        }
    }

    public void OyunuYenidenBaslat()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
