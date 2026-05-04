using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// This system listens for DealDamageGA and applies damage to the targets, also handling death if health drops to 0 or below.
// This system also listens for AddDefenseGA and adds defense to the targets, also updating the defense text on the target views.
public class DamageSystem : Singleton<DamageSystem>
{
    [SerializeField] private GameObject damageVFX;
    [SerializeField] private GameObject addDefenseVFX;
    void OnEnable()
    {
        ActionSystem.AttachPerformer<DealDamageGA>(DealDamagePerformer);
        ActionSystem.AttachPerformer<AddDefenseGA>(AddDefensePerformer);
    }
    void OnDisable()
    {
        ActionSystem.DetachPerformer<DealDamageGA>();
        ActionSystem.DetachPerformer<AddDefenseGA>();
    }
    private IEnumerator DealDamagePerformer(DealDamageGA dealDamageGA)
    {
        foreach(var target in dealDamageGA.Targets)
        {
            target.Damage(dealDamageGA.Amount);
            Instantiate(damageVFX, target.transform.position, Quaternion.identity);
            yield return new WaitForSeconds(0.15f);
            if (target.CurrentHealth <= 0)
            {
                if(target is EnemyView enemyView)
                {
                    KillEnemyGA killEnemyGA = new(enemyView);
                    ActionSystem.Instance.AddReaction(killEnemyGA);
                }
                else if(target is HeroView heroView)
                {
                    // Handle hero death (e.g., trigger game over)
                }
            }
        }
    }
    private IEnumerator AddDefensePerformer(AddDefenseGA addDefenseGA)
    {
        addDefenseGA.Caster.AddDefense(addDefenseGA.Amount);
        Instantiate(addDefenseVFX, addDefenseGA.Caster.transform.position, Quaternion.identity);
        yield return new WaitForSeconds(0.2f);
    }
}
