using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class CardSkill_HandUpdateData
{
    [Space(10)]
    [Tooltip("Adds or removes in _updateCards inspector order")]
    [SerializeField] private bool _isPrioritizedUpdate;
    public bool isPrioritizedUpdate => _isPrioritizedUpdate;

    [SerializeField][Range(0, 100)] private int _updateAmount;
    public int updateAmount => _updateAmount;

    [SerializeField] private Card_ScrObj[] _updateCards;
    public Card_ScrObj[] updateCards => _updateCards;
}

public class CardSkill_HandUpdate : CardSkill
{
    [Space(40)]
    [SerializeField] private CardSkill_HandUpdateData _addData;
    [SerializeField] private CardSkill_HandUpdateData _removeData;


    // CardSkill
    public override IEnumerator Activate_Skill()
    {
        AddUpdate();
        RemoveUpdate();

        yield break;
    }


    // Updates
    private void AddUpdate()
    {
        Card_ScrObj[] addCards = _addData.updateCards;

        int addCardsCount = addCards.Length;
        if (addCardsCount <= 0) return;

        HandInventory handInventory = GameManager.instance.handInventory;

        for (int i = 0; i < _addData.updateAmount; i++)
        {
            Card_ScrObj addCard = _addData.isPrioritizedUpdate ? addCards[Mathf.Min(i, addCardsCount - 1)] : addCards[Random.Range(0, addCardsCount)];
            if (handInventory.AddCard_toHand(new(addCard, true)) == null) return;
        }
    }

    private void RemoveUpdate()
    {
        Card_ScrObj[] removeCards = _removeData.updateCards;

        int removeCardsCount = removeCards.Length;
        if (removeCardsCount <= 0) return;

        HandInventory handInventory = GameManager.instance.handInventory;
        int removeAmount = _removeData.updateAmount;

        if (_removeData.isPrioritizedUpdate == false)
        {
            List<Card_ScrObj> currentRemoveCards = new();

            for (int i = 0; i < removeCardsCount; i++)
            {
                Card_ScrObj removeCard = removeCards[i];

                if (handInventory.Has_HandCard(removeCard) == false) continue;
                currentRemoveCards.Add(removeCard);
            }

            for (int i = 0; i < removeAmount; i++)
            {
                int currentRemoveCount = currentRemoveCards.Count;
                if (currentRemoveCount <= 0) return;

                Card_ScrObj removeCard = currentRemoveCards[Random.Range(0, currentRemoveCount)];
                handInventory.RemoveCard_fromHand(removeCard);

                if (handInventory.Has_HandCard(removeCard)) continue;
                currentRemoveCards.Remove(removeCard);
            }

            return;
        }

        for (int i = 0; i < removeCardsCount; i++)
        {
            Card_ScrObj removeCard = removeCards[i];

            int targetCardCount = handInventory.HandCard_Count(removeCard);
            if (targetCardCount <= 0) continue;

            for (int j = 0; j < targetCardCount; j++)
            {
                if (removeAmount <= 0) return;

                handInventory.RemoveCard_fromHand(removeCard);
                removeAmount--;
            }
        }
    }
}
