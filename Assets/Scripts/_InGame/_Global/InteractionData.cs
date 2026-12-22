using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum InteractableSource
{
    Unkown,
    Hero,
    Card,
    Enemy,
    Environment
}

public enum InteractableState
{
    Taunt,
    Shield,
    Frozen,
    Stealth,
    Silenced
}

public interface IInteractable
{
    InteractionData_UpdateController interactionDataUpdater { get; }
}

[System.Serializable]
public class HealthModification_SourceData
{
    private InteractableSource _source;
    public InteractableSource source => _source;

    private int _modificationValue;
    public int modificationValue => _modificationValue;

    public HealthModification_SourceData(InteractableSource source, int value)
    {
        _source = source;
        _modificationValue = value;
    }
}

[System.Serializable]
public class InteractionData
{
    // Spawn Variant Count
    [ES3Serializable] private int _variantCount;
    public int variantCount => _variantCount;


    // End Turn Count
    [ES3Serializable] private int _turnCount;
    public int turnCount => _turnCount;


    // This Health
    [SerializeField][ES3Serializable][Range(0, 100)] private int _maxHealth;
    public int maxHealth => _maxHealth;

    [ES3Serializable] private int _currentHealth;
    public int currentHealth => _currentHealth;

    [ES3Serializable] private List<HealthModification_SourceData> _healthModifiedHistoryDatas = new();
    public List<HealthModification_SourceData> healthModifiedHistoryDatas => _healthModifiedHistoryDatas;


    // States
    [SerializeField] private InteractableState[] _setStates;

    /// <summary>
    /// added state & end turn count
    /// </summary>
    [ES3Serializable] private Dictionary<InteractableState, int> _stateDatas = new();
    public Dictionary<InteractableState, int> stateDatas => _stateDatas;


    // Other Health Modify
    [Space(10)]
    [SerializeField][ES3Serializable][Range(-100, 100)] private int _healthModifyValue;
    public int healthModifyValue => _healthModifyValue;

    [ES3Serializable] private List<int> _healthModifyHistoryValues = new();
    public List<int> healthModifyHistoryValues => _healthModifyHistoryValues;


    // Interaction
    [Space(10)]
    [SerializeField][ES3Serializable][Range(0, 10)] private int _interactRange;
    public int interactRange => _interactRange;

    [SerializeField][ES3Serializable][Range(0, 10)] private int _targetSelectCount;
    public int targetSelectCount => _targetSelectCount;


    /// <summary>
    /// maxHealth, currentHealth
    /// </summary>
    public Action<int, int> OnHealthUpdate;
    /// <summary>
    /// modified value
    /// </summary>
    public Action<int> OnHealthModifiedUpdate;
    /// <summary>
    /// updated value
    /// </summary>
    public Action<int> OnHealthModifyValueUpdate;
    /// <summary>
    /// updated state
    /// </summary>
    public Action<InteractableState> OnStateUpdate;


    // New
    public InteractionData(InteractionData newData)
    {
        _variantCount = 0;
        _turnCount = newData._turnCount;

        _maxHealth = newData._maxHealth;
        _currentHealth = _maxHealth;

        _healthModifiedHistoryDatas = new(newData._healthModifiedHistoryDatas);

        _setStates = newData._setStates;

        for (int i = 0; i < _setStates.Length; i++)
        {
            Add_State(_setStates[i]);
        }

        _healthModifyValue = newData._healthModifyValue;
        _healthModifyHistoryValues = new(newData._healthModifyHistoryValues);

        _interactRange = newData._interactRange;
        _targetSelectCount = newData._targetSelectCount;
    }


    // Data
    public Dictionary<string, object> DescriptionFormats()
    {
        Dictionary<string, object> datas = new()
        {
            { "healOrDamage", _healthModifyValue > 0 ? "heal" : "damage"},
            { "healthModifyValue", (_healthModifyValue > 0 ? "+" : "") + _healthModifyValue },
            { "interactRange", _interactRange },
            { "targetSelectCount", _targetSelectCount }
        };
        return datas;
    }


    public void Track_VariantCount(InteractionData rootData)
    {
        if (rootData == null) return;

        _variantCount = rootData.variantCount + 1;
    }
    public void Track_TurnCount()
    {
        _turnCount++;
    }

    public void Update_InteractRange(int updateRange)
    {

    }
    public void Update_TargetSelectCount(int updateCount)
    {

    }


