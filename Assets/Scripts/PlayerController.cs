using UnityEngine;

[RequireComponent(typeof(SpriteRenderer), typeof(BoxCollider2D), typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    [Header("Movimento")]
    public float moveSpeed = 8f;

    [Header("Sprites por direção (opcional)")]
    public Sprite spriteN, spriteNE, spriteE, spriteSE, spriteS, spriteSW, spriteW, spriteNW;

    [Header("Camadas")]
    public LayerMask blockersMask;   // <<< selecione a Layer "Blockers" aqui

    [Header("Toque")]
    public float dragCatchRadius = 1.0f;

    SpriteRenderer rend;
    BoxCollider2D box;
    Rigidbody2D rb;
    Camera cam;
    bool dragging = false;
    Vector3 touchOffset;
    Vector2 lastDir = Vector2.up;

    void Awake()
    {
        rend = GetComponent<SpriteRenderer>();
        box = GetComponent<BoxCollider2D>();
        rb = GetComponent<Rigidbody2D>();
        cam = Camera.main;
    }

    void Update()
    {
        // ------------------------------------------------
        // 1) TECLADO + BOTÕES MOBILE (setas)
        // ------------------------------------------------
        float moveX = 0f;
        float moveY = 0f;

        // Teclado - WASD / setas
        if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow))
            moveX -= 1f;
        if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow))
            moveX += 1f;
        if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow))
            moveY -= 1f;
        if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow))
            moveY += 1f;

        // Soma o input vindo do MobileInput (botões da tela)
        if (MobileInput.Instance != null)
        {
            moveX += MobileInput.Instance.Horizontal;
            moveY += MobileInput.Instance.Vertical;
        }

        // Garante [-1, 1]
        moveX = Mathf.Clamp(moveX, -1f, 1f);
        moveY = Mathf.Clamp(moveY, -1f, 1f);

        Vector2 input = new Vector2(moveX, moveY);
        bool usedDirectional = false;

        if (input.sqrMagnitude > 0.0001f)
        {
            usedDirectional = true;
            input = input.normalized;
            TryMove(input * moveSpeed * Time.deltaTime);
            lastDir = input;
        }

        // ------------------------------------------------
        // 2) DRAG NO TOQUE (só se não estiver usando direção nenhuma)
        // ------------------------------------------------
        if (!usedDirectional && Input.touchCount > 0)
        {
            Touch t = Input.GetTouch(0);
            Vector3 wp = cam.ScreenToWorldPoint(new Vector3(t.position.x, t.position.y, -cam.transform.position.z));

            if (t.phase == TouchPhase.Began)
            {
                if (Vector2.Distance(wp, transform.position) <= dragCatchRadius)
                {
                    dragging = true;
                    touchOffset = transform.position - wp;
                }
            }
            else if ((t.phase == TouchPhase.Moved || t.phase == TouchPhase.Stationary) && dragging)
            {
                Vector3 target = wp + touchOffset;
                Vector2 delta = (target - transform.position);
                if (delta.sqrMagnitude > 1e-6f)
                {
                    Vector2 dir = delta.normalized;
                    TryMove(dir * moveSpeed * Time.deltaTime);
                    lastDir = dir;
                }
            }
            else if (t.phase == TouchPhase.Ended || t.phase == TouchPhase.Canceled)
            {
                dragging = false;
            }
        }

        ApplyDirSprite(lastDir);
    }

    void TryMove(Vector2 delta)
    {
        if (delta.sqrMagnitude < 1e-6f) return;

        Vector2 start = rb.position;
        float distance = delta.magnitude;
        Vector2 dir = delta.normalized;

        RaycastHit2D hit = Physics2D.BoxCast(start, box.size * transform.lossyScale, 0f, dir, distance, blockersMask);

        if (hit.collider == null)
        {
            rb.MovePosition(start + delta);
        }
        else
        {
            float safeDist = Mathf.Max(0f, hit.distance - 0.01f);
            rb.MovePosition(start + dir * safeDist);
        }
    }

    void ApplyDirSprite(Vector2 dir)
    {
        if (rend == null) return;
        if (dir.sqrMagnitude < 1e-6f) return;

        float ang = (Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg + 360f) % 360f;
        Sprite s;
        if (In(ang, 67.5f, 112.5f)) s = spriteN;
        else if (In(ang, 22.5f, 67.5f)) s = spriteNE;
        else if (In(ang, 337.5f, 22.5f)) s = spriteE;
        else if (In(ang, 292.5f, 337.5f)) s = spriteSE;
        else if (In(ang, 247.5f, 292.5f)) s = spriteS;
        else if (In(ang, 202.5f, 247.5f)) s = spriteSW;
        else if (In(ang, 157.5f, 202.5f)) s = spriteW;
        else s = spriteNW;

        if (s) rend.sprite = s;
    }

    bool In(float a, float min, float max) => min <= max ? (a >= min && a < max) : (a >= min || a < max);
}
