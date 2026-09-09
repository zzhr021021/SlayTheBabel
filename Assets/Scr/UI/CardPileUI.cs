using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
public class CardPileUI : MonoBehaviour
{
    [SerializeField] private TMP_Text cardCount;
    public void UpdateCardCountText(int thisPileCardCount)
    {
        cardCount.text = thisPileCardCount.ToString();
    }
}
