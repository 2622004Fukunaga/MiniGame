using UnityEngine;
using UnityEngine.SceneManagement;

public class DeathZoneController : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        // 触れたオブジェクトの親、または自分自身に「Player」タグがあるか調べる
        // これにより、足元のオブジェクトが触れても、本体（親）が触れても確実に反応します
        if (collision.CompareTag("Player") || (collision.transform.parent != null && collision.transform.parent.CompareTag("Player")))
        {
            Debug.Log("プレイヤーが落下！ゲームオーバー画面へ切り替えます。");
            SceneManager.LoadScene("GameOverScene");
        }
    }
}