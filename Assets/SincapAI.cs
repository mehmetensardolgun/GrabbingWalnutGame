using UnityEngine;
using UnityEngine.AI;

public class SincapAI : MonoBehaviour
{
    public enum SincapDurumu { Devriye, Inceleme, CevizeKos, Kac }
    public SincapDurumu mevcutDurum = SincapDurumu.Devriye;

    [Header("Inspector Ayarlari")]
    public float devriyeHizi = 3.5f;
    public float kosmaHizi = 6.5f;
    public float gorusMesafesi = 12f;
    public float gorusAcisi = 120f;
    public float kacmaMesafesi = 4f;

    private NavMeshAgent ajan;
    private Transform oyuncu;
    private Transform hedefCeviz;
    private float beklemeSayaci = 0f;

    void Start()
    {
        ajan = GetComponent<NavMeshAgent>();
        GameObject cocukObjesi = GameObject.Find("cocuk");
        if (cocukObjesi != null) oyuncu = cocukObjesi.transform;

        YeniDevriyeNoktasiBelirle();
    }

    void Update()
    {
        if (oyuncu != null && Vector3.Distance(transform.position, oyuncu.position) < kacmaMesafesi)
        {
            mevcutDurum = SincapDurumu.Kac;
        }
        else if (CevizGoruyorMu())
        {
            mevcutDurum = SincapDurumu.CevizeKos;
        }
        else if (mevcutDurum == SincapDurumu.CevizeKos && hedefCeviz == null)
        {
            mevcutDurum = SincapDurumu.Inceleme;
            beklemeSayaci = 2f;
        }

        switch (mevcutDurum)
        {
            case SincapDurumu.Devriye:
                ajan.speed = devriyeHizi;
                if (!ajan.pathPending && ajan.remainingDistance < 0.8f)
                {
                    YeniDevriyeNoktasiBelirle();
                }
                break;

            case SincapDurumu.Inceleme:
                ajan.speed = devriyeHizi;
                beklemeSayaci -= Time.deltaTime;
                transform.Rotate(0, 90f * Time.deltaTime, 0);
                if (beklemeSayaci <= 0)
                {
                    mevcutDurum = SincapDurumu.Devriye;
                    YeniDevriyeNoktasiBelirle();
                }
                break;

            case SincapDurumu.CevizeKos:
                ajan.speed = kosmaHizi;
                if (hedefCeviz != null)
                {
                    ajan.SetDestination(hedefCeviz.position);
                    if (Vector3.Distance(transform.position, hedefCeviz.position) < 1.2f)
                    {
                        Destroy(hedefCeviz.gameObject);
                        hedefCeviz = null;
                        mevcutDurum = SincapDurumu.Devriye;
                    }
                }
                break;

            case SincapDurumu.Kac:
                ajan.speed = kosmaHizi;
                if (oyuncu != null)
                {
                    Vector3 kacisYonu = (transform.position - oyuncu.position).normalized;
                    Vector3 kacisHedefi = transform.position + kacisYonu * 6f;
                    ajan.SetDestination(kacisHedefi);

                    if (Vector3.Distance(transform.position, oyuncu.position) > kacmaMesafesi + 3f)
                    {
                        mevcutDurum = SincapDurumu.Devriye;
                    }
                }
                break;
        }
    }

    bool CevizGoruyorMu()
    {
        CevizDavranisi[] cevizler = FindObjectsByType<CevizDavranisi>(FindObjectsSortMode.None);
        foreach (CevizDavranisi cvz in cevizler)
        {
            Vector3 yon = (cvz.transform.position - transform.position).normalized;
            float mesafe = Vector3.Distance(transform.position, cvz.transform.position);

            if (mesafe < gorusMesafesi && Vector3.Angle(transform.forward, yon) < gorusAcisi / 2f)
            {
                RaycastHit hit;
                if (Physics.Raycast(transform.position + Vector3.up * 0.3f, yon, out hit, gorusMesafesi))
                {
                    if (hit.transform == cvz.transform)
                    {
                        hedefCeviz = cvz.transform;
                        return true;
                    }
                }
            }
        }
        return false;
    }

    void YeniDevriyeNoktasiBelirle()
    {
        Vector3 rastgeleNokta = new Vector3(Random.Range(-8f, 8f), transform.position.y, Random.Range(-8f, 8f));
        NavMeshHit hit;
        if (NavMesh.SamplePosition(rastgeleNokta, out hit, 5f, NavMesh.AllAreas))
        {
            ajan.SetDestination(hit.position);
        }
    }
}
