using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardSkill_DeckDraw : CardSkill
{
    // CardSkill
    public override IEnumerator Activate_Skill()
    {
        HandInventory handInventory = GameManager.instance.handInventory;
        yield return handInventory.DrawCard(configurationData.targetingCount);
    }
}