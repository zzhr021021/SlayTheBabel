using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class CardSystem : Singleton<CardSystem>
{
    [SerializeField] private HandView handView;
    [SerializeField] private Transform drawPilePoint;
    [SerializeField] private Transform discardPilePoint;
    private const int MAX_HAND_SIZE = 10;

    private readonly List<Card> drawPile = new();
    private readonly List<Card> discardPile = new();
    private readonly List<Card> depletePile = new();
    private readonly List<Card> hand  = new();

    [SerializeField] private CardPileUI DrawCardPileUI;
    [SerializeField] private CardPileUI DiscardCardPileUI;
    [SerializeField] private CardPileUI DepleteCardPileUI;

    [SerializeField] private Camera captureCamera;


    void OnEnable()
    {
        ActionSystem.AttachPerformer<DrawCardsGA>(DrawCardsPerformer);
        ActionSystem.AttachPerformer<DiscardAllCardsGA>(DiscardAllCardsPerformer);
        ActionSystem.AttachPerformer<PlayCardGA>(PlayCardPerformer);
        ActionSystem.SubscribeReaction<EnemyTurnGA>(EnemyTurnPreReactions, ReactionTiming.PRE);
        ActionSystem.SubscribeReaction<EnemyTurnGA>(EnemyTurnPostReactions, ReactionTiming.POST );
    }
    void OnDisable()
    {
        ActionSystem.DetachPerformer<DrawCardsGA>();
        ActionSystem.DetachPerformer<DiscardAllCardsGA>();
        ActionSystem.DetachPerformer<PlayCardGA>();
        ActionSystem.UnSubscribeReaction<EnemyTurnGA>(EnemyTurnPreReactions, ReactionTiming.PRE);
        ActionSystem.UnSubscribeReaction<EnemyTurnGA>(EnemyTurnPostReactions, ReactionTiming.POST );
    }

    public void Setup(List<CardData> deckData)
    {
        Debug.Log("start setup");
        Debug.Log(deckData.Count);
        drawPile.Clear();
        discardPile.Clear();
        depletePile.Clear();
        hand.Clear();

        foreach(var cardData in deckData)
        {
            Debug.Log("start foreach");
            Card card = new(cardData);
            drawPile.Add(card);
        }
        UpdateCardPileUI();
    }
    // performers
    private IEnumerator DrawCardsPerformer(DrawCardsGA drawCardsGA)
    {
        for (int i = 0; i < drawCardsGA.Amount; i++)
        {
            if (hand.Count >= MAX_HAND_SIZE)
            {
                // TODO trigger note
                yield break;
            }

            if (drawPile.Count == 0)
            {
                RefillDeck();
            }

            if (drawPile.Count == 0)
            {
                yield break;
            }

            yield return DrawCard();
        }
    }
    // if card is void, deplete it instead of discarding
    private IEnumerator DiscardAllCardsPerformer(DiscardAllCardsGA discardAllCardsGA)
    {
        foreach (var card in hand)
        {
            CardView cardView = handView.RemoveCard(card);
            if(card.IsVoid)
            {
                yield return BurnCard(cardView, true);
            }
            else
            {
                yield return DiscardCard(cardView);
            }
        }
        hand.Clear();
    }
    private IEnumerator PlayCardPerformer(PlayCardGA playCardGA)
    {
        hand.Remove(playCardGA.Card);
        CardView cardView = handView.RemoveCard(playCardGA.Card);
        if(playCardGA.Card.IsDeplete)
        {
            yield return BurnCard(cardView, true, 3f);
        }
        else
        {
            yield return DiscardCard(cardView);
        }

        SpendManaGA spendManaGA = new(playCardGA.Card.Mana);
        ActionSystem.Instance.AddReaction(spendManaGA);

        if(playCardGA.Card.ManualTargetEffect != null)
        {
            PerformEffectGA performEffectGA = new(playCardGA.Card.ManualTargetEffect, new (){playCardGA.ManualTarget});
            ActionSystem.Instance.AddReaction(performEffectGA);
        }
        foreach(var effectWrapper in playCardGA.Card.OtherEffects)
        {
            List<CombatantView> targets = effectWrapper.TargetMode.GetTargets();
            PerformEffectGA performEffectGA = new(effectWrapper.Effect, targets);
            ActionSystem.Instance.AddReaction(performEffectGA);
        }
        // effects
    }

    // reactions
    private void EnemyTurnPreReactions(EnemyTurnGA enemyTurnGA)
    {
        DiscardAllCardsGA discardAllCardsGA = new();
        ActionSystem.Instance.AddReaction(discardAllCardsGA);
    }
    private void EnemyTurnPostReactions(EnemyTurnGA enemyTurnGA)
    {
        DrawCardsGA drawCardsGA = new(5);
        ActionSystem.Instance.AddReaction(drawCardsGA);
    }

    private IEnumerator DrawCard()
    {
        Card card = drawPile.Draw();
        UpdateCardPileUI();
        hand.Add(card);
        CardView cardView = CardViewCreator.Instance.CreateCardView(card, drawPilePoint.position, drawPilePoint.rotation);
        yield return handView.AddCard(cardView);
    }
    void RefillDeck()
    {
        // TODO add a wash algorithm
        drawPile.AddRange(discardPile);
        discardPile.Clear();
        UpdateCardPileUI();
    }
    private IEnumerator DiscardCard(CardView cardView)
    {
        discardPile.Add(cardView.Card);
        UpdateCardPileUI();
        cardView.transform.DOScale(Vector3.zero, 0.15f);
        Tween tween = cardView.transform.DOMove(discardPilePoint.position, 0.15f);
        yield return tween.WaitForCompletion();
        Destroy(cardView.gameObject);
    }
    private IEnumerator BurnCard(CardView cardView, bool addToDepletePile, float duration = 2f)
    {
        // if(addToDepletePile)
        // {
        //     depletePile.Add(cardView.Card);
        //     UpdateCardPileUI();
        // }
        // yield return cardView.BurnCardAnimation(duration);
        Destroy(cardView.gameObject);
        yield return null;
    }
    private void UpdateCardPileUI()
    {
        DrawCardPileUI.UpdateCardCountText(drawPile.Count);
        DiscardCardPileUI.UpdateCardCountText(discardPile.Count);
        DepleteCardPileUI.UpdateCardCountText(depletePile.Count);
    }
}
