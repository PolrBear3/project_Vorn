using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "New ScriptableObject/New Activate Condition/Recent Health Modified Threshold")]
public class RecentHealthModified_Threshold : ActivateCondition_ScrObj
{
    [Space(20)]
    [SerializeField] private InteractableSource _targetSource;
    [SerializeField][Range(-100, 100)] private int _thresholdValue;


    // ActivateCondition_ScrObj
    public override bool Activate_Available(ActivateCondition_Data data)
    {
        IInteractable activatingInteractable = data.interactableSource;
        if (activatingInteractable == null) return false;

        InteractionData interactableData = activatingInteractable.interactionDataUpdater.targetData;
        HealthModification_SourceData recentModifiedData = interactableData.HealthModifiedHistory_ModificationValue(0);

        if (recentModifiedData == null) return false;
        if (_targetSource != InteractableSource.Unkown && recentModifiedData.source != _targetSource) return false;

        int recentHealthModifiedValue = recentModifiedData.modificationValue;

        if (_thresholdValue < 0 && recentHealthModifiedValue <= _thresholdValue) return true;
        if (_thresholdValue > 0 && recentHealthModifiedValue >= _thresholdValue) return true;

        return false;
    }
}
