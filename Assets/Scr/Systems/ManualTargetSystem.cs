using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ManualTargetSystem : Singleton<ManualTargetSystem>
{
    [SerializeField] private TargetArrowView arrowView;
    [SerializeField] private LayerMask targetLayerMask;
    public void StartTargeting(Vector3 startPosition)
    {
        Debug.Log("Start Targeting");
        arrowView.gameObject.SetActive(true);
        arrowView.SetUpArrow(startPosition);
    }
    public EnemyView EndTargeting(Vector3 endPosition)
    {
        Debug.Log("End Targeting");
        arrowView.gameObject.SetActive(false);
        if(Physics.Raycast(endPosition, Vector3.forward, out RaycastHit hit, 10f, targetLayerMask)
         && hit.collider != null
         && hit.transform.TryGetComponent(out EnemyView enemyView))
        {
            return enemyView;
        }
        return null;
    }
}
