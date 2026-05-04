using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using DG.Tweening;

public class CombatantView : MonoBehaviour
{
    [SerializeField] private TMP_Text healthText;
    [SerializeField] private TMP_Text defenseText;
    [SerializeField] private SpriteRenderer spriteRenderer;
    public int MaxHealth {get; private set;}
    public int CurrentHealth {get; private set;}
    public int Defense {get; private set;}
    protected void SetupBase(int health, Sprite image)
    {
        MaxHealth = CurrentHealth = health;
        Defense = 0;
        spriteRenderer.sprite = image;
        UpdateHealthText();
        UpdateDefenseText();
    }
    private void UpdateHealthText()
    {
        healthText.text = "HP: " + CurrentHealth.ToString();
    }
    private void UpdateDefenseText()
    {
        defenseText.text = "DEF: " + Defense.ToString();
    }
    public void Damage(int damageAmount)
    {
        if(damageAmount < Defense)
        {
            Defense -= damageAmount;
        }
        else if(damageAmount < Defense + CurrentHealth)
        {
            damageAmount -= Defense;
            Defense = 0;
            CurrentHealth -= damageAmount;
        }
        else
        {
            Defense = 0;
            CurrentHealth = 0;
        }

        transform.DOShakePosition(0.2f, 0.5f);
        UpdateHealthText();
        UpdateDefenseText();
    }
    public void AddDefense(int defenseAmount)
    {
        Defense += defenseAmount;
        UpdateDefenseText();
    }
}
