using TMPro;
using UnityEngine;

public class HudText : MonoBehaviour
{
    public TMP_Text statsText;
    public string title = "Player Stats"; // Change differently on two branches to force a merge conflict

    public void SetStats(int health, int maxHealth, int coins)
{

        if (statsText == null) return;
        statsText.text = $"{title}\nHealth: {health}/{maxHealth}\nCoins: {coins}";
    }
}
