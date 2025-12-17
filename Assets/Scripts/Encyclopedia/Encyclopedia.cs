using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Encyclopedia : MonoBehaviour
{
    public GameObject BookPages;
    public GameObject Encyclopeida;
    public int maxPage = 14;
    public int currentPage = 0;

    public TMP_Text pageL;
    public TMP_Text pageR;


    public void exitEncyclo()
    {
        Encyclopeida.SetActive(false);
    }

    public void next()
    {
        List<GameObject> pages = new List<GameObject>();
        foreach (Transform pageTransform in BookPages.transform)
        {
            pages.Add(pageTransform.gameObject);
        }

        pages[currentPage].gameObject.SetActive(false);
        pages[currentPage + 1].gameObject.SetActive(false);

        currentPage += 2;

        if (currentPage >= maxPage)
        {
            currentPage = 0;
        }

        pageL.text = "Page: " + (currentPage + 1);
        pageR.text = "Page: " + (currentPage + 2);

        pages[currentPage].gameObject.SetActive(true);
        pages[currentPage + 1].gameObject.SetActive(true);
    }

    public void prev() 
    {
        List<GameObject> pages = new List<GameObject>();
        foreach (Transform pageTransform in BookPages.transform)
        {
            pages.Add(pageTransform.gameObject);
        }

        pages[currentPage].gameObject.SetActive(false);
        pages[currentPage + 1].gameObject.SetActive(false);

        currentPage -= 2;

        if (currentPage < 0)
        {
            currentPage = (maxPage - 2);
        }

        pageL.text = "Page: " + (currentPage + 1);
        pageR.text = "Page: " + (currentPage + 2);

        pages[currentPage].gameObject.SetActive(true);
        pages[currentPage + 1].gameObject.SetActive(true);
    }
}
