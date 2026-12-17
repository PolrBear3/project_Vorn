using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardSkill_Spawner : CardSkill
{
    [Space(40)]
    [SerializeField] private bool _addToBuiltDeck;
    [SerializeField] private Card_ScrObj[] _spawnCards;


    private const float _spawnDelayTime = 0.4f;


    // data
    private Card_ScrObj SpawnCard()
    {
        int spawnCardsCount = _spawnCards.Length;

        if (spawnCardsCount <= 0) return null;
        return _spawnCards[Random.Range(0, spawnCardsCount)];
    }


    // CardSkill
    public override IEnumerator Activate_Skill()
    {
        GameManager manager = GameManager.instance;

        CardManager cardManager = manager.cardManager;
        DeckBuild_Data deckBuildData = manager.deckBuildManager.data;

        List<Tile> spawnTiles = SpawnTarget_Tiles();

        for (int i = 0; i < spawnTiles.Count; i++)
        {
            Card_ScrObj spawnCard = SpawnCard();
            if (spawnCard == null) continue;

            CardData spawnCardData = new(spawnCard, !_addToBuiltDeck);
            InteractionData interactionData = spawnCardData.currentData;

            interactionData.Track_VariantCount(card.data.currentData);
            interactionData.Track_TurnCount();

            Card placedCard = cardManager.PlaceCard_OnTile(spawnCardData, spawnTiles[i]);
            if (placedCard == null) continue;

            deckBuildData.AddCard_toBuiltDeck(_addToBuiltDeck ? spawnCard : null, 1);
            yield return new WaitForSeconds(_spawnDelayTime);
        }
    }
}