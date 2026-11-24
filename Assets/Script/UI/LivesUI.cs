using UnityEngine;
using TMPro;

public class LivesUI : MonoBehaviour
{
    private PlayerLife playerLife;
    private TextMeshProUGUI lifeText;

    private void Awake()
    {
        playerLife = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerLife>();
        lifeText = GetComponent<TextMeshProUGUI>();
    }

    public void LifeTotalUpdater()
    {
        lifeText.text = "Life : " + playerLife.lives.ToString();
    }
}
