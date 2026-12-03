using UnityEngine;

public class KargaZekasi : MonoBehaviour
{
    public enum KargaDurumu { Devriye, Inceleme, CevizeDal, Kac }
    public KargaDurumu mevcutDurum = KargaDurumu.Devriye;

    [Header("Inspector Ayarlari")]
    public GameObject cevizPrefab;
    public float devriyeHizi = 4f;
    public float dalisHizi = 8f;
    public float ucusYuksekligi = 6f;
    public float atisAraligi = 3f;
    public float kacmaMesafesi = 3.5f;

    private Transform oyuncu;
    private Transform hedefKirikCeviz;
    private Vector3 hedefNokta;
    private float atisSayaci;
    private float incelemeSayaci;

    void Start()
    {
        GameObject cocukObjesi = GameObject.Find("cocuk");
        if (cocukObjesi != null) oyuncu = cocukObjesi.transform;

        atisSayaci = atisAraligi;
        YeniUcusNoktasiSec();
    }

    void Update()
    {
        atisSayaci -= Time.deltaTime;
        if (atisSayaci <= 0f)
        {
            CevizFirlat();
            atisSayaci = atisAraligi;
        }

        if (oyuncu != null && Vector3.Distance(transform.position, oyuncu.position) < kacmaMesafesi)
        {
            mevcutDurum = KargaDurumu.Kac;
        }
        else if (mevcutDurum == KargaDurumu.Devriye && KirikCevizVarMi())
        {
            mevcutDurum = KargaDurumu.Inceleme;
            incelemeSayaci = 1.2f;
        }

        switch (mevcutDurum)
        {
            case KargaDurumu.Devriye:
                transform.position = Vector3.MoveTowards(transform.position, hedefNokta, devriyeHizi * Time.deltaTime);
                YonDon(hedefNokta);

                if (Vector3.Distance(transform.position, hedefNokta) < 0.5f)
                {
                    YeniUcusNoktasiSec();
                }
                break;

            case KargaDurumu.Inceleme:
                if (hedefKirikCeviz == null)
                {
                    mevcutDurum = KargaDurumu.Devriye;
                    break;
                }
                Vector3 gozlemNoktasi = new Vector3(hedefKirikCeviz.position.x, ucusYuksekligi - 1.5f, hedefKirikCeviz.position.z);
                transform.position = Vector3.MoveTowards(transform.position, gozlemNoktasi, devriyeHizi * Time.deltaTime);
                YonDon(hedefKirikCeviz.position);

                incelemeSayaci -= Time.deltaTime;
                if (incelemeSayaci <= 0f)
                {
                    mevcutDurum = KargaDurumu.CevizeDal;
                }
                break;

            case KargaDurumu.CevizeDal:
                if (hedefKirikCeviz == null)
                {
                    mevcutDurum = KargaDurumu.Devriye;
                    break;
                }
                transform.position = Vector3.MoveTowards(transform.position, hedefKirikCeviz.position, dalisHizi * Time.deltaTime);
                YonDon(hedefKirikCeviz.position);

                if (Vector3.Distance(transform.position, hedefKirikCeviz.position) < 1f)
                {
                    Destroy(hedefKirikCeviz.gameObject);
                    hedefKirikCeviz = null;
                    YeniUcusNoktasiSec();
                    mevcutDurum = KargaDurumu.Devriye;
                }
                break;

            case KargaDurumu.Kac:
                Vector3 kacisNoktasi = new Vector3(transform.position.x, ucusYuksekligi + 2f, transform.position.z);
                transform.position = Vector3.MoveTowards(transform.position, kacisNoktasi, dalisHizi * Time.deltaTime);

                if (oyuncu == null || Vector3.Distance(transform.position, oyuncu.position) > kacmaMesafesi + 2.5f)
                {
                    YeniUcusNoktasiSec();
                    mevcutDurum = KargaDurumu.Devriye;
                }
                break;
        }
    }

    bool KirikCevizVarMi()
    {
        CevizDavranisi[] cevizler = FindObjectsByType<CevizDavranisi>(FindObjectsSortMode.None);
        foreach (CevizDavranisi cvz in cevizler)
        {
            if (cvz.kirildiMi)
            {
                Vector3 yon = (cvz.transform.position - transform.position).normalized;
                float mesafe = Vector3.Distance(transform.position, cvz.transform.position);
                RaycastHit hit;

                if (Physics.Raycast(transform.position, yon, out hit, mesafe + 2f))
                {
                    if (hit.transform == cvz.transform || hit.transform.gameObject.name == "teras")
                    {
                        hedefKirikCeviz = cvz.transform;
                        return true;
                    }
                }
            }
        }
        return false;
    }

    void CevizFirlat()
    {
        GameManager gm = FindFirstObjectByType<GameManager>();
        if (gm != null && !gm.oyunBitti && gm.toplamAtilanCeviz < 20 && cevizPrefab != null)
        {
            Instantiate(cevizPrefab, transform.position + Vector3.down * 0.8f, Quaternion.identity);
            gm.CevizAtildi();
        }
    }

    void YeniUcusNoktasiSec()
    {
    
         // Karga bazen alçaktan (4.5f - sağlam düşer), bazen yüksekten (7.5f - kırılır) uçar
         float rastgeleYukseklik = Random.Range(4.5f, 7.5f);
         hedefNokta = new Vector3(Random.Range(-7f, 7f), rastgeleYukseklik, Random.Range(-7f, 7f));
    }


    void YonDon(Vector3 hedef)
    {
        Vector3 bakisYonu = (hedef - transform.position).normalized;
        bakisYonu.y = 0;
        if (bakisYonu != Vector3.zero)
        {
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(bakisYonu), 5f * Time.deltaTime);
        }
    }
}
