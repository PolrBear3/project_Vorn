using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardSkill_CardRemover : CardSkill
{
    [Space(40)]
    [SerializeField] private Card_ScrObj[] _targetCards;
    public Card_ScrObj[] targetCards => _targetCards;


    // data
    private List<Card> TargetTile_Cards()
    {
        List<Card> targetTileCards = new();

        if (_targetCards.Length <= 0)
        {
            targetTileCards.Add(card);
            return targetTileCards;
        }

        CardManager cardManager = GameManager.instance.cardManager;
        List<Tile> targetTiles = CurrentTarget_Tiles();

        for (int i = 0; i < targetTiles.Count; i++)
        {
            Tile tile = targetTiles[i];

            Card placedCard = cardManager.PlacedCard(tile);
            if (placedCard == null) continue;

            Card_ScrObj cardScrObj = placedCard.data.cardScrObj;
            for (int j = 0; j < _targetCards.Length; j++)
            {
                if (_targetCards[j] != cardScrObj) continue;

                targetTileCards.Add(placedCard);
                break;
            }
        }
        return targetTileCards;
    }


    // CardSkill
    public override IEnumerator Activate_Skill()
    {
        List<Card> removeCards = TargetTile_Cards();

        for (int i = removeCards.Count - 1; i >= 0; i--)
        {
            Card removeCard = removeCards[i];
            if (removeCard == null) continue;

            InteractionData_UpdateController dataController = removeCard.interactionDataUpdater;
            InteractionData data = dataController.targetData;

            data.Remove_State(InteractableState.Shield);
            data.Update_CurrentHealth(InteractableSource.Card, 0, out int modifiedValue);

            yield return dataController.Handle_StateUpdate();
            yield return dataController.Handle_HealthUpdate(modifiedValue);
        }
    }
}