using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AddDefenseGA : GameAction, IHaveCaster
{
    public int Amount {get; set;}
    public List<CombatantView> Targets {get; set;}
    public CombatantView Caster {get; private set;}
    public AddDefenseGA(int amount, CombatantView caster)
    {
        Amount = amount;
        Caster = caster;
    }
}