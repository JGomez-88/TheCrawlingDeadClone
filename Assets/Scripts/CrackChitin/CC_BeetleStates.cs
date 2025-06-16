using UnityEngine;

public class CC_BeetleStates : MonoBehaviour
{
    public GameObject normalWalk;
    public GameObject idle;
    public GameObject infectedWalk;

    public void SetState(string state)
    {
        switch (state)
        {
            case "NormalWalk":
                normalWalk.SetActive(true);
                idle.SetActive(false);
                infectedWalk.SetActive(false);
                break;
            case "Idle":
                normalWalk.SetActive(false);
                idle.SetActive(true);
                infectedWalk.SetActive(false);
                break;
            case "InfectedWalk":
                normalWalk.SetActive(false);
                idle.SetActive(false);
                infectedWalk.SetActive(true);
                break;
        }

    }
}
