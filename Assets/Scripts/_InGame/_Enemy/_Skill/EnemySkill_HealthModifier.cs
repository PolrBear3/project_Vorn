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
        InteractionData enemyData = enemy.data.currentData;
        List<IInteractable> targetInteractables = CurrentTarget_Interactables();

        for (int i = 0; i < targetInteractables.Count; i++)
        {
            InteractionData_UpdateController targetController = targetInteractables[i].interactionDataUpdater;
            InteractionData targetData = targetController.targetData;

            int modifyValue = _healthModifyValue != 0 ? _healthModifyValue : enemyData.healthModifyValue;

            targetData.Update_CurrentHealth(InteractableSource.Enemy, targetData.currentHealth + modifyValue, out int modifiedValue);
            enemyData.healthModifyHistoryValues.Add(modifiedValue);

            yield return targetController.Handle_StateUpdate();
            yield return targetController.Handle_HealthUpdate(modifiedValue);
        }
        yield break;
    }
}