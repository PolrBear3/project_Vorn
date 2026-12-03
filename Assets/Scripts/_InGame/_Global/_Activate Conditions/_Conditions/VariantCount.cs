using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "New ScriptableObject/New Activate Condition/Variant Count")]
public class VariantCount : ActivateCondition_ScrObj
{
    [Space(20)]
    [SerializeField][Range(0, 100)] private int _targetCount;


    // ActivateCondition_ScrObj
    public override bool Activate_Available(ActivateCondition_Data data)
    {
        IInteractable activatingInteractable = data.interactableSource;
        if (activatingInteractable == null) return false;

        return activatingInteractable.interactionDataUpdater.targetData.variantCount >= _targetCount;
    }
}
