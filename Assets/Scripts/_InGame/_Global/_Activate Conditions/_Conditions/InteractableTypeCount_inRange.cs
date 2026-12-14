using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "New ScriptableObject/New Activate Condition/Interactable Type Count in Interact Range")]
public class InteractableTypeCount_inRange : ActivateCondition_ScrObj
{
    [Space(20)]
    [SerializeField][Range(0, 100)] private int _friendlyCount;
    [SerializeField][Range(0, 100)] private int _enemyCount;


    // ActivateCondition_ScrObj
    public override bool Activate_Available(ActivateCondition_Data data)
    {
        Tile currentTile = data.activatingTile;
        int interactRange = data.interactableSource.interactionDataUpdater.targetData.interactRange;

        return FriendlyCount_inRange(currentTile, interactRange) && EnemyCount_inRange(currentTile, interactRange);
    }


    // Data
    private bool FriendlyCount_inRange(Tile currentTile, int interactRange)
    {
        int friendlyCount = 0;

        GameManager manager = GameManager.instance;
        Tile heroTile = manager.heroManager.spawnedHero.movement.currentTile;

        friendlyCount += manager.tileManager.Distanced_Tiles(currentTile, interactRange).Contains(heroTile) ? 1 : 0;
        friendlyCount += manager.cardManager.DistanceRanged_PlacedCards(currentTile, interactRange).Count;

        return friendlyCount >= _friendlyCount;
    }

    private bool EnemyCount_inRange(Tile currentTile, int interactRange)
    {
        int enemyCount = GameManager.instance.enemyManager.DistanceRanged_Enemies(currentTile, interactRange).Count;
        return enemyCount >= _enemyCount;
    }
}