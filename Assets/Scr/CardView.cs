using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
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
    [SerializeField] private SortingGroup sortingGroup;
    
    public Card Card{get; private set;}
    public Transform VisualRoot => wrapper.transform;
    public Vector3 VisualRestLocalPosition { get; private set; }
    public Vector3 VisualRestLocalScale { get; private set; }

    private HandView handView;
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

    private void Awake()
    {
        if (sortingGroup == null)
        {
            sortingGroup = GetComponent<SortingGroup>();
        }

        VisualRestLocalPosition = wrapper.transform.localPosition;
        VisualRestLocalScale = wrapper.transform.localScale;
    }

    public void BindToHand(HandView owner)
    {
        handView = owner;
    }

    public void SetSortingOrder(int sortingOrder)
    {
        if (sortingGroup != null)
        {
            sortingGroup.sortingOrder = sortingOrder;
        }
    }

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

    void OnMouseDown()
    {
        if (!Interactions.Instance.PlayerCanInteract())
        {
            return ;
        }

        handView?.ClearHover(true);
        Interactions.Instance.PlayerIsDragging = true;

        if(Card.ManualTargetEffect != null)
        {
            ManualTargetSystem.Instance.StartTargeting(transform.position);
        }
        else
        {
            wrapper.SetActive(true);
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
            Interactions.Instance.PlayerIsDragging = false;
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
            Interactions.Instance.PlayerIsDragging = false;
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
