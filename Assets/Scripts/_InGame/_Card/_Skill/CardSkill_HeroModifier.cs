using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardSkill_HeroModifier : CardSkill
{
    [Space(40)]
    [Space(10)]
    [SerializeField][Range(-100, 100)] private int _maxManaModifyValue;
    [SerializeField][Range(-100, 100)] private int _currentManaModifyValue;

    [Space(10)]
    [SerializeField][Range(-10, 10)] private int _movementManaMultiplyModifyValue;


    // CardSkill
    public override IEnumerator Activate_Skill()
    {
        List<IInteractable> currentTargetInteractables = CurrentTarget_Interactables();

        foreach (IInteractable interactable in currentTargetInteractables)
        {
            ModifyHero();
        }
        yield break;
    }


    // Hero Update
    private void ModifyHero()
    {
        Hero spawnedHero = GameManager.instance.heroManager.spawnedHero;
        if (spawnedHero == null) return;

        HeroData heroData = spawnedHero.data;

        heroData.Update_MaxManaCount(heroData.maxManaCount + _maxManaModifyValue);
        heroData.Update_CurrentManaCount(heroData.currentManaCount + _currentManaModifyValue);
        heroData.Modify_MovementMana_MultiplyValue(_movementManaMultiplyModifyValue);
    }
}
