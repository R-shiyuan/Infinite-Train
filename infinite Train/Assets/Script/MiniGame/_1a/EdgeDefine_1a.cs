using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class EdgeDefine_1a : MonoBehaviour
{
    [SerializeField] private Transform victoryBoard;
    [SerializeField] private Transform failBoard;

    [SerializeField] private TMP_Text timerText;

    public float vicTime = 10f;
    public float currentTime = 0f;

    private bool isGameOver = false;

    private void Start()
    {
        currentTime = 0f;

        victoryBoard.gameObject.SetActive(false);
        failBoard.gameObject.SetActive(false);
    }

    private void Update()
    {
        if (isGameOver)
            return;

        currentTime += Time.deltaTime;

        // 剩余时间
        float remainTime = vicTime - currentTime;

        // 防止显示负数
        remainTime = Mathf.Max(remainTime, 0);

        // 更新UI
        timerText.text = remainTime.ToString("F1");

        if (currentTime >= vicTime)
        {
            Victory();
        }
    }

    private void Victory()
    {
        isGameOver = true;

        Time.timeScale = 0;

        victoryBoard.gameObject.SetActive(true);
    }

    private void Fail()
    {
        isGameOver = true;

        Time.timeScale = 0;

        failBoard.gameObject.SetActive(true);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Soup"))
        {
            Fail();
        }
    }
}