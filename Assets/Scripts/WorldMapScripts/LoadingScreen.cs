using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LoadingScreen : MonoBehaviour
{
    public List<Sprite> loadingScreens;
    public Image image;

    private void Start()
    {
        image = GameObject.Find("LoadingScreen Background").GetComponent<Image>();
        
        if (image == null)
            return;
        
        image.sprite = loadingScreens[Random.Range(0, loadingScreens.Count)];

        StartCoroutine(DisappearOverTime());
    }

    private IEnumerator DisappearOverTime()
    {
        yield return new WaitForSeconds(4f);
        gameObject.SetActive(false);
    }
}
