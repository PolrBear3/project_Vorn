using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "New ScriptableObject/New Activate Condition/Variant Count")]
public class VariantCount : ActivateCondition_ScrObj
{
    [Space(20)]
    [SerializeField][Range(0, 100)] private int _activateCount;
    [SerializeField][Range(0, 100)] private int _restrictCount;


    // ActivateCondition_ScrObj

    // todo activate count: the variant count it needs to reach to activate, restrict count: activate restrict count when reached
    public override bool Activate_Available(ActivateCondition_Data data)
    {
        IInteractable activatingInteractable = data.interactableSource;
        if (activatingInteractable == null) return false;

        int currentVariantCount = activatingInteractable.interactionDataUpdater.targetData.variantCount;

        if (currentVariantCount < _activateCount) return false;
        return _restrictCount <= 0 || currentVariantCount < _restrictCount;
    }
}