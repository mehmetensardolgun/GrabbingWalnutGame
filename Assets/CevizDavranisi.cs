using UnityEngine;
using UnityEngine.InputSystem;

public class CevizDavranisi : MonoBehaviour
{
    public GameObject efektPrefab;
    public bool kirildiMi = false;
    private bool kapildiMi = false;

    void Update()
    {
        // Ceviz terastan aþaðý düþerse sahneden temizle
        if (transform.position.y < -2f)
        {
            Destroy(gameObject);
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        // Terasa sert çarparsa ceviz KIRILIR (Can gitmez, karga yer)
        if (!kirildiMi && collision.gameObject.name == "teras")
        {
            if (collision.relativeVelocity.magnitude > 9.8f)
            {
                kirildiMi = true;
                EfektOynat(new Color(0.35f, 0.18f, 0.08f));

                Rigidbody rb = GetComponent<Rigidbody>();
                if (rb != null)
                {
                    rb.linearVelocity = Vector3.zero;
                    rb.isKinematic = true;
                }

                Renderer rend = GetComponent<Renderer>();
                Color kirikRenk = new Color(0.25f, 0.12f, 0.05f);
                if (rend != null) rend.material.color = kirikRenk;

                transform.localScale = new Vector3(transform.localScale.x * 0.85f, transform.localScale.y * 0.5f, transform.localScale.z * 0.85f);

                GameObject ikinciYarim = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                Destroy(ikinciYarim.GetComponent<Collider>());
                ikinciYarim.transform.SetParent(this.transform);
                ikinciYarim.transform.localPosition = new Vector3(0.75f, 0.1f, 0.25f);
                ikinciYarim.transform.localScale = new Vector3(0.95f, 0.95f, 0.95f);

                Renderer yarimRend = ikinciYarim.GetComponent<Renderer>();
                if (yarimRend != null) yarimRend.material.color = kirikRenk;
            }
        }
    }

    private void OnTriggerStay(Collider other)
    {
        if (kapildiMi || kirildiMi) return;

        if (other.gameObject.name == "cocuk")
        {
            bool ctrlBasili = Keyboard.current != null &&
                              (Keyboard.current.leftCtrlKey.isPressed || Keyboard.current.rightCtrlKey.isPressed);

            if (ctrlBasili)
            {
                kapildiMi = true;
                EfektOynat(Color.yellow);

                GameManager gm = FindFirstObjectByType<GameManager>();
                if (gm != null) gm.CevizKapti();
                Destroy(gameObject);
            }
        }
    }

    void EfektOynat(Color renk)
    {
        if (efektPrefab != null)
        {
            GameObject efekt = Instantiate(efektPrefab, transform.position, Quaternion.identity);
            ParticleSystem ps = efekt.GetComponent<ParticleSystem>();
            if (ps != null)
            {
                var main = ps.main;
                main.startColor = renk;
            }
            Destroy(efekt, 1.5f);
        }
    }
}
