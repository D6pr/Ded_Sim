using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine;
using TMPro; // если используешь TextMeshPro
using UnityEngine.UI; // если обычный Text

public class CoinsUI : MonoBehaviour
{
    public PlayerInventory player; // ссылка на игрока
    public TextMeshProUGUI coinsText; // или Text coinsText;

    void Update()
    {
        if (player != null)
        {
            coinsText.text = player.coins.ToString();
        }
    }
}
