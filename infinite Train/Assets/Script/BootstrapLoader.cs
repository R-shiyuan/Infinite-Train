using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using UnityEngine.UI;

public class BootstrapLoader : MonoBehaviour
{
    public Slider loadingSlider;
    public float loadTime = 2f;
    private float timer;

    void Start()
    {
        timer = 0f;
        StartCoroutine(LoadNextScene());
    }

    void Update()
    {
        timer += Time.deltaTime;
        loadingSlider.value = Mathf.Clamp01(timer / loadTime);  
    }
    IEnumerator LoadNextScene()
    {
        while (timer < loadTime)
        {
            yield return null;
        }

        SceneManager.LoadScene("car-start");
    }
}