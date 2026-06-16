using UnityEngine;
using UnityEngine.SceneManagement; // シーン切り替えに必要です！

public class TitleManager : MonoBehaviour
{
    // ゲーム本編のシーン名（Unity上で設定した名前と一致させてください）
    [SerializeField] private string gameSceneName = "GameScene";

    void Update()
    {
        // スペースキーが押されたか毎フレーム監視する
        if (Input.GetKeyDown(KeyCode.Space))
        {
            // 指定したシーンに切り替える
            SceneManager.LoadScene(gameSceneName);
        }
    }
}