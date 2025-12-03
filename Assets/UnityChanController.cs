using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class UnityChanController : MonoBehaviour
{
    // アニメーション制御用コンポーネント
    Animator animator;
    // 地面の位置
    private readonly float groundLevel = -3.0f;

    // --- 追加行 ここから ---
    // 移動用
    Rigidbody2D rigid2D;
    // 上向き速度の減衰
    private readonly float dump = 0.8f;
    // ジャンプ初速
    private readonly float jumpVelocity = 20f;
    private readonly float deadLine = -9f;

    void Start()
    {
        // アニメータのコンポーネントを取得
        animator = GetComponent<Animator>();
        // --- 追加行 ここから ---
        // Rigidbody2Dコンポーネントを取得
        rigid2D  = GetComponent<Rigidbody2D>();
        // --- 追加行 ここまで ---
    }

    void Update()
    {
        // 走行アニメーション再生用のパラメータ
        animator.SetFloat("Horizontal", 1f);

        // 接地判定
        bool isGround = transform.position.y <= groundLevel;
        animator.SetBool("isGround", isGround);

        var audio = GetComponent<AudioSource>();
        if (audio != null) audio.volume = isGround ? 1f : 0f;

        // --- 追加行 ここから ---
        // 接地中のクリックでジャンプ
        if (Mouse.current?.leftButton.isPressed == true && isGround)
        {
            rigid2D.linearVelocity = new Vector2(0f, jumpVelocity);
        }

        // クリックをやめたら上向き速度を減衰
        if (Mouse.current?.leftButton.isPressed != true)
        {
            if (rigid2D.linearVelocity.y > 0f)
            {
                rigid2D.linearVelocity *= dump;
            }
        }
        if (transform.position.x < deadLine)
        {
            GameObject.Find("Canvas").GetComponent<UIController>().GameOver();

            Destroy(gameObject);
        }
    }
}
