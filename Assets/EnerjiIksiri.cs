using System;
using System.Collections;
using UnityEngine;

public class EnerjiIksiri : MonoBehaviour
{
    public static event Action<float> OnHizIkisiriAlindi;
    public OyunAyarlari ayarlar;

    void Update()
    {
        transform.Rotate(0, 90f * Time.deltaTime, 0);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.name == "cocuk")
        {
            float sure = ayarlar != null ? ayarlar.hizSuresi : 5f;
            float yeniHiz = ayarlar != null ? ayarlar.hizliKosmaHizi : 11f;

            // Event'i tetikle
            OnHizIkisiriAlindi?.Invoke(yeniHiz);

            Rigidbody rb = other.GetComponent<Rigidbody>();
            if (rb != null)
            {
                StartCoroutine(Hizlandir(other.transform, sure));
            }

            StartCoroutine(YenidenDogur());
        }
    }

    IEnumerator Hizlandir(Transform cocukTransform, float sure)
    {
        float gecenSure = 0f;
        Vector3 sonKonum = cocukTransform.position;

        // 5 saniye boyunca çocuðun hareket yönünde ekstra hýz desteði saðlar
        while (gecenSure < sure)
        {
            Vector3 hareketFarki = cocukTransform.position - sonKonum;
            hareketFarki.y = 0; // Zýplamayý bozmasýn
            cocukTransform.position += hareketFarki * 0.7f; // %70 ekstra hýz desteði
            sonKonum = cocukTransform.position;

            gecenSure += Time.deltaTime;
            yield return null;
        }
    }

    IEnumerator YenidenDogur()
    {
        GetComponent<MeshRenderer>().enabled = false;
        GetComponent<Collider>().enabled = false;
        yield return new WaitForSeconds(10f);
        GetComponent<MeshRenderer>().enabled = true;
        GetComponent<Collider>().enabled = true;
    }
}
