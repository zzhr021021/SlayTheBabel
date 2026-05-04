using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AddDefenseEffect : Effect
{
    [SerializeField] private int defenseAmount;
    public override GameAction GetGameAction(List<CombatantView> targets, CombatantView caster)
    {
        AddDefenseGA addDefenseGA = new(defenseAmount, caster);
        return addDefenseGA;
    }
}
