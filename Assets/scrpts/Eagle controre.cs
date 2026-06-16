
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class caracontrore : MonoBehaviour
{
    [Header("--- 移動スピードの設定 ---")]
    // ループ時にこの間のスピードがランダムで選ばれます
    public float minSpeed = 3f;
    public float maxSpeed = 8f;

    // 現在のスピード（内部計算用）
    private float currentSpeed;

    [Header("--- ループ位置の設定 ---")]
    public float loopEndPoint = 12f;
    public float loopStartPoint = -12f;

    [Header("--- 高さ（Y座標）の設定 ---")]
    // ループ時にこの間の高さがランダムで選ばれます
    public float minY = -3f;
    public float maxY = 3f;

    void Start()
    {
        // ゲーム開始時にも、最初のスピードと高さをランダムに決める
        SetRandomCondition();
    }

    void Update()
    {
        // ランダムで決まった現在のスピードで右に進む
        transform.Translate(Vector3.right * currentSpeed * Time.deltaTime);

        // 画面の右奥を超えたら
        if (transform.position.x >= loopEndPoint)
        {
            // 位置を左端に戻す
            Vector3 newPosition = transform.position;
            newPosition.x = loopStartPoint;
            transform.position = newPosition;

            // 【追加】ループした瞬間に、次の「高さ」と「速度」をランダムに再設定する
            SetRandomCondition();

            Debug.Log($"ループしました！ 次の速度: {currentSpeed} / 次の高さ: {transform.position.y}");
        }
    }

    // スピードと高さをランダムに決める専用の命令（関数）
    void SetRandomCondition()
    {
        // 設定された最小値〜最大値の間でランダムな速度を決める
        currentSpeed = Random.Range(minSpeed, maxSpeed);

        // 設定された最小値〜最大値の間でランダムな高さを決める
        float randomY = Random.Range(minY, maxY);

        // キャラクターの現在の位置を取得して、Y座標だけを書き換える
        Vector3 newPos = transform.position;
        newPos.y = randomY;
        transform.position = newPos;
    }
}