using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class AchievementPopupUI : MonoBehaviour
{
    public Image iconImage;
    public TMP_Text nameText;

    public void Setup(Achievement achievement)
    {
        nameText.text = achievement.achievementName;
        iconImage.sprite = achievement.icon;
    }
}
