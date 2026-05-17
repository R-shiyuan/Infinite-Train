using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FurtherAndFurther : MonoBehaviour
{
    private CapsuleCollider2D cld;
    public float downAmount = 0.3f;
    public float diminishAMount = 0.3f;
    private Vector2 originalSize;

    private int clickTimer = 0;
    [SerializeField] private Transform VicBoard;
    private void Awake()
    {
        cld = GetComponent<CapsuleCollider2D>();
        originalSize = cld.size;

        VicBoard.gameObject.SetActive(false);
    }

    private void OnMouseDown()
    {
        transform.position += Vector3.down * downAmount;
        transform.localScale *= diminishAMount;

        clickTimer++;
        if (clickTimer == 3)
        {
            VicBoard.gameObject.SetActive(true);
        }
    }
}
