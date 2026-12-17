using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySkill_CardSpawner : EnemySkill
{
    [Space(20)]
    [SerializeField] private Card_ScrObj[] _spawnCards;


    // data
    private Card_ScrObj SpawnCard()
    {
        int spawnCardsCount = _spawnCards.Length;

        if (spawnCardsCount <= 0) return null;
        return _spawnCards[Random.Range(0, spawnCardsCount)];
    }


    // EnemySkill
    public override IEnumerator Activate_Skill()
    {
        List<Tile> spawnTiles = SpawnTarget_Tiles();

        for (int i = 0; i < spawnTiles.Count; i++)
        {
            Card spawnCard = GameManager.instance.cardManager.PlaceCard_OnTile(new(SpawnCard(), true, enemy), spawnTiles[i]);
            InteractionData interactionData = spawnCard.data.currentData;

            interactionData.Track_VariantCount(enemy.data.currentData);
            interactionData.Track_TurnCount();
        }
        yield break;
    }
}
