using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FinalWordRoll : MonoBehaviour
{
    public float rollSpeed = 10f;
    public float waitTime = 5f;

    void Start()
    {
        StartCoroutine(ReturnBegin());
    }

    void Update()
    {
        Vector2 newPosition = transform.position;
        newPosition.y -= rollSpeed * Time.deltaTime;
        transform.position = newPosition;
    }

    IEnumerator ReturnBegin()
    {
        yield return new WaitForSeconds(waitTime);
        SceneFade.Instance.LoadScene("begin");
    }
}