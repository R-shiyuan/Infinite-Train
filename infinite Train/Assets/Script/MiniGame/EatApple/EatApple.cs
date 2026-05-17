using System.Collections;
using System.Collections.Generic;
using TreeEditor;
using UnityEngine;

public class EatApple : MonoBehaviour
{
    public bool isEaten = false;
    private void OnMouseDown()
    {
        isEaten=true;
        gameObject.SetActive(false);
    }
}
