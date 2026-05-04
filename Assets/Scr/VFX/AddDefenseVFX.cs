using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class AddDefenseVFX : MonoBehaviour
{
    [SerializeField] private SpriteRenderer armor;
    [SerializeField] private float MAXTIME = 3f;
    private float timer = 0f;
    void Start()
    {
        timer = 0f;
        armor.transform.DOMove(transform.position + Vector3.up * 0.5f, MAXTIME).SetEase(Ease.OutCubic);
        armor.DOFade(0, MAXTIME).SetEase(Ease.OutCubic);
    }

    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;
        if(timer >= MAXTIME)
        {
            Destroy(gameObject);
        }
    }
}
