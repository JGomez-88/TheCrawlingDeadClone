using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class AchievementItemUI : MonoBehaviour
{
    public Image iconImage;
    public TextMeshProUGUI nameText;
    public TextMeshProUGUI descriptionText;

    public void Setup(Achievement achievement, bool isUnlocked)
    {
        nameText.text = achievement.achievementName;
        descriptionText.text = achievement.description;
        iconImage.sprite = achievement.icon;

        if (isUnlocked)
        {
            iconImage.color = new Color(1f, 0.825f, 0.344f, 1f);
            nameText.color = new Color(1f, 0.825f, 0.344f, 1f);
            descriptionText.color = new Color(1f, 0.825f, 0.344f, 1f);
        }
        else
        {
            iconImage.color = new Color(0.2f, 0.2f, 0.2f, 1f);
            nameText.color = new Color(0.45f, 0.45f, 0.45f, 1f);
            descriptionText.color = new Color(0.45f, 0.45f, 0.45f, 1f);
        }
    }
}
