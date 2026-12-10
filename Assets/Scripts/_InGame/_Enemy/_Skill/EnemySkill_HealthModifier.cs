using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySkill_HealthModifier : EnemySkill
{
    [Space(40)]
    [SerializeField][Range(-100, 100)] private int _healthModifyValue;


    // EnemySkill
    public override IEnumerator Activate_Skill()
    {
        InteractionData currentCardData = enemy.data.currentData;
        List<IInteractable> targetInteractables = CurrentTargetCount_Interactables();

        for (int i = 0; i < targetInteractables.Count; i++)
        {
            InteractionData_UpdateController targetController = targetInteractables[i].interactionDataUpdater;
            InteractionData targetData = targetController.targetData;

            targetData.Update_CurrentHealth(targetData.currentHealth + _healthModifyValue, out int modifiedValue);
            currentCardData.Track_HealthModifyHistory(modifiedValue);

            yield return targetController.Handle_StateUpdate();
            yield return targetController.Handle_HealthUpdate(modifiedValue);
        }
        yield break;
    }
}