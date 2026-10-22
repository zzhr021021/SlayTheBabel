using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Splines;
using DG.Tweening;

public class HandView : MonoBehaviour
{
    [SerializeField] private SplineContainer splineContainer;

    [Header("Hover")]
    [SerializeField] private Camera interactionCamera;
    [SerializeField] private float hoverLift = 0.8f;
    [SerializeField] private float hoverScale = 1.15f;
    [SerializeField] private float hoverAnimationDuration = 0.12f;
    [SerializeField] private int hoverSortingOrder = 100;

    private readonly List<CardView> cards = new();
    private readonly RaycastHit[] hoverHits = new RaycastHit[32];
    private CardView hoveredCard;

    private void Awake()
    {
        if (interactionCamera == null)
        {
            interactionCamera = Camera.main;
        }
    }

    private void Update()
    {
        if (interactionCamera == null)
        {
            interactionCamera = Camera.main;
        }

        if (interactionCamera == null ||
            Interactions.Instance == null ||
            !Interactions.Instance.PlayerCanHover())
        {
            ClearHover();
            return;
        }

        SetHoveredCard(FindHoveredCard());
    }

    private void OnDisable()
    {
        ClearHover(true);
    }

    public IEnumerator AddCard(CardView cardView)
    {
        cardView.BindToHand(this);
        cards.Add(cardView);
        yield return UpdateCardPositions(0.15f);
    }
    public CardView RemoveCard(Card card)
    {
        CardView cardView = GetCardView(card);
        if(cardView == null)return null;

        if (hoveredCard == cardView)
        {
            ClearHover(true);
        }

        cardView.BindToHand(null);
        cards.Remove(cardView);
        StartCoroutine(UpdateCardPositions(0.15f));
        return cardView;
    }
    private CardView GetCardView(Card card)
    {
        return cards.Where(cardView => cardView.Card == card).FirstOrDefault();
    }

    private CardView FindHoveredCard()
    {
        Ray ray = interactionCamera.ScreenPointToRay(Input.mousePosition);
        int hitCount = Physics.RaycastNonAlloc(
            ray,
            hoverHits,
            interactionCamera.farClipPlane,
            Physics.DefaultRaycastLayers,
            QueryTriggerInteraction.Ignore
        );

        CardView bestCard = null;
        int bestIndex = -1;

        for (int i = 0; i < hitCount; i++)
        {
            CardView cardView = hoverHits[i].collider.GetComponentInParent<CardView>();
            int cardIndex = cards.IndexOf(cardView);

            // 手牌越靠后，渲染和物理位置都越接近相机。
            if (cardIndex > bestIndex)
            {
                bestIndex = cardIndex;
                bestCard = cardView;
            }
        }

        return bestCard;
    }

    private void SetHoveredCard(CardView cardView)
    {
        if (hoveredCard == cardView)
        {
            return;
        }

        if (hoveredCard != null)
        {
            ApplyHoverVisual(hoveredCard, false, false);
        }

        hoveredCard = cardView;

        if (hoveredCard != null)
        {
            ApplyHoverVisual(hoveredCard, true, false);
        }
    }

    public void ClearHover(bool immediate = false)
    {
        if (hoveredCard == null)
        {
            return;
        }

        CardView previousCard = hoveredCard;
        hoveredCard = null;
        ApplyHoverVisual(previousCard, false, immediate);
    }

    private void ApplyHoverVisual(CardView cardView, bool isHovered, bool immediate)
    {
        if (cardView == null)
        {
            return;
        }

        Transform visual = cardView.VisualRoot;
        visual.DOKill();

        Vector3 targetPosition = cardView.VisualRestLocalPosition;
        Vector3 targetScale = cardView.VisualRestLocalScale;

        if (isHovered)
        {
            targetPosition += Vector3.up * hoverLift;
            targetScale *= hoverScale;
        }

        if (immediate)
        {
            visual.localPosition = targetPosition;
            visual.localScale = targetScale;
        }
        else
        {
            visual.DOLocalMove(targetPosition, hoverAnimationDuration)
                .SetEase(Ease.OutCubic);
            visual.DOScale(targetScale, hoverAnimationDuration)
                .SetEase(Ease.OutCubic);
        }

        int cardIndex = cards.IndexOf(cardView);
        cardView.SetSortingOrder(isHovered ? hoverSortingOrder : Mathf.Max(0, cardIndex));
    }

    private IEnumerator UpdateCardPositions(float duration)
    {
        if(cards.Count == 0) yield break;
        float cardSpacing = 1f / 10f;
        float firstCardPosition = 0.5f - ((cards.Count - 1) * cardSpacing / 2);
        Spline spline = splineContainer.Spline;
        for(int i = 0;i < cards.Count; i++)
        {
            float p = firstCardPosition + i * cardSpacing;
            Vector3 splinePosition = spline.EvaluatePosition(p);
            Vector3 forward = spline.EvaluateTangent(p);
            Vector3 up = spline.EvaluateUpVector(p);
            Vector3 side = Vector3.Cross(up, forward).normalized;
            Quaternion rotation = Quaternion.LookRotation(side, up);
            cards[i].transform.DOMove(splinePosition + transform.position + 0.01f * i * Vector3.back, duration);
            cards[i].transform.DORotate(rotation.eulerAngles, duration);
            cards[i].SetSortingOrder(cards[i] == hoveredCard ? hoverSortingOrder : i);

        }
        yield return new WaitForSeconds(duration);
    }
}
