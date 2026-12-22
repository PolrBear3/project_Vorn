using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "New ScriptableObject/New Activate Condition/Health Modify Success Count")]
public class HealthModify_SuccessCount : ActivateCondition_ScrObj
{
    [Space(20)]
    [SerializeField] private bool _excludeEmptyModifications; // todo does this solve the problem?
    [SerializeField][Range(0, 100)] private int _successCount;


    // ActivateCondition_ScrObj
    public override bool Activate_Available(ActivateCondition_Data data)
    {
        IInteractable activatingInteractable = data.interactableSource;
        if (activatingInteractable == null) return false;

        List<int> datas = activatingInteractable.interactionDataUpdater.targetData.healthModifyHistoryValues;
        if (_excludeEmptyModifications == false) return datas.Count >= _successCount;

        int successCount = 0;

        for (int i = 0; i < datas.Count; i++)
        {
            if (datas[i] == 0) continue;
            successCount++;
        }
        return successCount >= _successCount;
    }
}