using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "New ScriptableObject/New Activate Condition/Health Modified Success Count")]
public class HealthModified_SuccessCount : ActivateCondition_ScrObj
{
    [Space(20)]
    [SerializeField][Range(-100, 100)] private int _successValue;


    // ActivateCondition_ScrObj
    public override bool Activate_Available(Tile activatingTile)
    {
        IInteractable activatingInteractable = activatingTile.CurrentOccupant_Interactable();
        if (activatingInteractable == null) return false;

        InteractionData interactableData = activatingInteractable.interactionDataUpdater.targetData;
        if (interactableData.currentHealth <= 0) return false;

        int recentHealthModifiedValue = interactableData.HealthModifiedHistory_DataValue(0);

        if (_successValue < 0 && recentHealthModifiedValue <= _successValue) return true;
        if (_successValue > 0 && recentHealthModifiedValue >= _successValue) return true;

        return false;
    }
}
