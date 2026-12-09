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
    private bool dustuMu = false;
    private float sonCarpmaZamani = -2f;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        anim = GetComponentInChildren<Animator>();
    }

    void Update()
    {
        // Çocuk terastan aþaðý düþtüðü an (Y < -1) kalan tüm canlarý sýfýrlayýp Game Over açar
        if (!dustuMu && transform.position.y < -1f)
        {
            dustuMu = true;
            GameManager gm = FindFirstObjectByType<GameManager>();
            if (gm != null && !gm.oyunBitti)
            {
                for (int i = 0; i < 6; i++)
                {
                    gm.SendMessage("CanKaybet", SendMessageOptions.DontRequireReceiver);
                    gm.SendMessage("CanAzalt", SendMessageOptions.DontRequireReceiver);
                }
            }
            return;
        }

        if (Keyboard.current == null) return;

        float yatay = 0f;
        float dikey = 0f;

        if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed) yatay = -1f;
        if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed) yatay = 1f;
        if (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed) dikey = 1f;
        if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed) dikey = -1f;

        Vector3 hareketYonu = new Vector3(yatay, 0f, dikey).normalized;
        bool hareketEdiyor = hareketYonu != Vector3.zero;

        transform.Translate(hareketYonu * hareketHizi * Time.deltaTime, Space.World);

        if (hareketEdiyor)
        {
            Quaternion hedefDonus = Quaternion.LookRotation(hareketYonu);
            transform.rotation = Quaternion.Slerp(transform.rotation, hedefDonus, donusHizi * Time.deltaTime);

            if (transform.childCount > 0)
            {
                float salinim = Mathf.Sin(Time.time * 16f) * 8f;
                transform.GetChild(0).localRotation = Quaternion.Euler(10f, 0f, salinim);
            }
        }
        else
        {
            if (transform.childCount > 0)
            {
                transform.GetChild(0).localRotation = Quaternion.Slerp(transform.GetChild(0).localRotation, Quaternion.identity, 10f * Time.deltaTime);
            }
        }

        if (anim != null)
        {
            anim.SetBool("KosuyorMu", hareketEdiyor);
        }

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
        // Teras, ceviz, sincap ve iksir dýþýndaki duvarlara/trabzanlara çarpýnca 1 can gider
        else if (!collision.gameObject.name.Contains("ceviz") &&
                 !collision.gameObject.name.Contains("sincap") &&
                 !collision.gameObject.name.Contains("Enerji"))
        {
            if (Time.time - sonCarpmaZamani > 1f)
            {
                sonCarpmaZamani = Time.time;
                GameManager gm = FindFirstObjectByType<GameManager>();
                if (gm != null && !gm.oyunBitti)
                {
                    gm.SendMessage("CanKaybet", SendMessageOptions.DontRequireReceiver);
                    gm.SendMessage("CanAzalt", SendMessageOptions.DontRequireReceiver);
                }
            }
        }
    }
}
