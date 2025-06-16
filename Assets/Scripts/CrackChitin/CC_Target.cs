using UnityEngine;
using UnityEngine.EventSystems;

public class CC_Target : MonoBehaviour, IPointerDownHandler
{
    public void OnPointerDown(PointerEventData eventData)
    {
        OnTargetClicked();
    }

    private void OnTargetClicked()
    {
        CC_GameManager gm = FindObjectOfType<CC_GameManager>();
        if (gm != null)
        {
            gm.AddScore(1);
            gm.PlayHitSound();
            gm.targetsHit += 1;
        }
        FindObjectOfType<CC_BeetleManager>().IsLastTarget();
        Destroy(gameObject);
    }
}
