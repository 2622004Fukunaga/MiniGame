using UnityEngine;
using TMPro;

public class TimerController : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI timerText;
    [SerializeField] private float countdownTime = 60f; // 初期値（インスペクターで上書きされます）

    private bool isExtraMode = false;
    private float extraTime = 0f;
    private float totalElapsedTime = 0f; // 【追加】ゲーム開始からの純粋な経過時間

    void Start()
    {
        // 念のため、ゲーム開始時にフラグをリセット
        isExtraMode = false;
        extraTime = 0f;
        totalElapsedTime = 0f;
    }

    void Update()
    {
        // --- 1. エクストラモード中の処理 ---
        if (isExtraMode)
        {
            extraTime += Time.deltaTime;
            timerText.text = "Extra: " + extraTime.ToString("F1");
            return;
        }

        // --- 2. 通常のカウントダウン処理 ---
        // ゲーム開始からの時間を純粋に計測する
        totalElapsedTime += Time.deltaTime;

        if (countdownTime > 0)
        {
            countdownTime -= Time.deltaTime;
            timerText.text = "Time: " + countdownTime.ToString("F1");

            // ★修正：「ゲーム開始から30秒経った」かつ「カウントダウンが30以下になった」ときだけ突入
            if (totalElapsedTime >= 30f && countdownTime <= 30f)
            {
                TriggerExtraMode();
            }
        }
    }

    void TriggerExtraMode()
    {
        isExtraMode = true;
        extraTime = 0f;
        timerText.color = Color.red;
        Debug.Log("30秒経過！エクストラモード突入！");
    }
}