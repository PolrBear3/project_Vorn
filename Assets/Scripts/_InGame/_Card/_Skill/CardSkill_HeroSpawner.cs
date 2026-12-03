using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardSkill_HeroSpawner : CardSkill
{
    // CardSkill
    public override IEnumerator Activate_Skill()
    {
        GameManager manager = GameManager.instance;

        Hero_ScrObj selectedHero = manager.heroManager.data.selectedHero;
        if (selectedHero == null) yield break;

        Tile currentTile = card.placedTile;
        Vector2 spawnPosition = (Vector2)currentTile.transform.position + selectedHero.spawnOffset;

        GameObject spawnHeroObj = Instantiate(selectedHero.spawnPrefab, spawnPosition, Quaternion.identity);

        if (spawnHeroObj.TryGetComponent(out Hero spawnHero) == false)
        {
            Destroy(spawnHeroObj);
            yield break;
        }

        currentTile.Update_CurrentOccupant(null);
        currentTile.Update_CurrentOccupant(spawnHeroObj);

        spawnHero.Set_Data(selectedHero); // set data before tracking hero
        spawnHero.data.currentData.Track_VariantCount(card.data.currentData);

        manager.heroManager.Track_SpawnedHero(spawnHero);

        spawnHero.movement.Set_CurrentTile(currentTile);
        spawnHero.animator.Play_State(OccupantAnimation.Set);

        yield return null;
        while (spawnHero.animator.CurrentState_Playing()) yield return null;

        yield break;
    }
}