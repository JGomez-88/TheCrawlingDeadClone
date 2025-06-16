using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ThermostatManager : MonoBehaviour
{
    public Image thermostatFill;
    public TextMeshProUGUI tempTextMesh;
    public float offset = 50f;

    private float tempWithOffset = 0;

    private void Update()
    {
        tempWithOffset = offset + GameManager.instance.currentTemp;
        tempTextMesh.text = tempWithOffset + "°F";
        
        thermostatFill.fillAmount = tempWithOffset / GameManager.instance.maxTemp;
    }
}
