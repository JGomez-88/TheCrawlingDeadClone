using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class StatsDashboardManager : MonoBehaviour
{
    public TextMeshProUGUI aphidCountMesh;
    public TextMeshProUGUI beetleCountMesh;
    public TextMeshProUGUI caterCountMesh;

    private void Update()
    {
        UpdateHostCounts();
    }

    void UpdateHostCounts()
    {
        aphidCountMesh.text = "Total Aphids: " + GameManager.instance.aphidCount.ToString();
        beetleCountMesh.text = "Total Beetles: " + GameManager.instance.beetleCount.ToString();
        caterCountMesh.text = "Total Caterpillars: " + GameManager.instance.caterCount.ToString();
    }
}
