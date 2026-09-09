using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class CardView : MonoBehaviour
{
    [SerializeField] private TMP_Text title;
    [SerializeField] private TMP_Text description;
    [SerializeField] private TMP_Text mana;
    [SerializeField] private GameObject wrapper;
    [SerializeField] private LayerMask dropLayer;
    [SerializeField] private GameObject cardBack;
    [SerializeField] private Material dissolveMaterial;

    [SerializeField] private SpriteRenderer cardBackSR;
    [SerializeField] private SpriteRenderer imageSR;
    
    public Card Card{get; private set;}
    private Vector3 dragStartPosition;
    private Quaternion dragStartRotation;

    [Header("Burn")]
    [SerializeField] private Camera captureCamera;
    [SerializeField] private SpriteRenderer burnSurface;
    [SerializeField] private Material burnMaterialTemplate;
    [SerializeField] private ParticleSystem burnParticles;
    private Material burnMaterial;

    private static readonly int DissolveAmountId =
        Shader.PropertyToID("_DissolveAmount");
    private static readonly int MainTexId =
        Shader.PropertyToID("_MainTex");

    public void Setup(Card card)
    {
        Card = card;
        title.text = card.Title;
        description.text = card.Description;
        mana.text = card.Mana.ToString();
        imageSR.sprite = card.Image;

        cardBackSR.material = dissolveMaterial;
        imageSR.material = dissolveMaterial;

        burnMaterial = new Material(burnMaterialTemplate);
        burnSurface.material = burnMaterial;
        burnSurface.gameObject.SetActive(false);
    }

    void OnMouseEnter()
    {
        if (!Interactions.Instance.PlayerCanHover())
        {
            return ;
        }
        wrapper.SetActive(false);
        Vector3 pos = new(transform.position.x, -2, 0);
        CardViewHoverSystem.Instance.Show(Card, pos);
    }
    void OnMouseExit()
    {
        if (!Interactions.Instance.PlayerCanHover())
        {
            return ;
        }
        CardViewHoverSystem.Instance.Hide();
        wrapper.SetActive(true);
    }

    void OnMouseDown()
    {
        if (!Interactions.Instance.PlayerCanInteract())
        {
            return ;
        }
        if(Card.ManualTargetEffect != null)
        {
            ManualTargetSystem.Instance.StartTargeting(transform.position);
        }
        else
        {
            Interactions.Instance.PlayerIsDragging = true;
            wrapper.SetActive(true);
            CardViewHoverSystem.Instance.Hide();
            dragStartPosition = transform.position;
            dragStartRotation = transform.rotation;
            transform.rotation = Quaternion.Euler(0,0,0);
            transform.position = MouseUtil.GetMousePositionInWorldSpace(-1);
        }
        
    }
    void OnMouseDrag()
    {
        if (!Interactions.Instance.PlayerCanInteract())
        {
            return ;
        }
        if(Card.ManualTargetEffect != null)return;
        transform.position = MouseUtil.GetMousePositionInWorldSpace(-1);
    }
    void OnMouseUp()
    {
        if (!Interactions.Instance.PlayerCanInteract())
        {
            return ;
        }
        Debug.Log("Mouse Up");
        if (Card.ManualTargetEffect != null)
        {
            EnemyView target = ManualTargetSystem.Instance.EndTargeting(MouseUtil.GetMousePositionInWorldSpace(-1));
            if(target != null && ManaSystem.Instance.HasEnoughMana(Card.Mana))
            {
                PlayCardGA playCardGA = new(Card, target);
                ActionSystem.Instance.Perform(playCardGA);
            }
        }
        else
        {
            if(ManaSystem.Instance.HasEnoughMana(Card.Mana) && Physics.Raycast(transform.position, Vector3.forward, out RaycastHit hit, 10f, dropLayer))
            {
                PlayCardGA playCardGA = new(Card);
                ActionSystem.Instance.Perform(playCardGA);
            }
            else
            {
                transform.position = dragStartPosition;
                transform.rotation = dragStartRotation;
            }
            Interactions.Instance.PlayerIsDragging = false;
        }
        
    }
    public IEnumerator BurnCardAnimation(float duration)
    {
         // 先渲染一次完整卡牌。
        captureCamera.enabled = true;
        captureCamera.Render();
        captureCamera.enabled = false;

        // RenderTexture 已经由 Camera 写入。
        burnMaterial.SetTexture(
            MainTexId,
            captureCamera.targetTexture
        );

        Debug.Log("test");
        // 用合成平面替代原来的多个 Renderer。
        wrapper.SetActive(false);
        burnSurface.gameObject.SetActive(true);
        Debug.Log("test2");

        cardBackSR.material = dissolveMaterial;
        imageSR.material = dissolveMaterial;
        float elapsedTime = 0f;
        float mn = -5f;
        float mx = 10f;
        while(elapsedTime < duration)
        {
            elapsedTime += Time.deltaTime;

            // disable text
            if(elapsedTime > duration * 0.25f)
            {
                description.enabled = false;
            }
            if(elapsedTime > duration * 0.33f)
            {
                title.enabled = false;
            }
            if(elapsedTime > duration * 0.38f)
            {
                imageSR.enabled = false;
            }
            if(elapsedTime > duration * 0.43f)
            {
                mana.enabled = false;
            }


            float lerpedDissolve = Mathf.Lerp(mn, mx, elapsedTime / duration);

            MaterialPropertyBlock mpb = new MaterialPropertyBlock();
            mpb.SetFloat("_Cutoff_Height", lerpedDissolve);
            cardBackSR.SetPropertyBlock(mpb);
            yield return null;
        }
        yield return null;
    }
}
