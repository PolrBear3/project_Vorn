using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class ActivateCondition_Data
{
    private Tile _activatingTile;
    public Tile activatingTile => _activatingTile;

    private IInteractable _interactableSource;
    public IInteractable interactableSource => _interactableSource;


    public ActivateCondition_Data(Tile activatingTile, IInteractable interactable)
    {
        _activatingTile = activatingTile;
        _interactableSource = interactable;
    }
}

public abstract class ActivateCondition_ScrObj : ScriptableObject
{
    public abstract bool Activate_Available(ActivateCondition_Data data);
}