using UnityEngine;
using UnityEngine.InputSystem;

public class CocukKontrol : MonoBehaviour
{
    public float yurumeHizi = 7f;
    public float ziplamaKuvveti = 5f;

    private Rigidbody rb;
    private bool yerdeMi = true;
    private bool ctrlBasiliMi = false;

    private Vector2 hareketGirdisi;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        if (Keyboard.current != null)
        {
            float yatay = 0f;
            float dikey = 0f;

            if (Keyboard.current.leftArrowKey.isPressed || Keyboard.current.aKey.isPressed) yatay = -1f;
            if (Keyboard.current.rightArrowKey.isPressed || Keyboard.current.dKey.isPressed) yatay = 1f;
            if (Keyboard.current.upArrowKey.isPressed || Keyboard.current.wKey.isPressed) dikey = 1f;
            if (Keyboard.current.downArrowKey.isPressed || Keyboard.current.sKey.isPressed) dikey = -1f;

            hareketGirdisi = new Vector2(yatay, dikey).normalized;

            if (Keyboard.current.leftShiftKey.wasPressedThisFrame && yerdeMi)
            {
                rb.AddForce(Vector3.up * ziplamaKuvveti, ForceMode.Impulse);
                yerdeMi = false;
            }

            if (Keyboard.current.leftCtrlKey.isPressed || Keyboard.current.rightCtrlKey.isPressed)
            {
                ctrlBasiliMi = true;
            }
            else
            {
                ctrlBasiliMi = false;
            }
        }
    }

    void FixedUpdate()
    {
        Vector3 hareketYonu = new Vector3(hareketGirdisi.x, 0, hareketGirdisi.y);
        rb.MovePosition(transform.position + hareketYonu * yurumeHizi * Time.fixedDeltaTime);
    }

    private void OnCollisionEnter(Collision collision)
    {
        string carpilanIsim = collision.gameObject.name.ToLower();

        if (carpilanIsim == "teras")
        {
            yerdeMi = true;
        }

        if (carpilanIsim.Contains("trabzan"))
        {
            GameManager gm = FindFirstObjectByType<GameManager>();
            if (gm != null)
            {
                gm.CanAzalt();
            }
            yerdeMi = true;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.name == "DusmeZemini")
        {
            GameManager gm = FindFirstObjectByType<GameManager>();
            if (gm != null)
            {
                gm.DusmeKontrol();
            }
        }
    }

    public bool CevizKapabilirMi()
    {
        return ctrlBasiliMi;
    }
}