    // This Health Modified
    public bool Update_MaxHealth(int newValue, out int modifiedValue)
    {
        newValue = Mathf.Max(_currentHealth, newValue);
        modifiedValue = newValue - _maxHealth;

        if (modifiedValue == 0 && newValue > 0) return false;

        _maxHealth = newValue;

        OnHealthModifiedUpdate?.Invoke(modifiedValue);
        OnHealthUpdate?.Invoke(_maxHealth, _currentHealth);

        return true;
    }
    public bool Update_CurrentHealth(InteractableSource source, int newValue, out int modifiedValue)
    {
        newValue = Mathf.Min(newValue, _maxHealth);
        modifiedValue = newValue - _currentHealth;

        if (modifiedValue == 0)
        {
            _healthModifiedHistoryDatas.Add(new(source, 0));
            return false;
        }

        if (_currentHealth > 0 && modifiedValue < 0 && Remove_State(InteractableState.Shield))
        {
            modifiedValue = 0;
            _healthModifiedHistoryDatas.Add(new(source, modifiedValue));

            return false;
        }

        _currentHealth = newValue;
        _healthModifiedHistoryDatas.Add(new(source, modifiedValue));

        OnHealthModifiedUpdate?.Invoke(modifiedValue);
        OnHealthUpdate?.Invoke(_maxHealth, _currentHealth);

        return true;
    }


    public HealthModification_SourceData HealthModifiedHistory_ModificationValue(int dataIndex)
    {
        if (_healthModifiedHistoryDatas == null) return null;

        int dataCount = _healthModifiedHistoryDatas.Count;
        if (dataCount <= 0) return null;

        int index = Mathf.Clamp(dataIndex, 0, dataCount - 1);
        return _healthModifiedHistoryDatas[dataCount - 1 - index];
    }

    public int Overall_HealthModifiedValue()
    {
        int overallValue = 0;

        foreach (HealthModification_SourceData data in _healthModifiedHistoryDatas)
        {
            overallValue += data.modificationValue;
        }
        return overallValue;
    }
    public int Overall_HealthModifiedValue(InteractableSource source)
    {
        int overallValue = 0;

        for (int i = 0; i < _healthModifiedHistoryDatas.Count; i++)
        {
            HealthModification_SourceData data = _healthModifiedHistoryDatas[i];
            if (data.source != source) continue;

            overallValue += data.modificationValue;
        }
        return overallValue;
    }


    // Ohter Health Modify
    public void Update_HealthModifyValue(int updateValue)
    {
        _healthModifyValue = updateValue;
        OnHealthModifyValueUpdate?.Invoke(_healthModifyValue);
    }
    public int HealthModifyHistory_Value(int dataIndex)
    {
        if (_healthModifyHistoryValues == null) return 0;

        int dataCount = _healthModifyHistoryValues.Count;
        if (dataCount <= 0) return 0;

        int index = Mathf.Clamp(dataIndex, 0, dataCount - 1);
        return _healthModifyHistoryValues[dataCount - 1 - index];
    }


    // State
    /// <returns> 
    /// true if add successful
    /// </returns>
    public bool Add_State(InteractableState stateToUpdate)
    {
        int endTurnCount = GameManager.instance.stageManager.endTurnCount;

        if (_stateDatas.ContainsKey(stateToUpdate))
        {
            _stateDatas[stateToUpdate] = endTurnCount;
            return false;
        }

        _stateDatas.Add(stateToUpdate, endTurnCount);
        OnStateUpdate?.Invoke(stateToUpdate);

        return true;
    }
    /// <returns> 
    /// true if remove successful
    /// </returns>
    public bool Remove_State(InteractableState stateToRemove)
    {
        if (_stateDatas.ContainsKey(stateToRemove) == false) return false;

        _stateDatas.Remove(stateToRemove);
        OnStateUpdate?.Invoke(stateToRemove);

        return true;
    }

    public bool Has_State(InteractableState stateToSearch)
    {
        return _stateDatas.ContainsKey(stateToSearch);
    }
    public bool Has_State(InteractableState stateToSearch, out int addedTurnCount)
    {
        addedTurnCount = 0;
        if (Has_State(stateToSearch) == false) return false;

        addedTurnCount = _stateDatas[stateToSearch];
        return true;
    }
}
