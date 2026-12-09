using UnityEngine;
using UnityEngine.InputSystem;

public class CocukKontrol : MonoBehaviour
{
    public float hareketHizi = 6f;
    public float ziplamaGucu = 6f;
    public float donusHizi = 12f;

    private Rigidbody rb;
    private Animator anim;
    private bool yerdeMi = true;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        anim = GetComponentInChildren<Animator>();
    }

    void Update()
    {
        if (Keyboard.current == null) return;

        float yatay = 0f;
        float dikey = 0f;

        if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed) yatay = -1f;
        if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed) yatay = 1f;
        if (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed) dikey = 1f;
        if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed) dikey = -1f;

        Vector3 hareketYonu = new Vector3(yatay, 0f, dikey).normalized;
        bool hareketEdiyor = hareketYonu != Vector3.zero;

        // 1. Ýlerleme
        transform.Translate(hareketYonu * hareketHizi * Time.deltaTime, Space.World);

        // 2. Saða-sola dönüþ ve koþu salýnýmý
        if (hareketEdiyor)
        {
            Quaternion hedefDonus = Quaternion.LookRotation(hareketYonu);
            transform.rotation = Quaternion.Slerp(transform.rotation, hedefDonus, donusHizi * Time.deltaTime);

            // Alt nesne (3D model) varsa koþarken saða-sola sallansýn
            if (transform.childCount > 0)
            {
                float salinim = Mathf.Sin(Time.time * 16f) * 8f;
                transform.GetChild(0).localRotation = Quaternion.Euler(10f, 0f, salinim);
            }
        }
        else
        {
            // Durduðunda dik pozisyona geri dönsün
            if (transform.childCount > 0)
            {
                transform.GetChild(0).localRotation = Quaternion.Slerp(transform.GetChild(0).localRotation, Quaternion.identity, 10f * Time.deltaTime);
            }
        }

        // 3. Animator parametresi
        if (anim != null)
        {
            anim.SetBool("KosuyorMu", hareketEdiyor);
        }

        // 4. Zýplama (Left Shift)
        if (Keyboard.current.leftShiftKey.wasPressedThisFrame && yerdeMi)
        {
            if (rb != null)
            {
                rb.AddForce(Vector3.up * ziplamaGucu, ForceMode.Impulse);
                yerdeMi = false;
            }
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.name == "teras")
        {
            yerdeMi = true;
        }
    }
}
