using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySkill_HealthModify_ValueUpdate : EnemySkill
{
    [Space(40)]
    [SerializeField][Range(-100, 100)] private int _updateValue;


    // CardSkill
    public override IEnumerator Activate_Skill()
    {
        List<IInteractable> targetInteractables = CurrentTarget_Interactables();

        for (int i = 0; i < targetInteractables.Count; i++)
        {
            InteractionData targetData = targetInteractables[i].interactionDataUpdater.targetData;
            targetData.Update_HealthModifyValue(targetData.healthModifyValue + _updateValue);
        }
        yield break;
    }
}
