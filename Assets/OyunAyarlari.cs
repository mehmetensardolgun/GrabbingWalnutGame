using UnityEngine;

[CreateAssetMenu(fileName = "YeniOyunAyarlari", menuName = "CevizKapmaca/Oyun Ayarlari")]
public class OyunAyarlari : ScriptableObject
{
    [Header("Oyun Kurallari")]
    public int toplamCevizLimiti = 20;
    public int kazanmaSkoru = 10;
    public int baslangicCani = 5;

    [Header("Karakter ve Guclendirme")]
    public float normalHiz = 6f;
    public float hizliKosmaHizi = 11f;
    public float hizSuresi = 5f;
}
