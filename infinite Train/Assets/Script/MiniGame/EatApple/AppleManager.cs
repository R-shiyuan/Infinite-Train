using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AppleManager : MonoBehaviour
{
    public EatApple[] apples;

    private int eatenAmount = 0;
    public Transform VicBoard;

    private void Awake()
    {
        VicBoard.gameObject.SetActive(false);
    }
    private void Update()
    {
        eatenAmount = 0;
        for (int i = 0; i < apples.Length; i++)
        {
            if (apples[i].isEaten == false)
                return;
            eatenAmount++;
        }
        if(eatenAmount == apples.Length) 
            VicBoard.gameObject.SetActive (true);
    }
}
