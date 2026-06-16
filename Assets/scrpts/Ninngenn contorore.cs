using UnityEngine;

public class pigucontorore : MonoBehaviour
{
    public float jumpForce = 8.0f;
    private Rigidbody2D rb;

    private int jumpCount = 0;
    private int maxJumpCount = 2; // 2段ジャンプ

    // --- オーディオ用の変数（追加） ---
    [Header("オーディオ設定")]
    [SerializeField] private AudioClip jumpSound; // ジャンプ時の効果音ファイルを割り当てる
    private AudioSource audioSource;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        // 自身のアタッチされているAudioSourceを取得（追加）
        audioSource = GetComponent<AudioSource>();

        // もしAudioSourceがアタッチされていなかったら自動で追加するエラー防止処理
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }
    }

    void Update()
    {
        // 左右移動（現状は0）
        rb.velocity = new Vector2(0f, rb.velocity.y);

        // --- ジャンプ処理 ---
        if (Input.GetKeyDown(KeyCode.UpArrow) && jumpCount < maxJumpCount)
        {
            rb.velocity = new Vector2(rb.velocity.x, jumpForce);
            jumpCount++;
            Debug.Log($"ジャンプしました！ ({jumpCount}/{maxJumpCount}回目)");

            // --- 音を鳴らす処理（追加） ---
            if (audioSource != null && jumpSound != null)
            {
                // PlayOneShotを使うことで、2段ジャンプ時に音が重なっても綺麗に鳴ります
                audioSource.PlayOneShot(jumpSound);
            }
        }
    }

    // --- 着地処理 ---
    private void OnCollisionEnter2D(Collision2D collision)
    {
        // ★相手のタグが「Ground」のときだけリセットする
        if (collision.gameObject.CompareTag("Ground"))
        {
            // さらに、プレイヤーが上から下に向かってぶつかった（着地した）ときだけリセット
            // これにより、壁に横からぶつかったときにリセットされるのを防ぎます
            if (collision.contacts[0].normal.y > 0.7f)
            {
                jumpCount = 0;
                Debug.Log("地面に着地！ジャンプ回数がリセットされました。");
            }
        }
    }
}