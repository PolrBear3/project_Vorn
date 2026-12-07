using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class Skill_ConfigurationData
{
    [Space(10)]
    [SerializeField][Range(0, 10)] private int _maxActivationCount;
    public int maxActivationCount => _maxActivationCount;

    [SerializeField][Range(0, 10)] private int _activationDelayTurnCount;
    public int activationDelayTurnCount => _activationDelayTurnCount;

    [Space(10)]
    [SerializeField] private bool _includeCurrentTile;
    public bool includeCurrentTile => _includeCurrentTile;

    [SerializeField] private bool _duplicateTargeting;
    public bool duplicateTargeting => _duplicateTargeting;

    [Space(10)]
    [SerializeField][Range(0, 100)] private int _targetingCount;
    public int targetingCount => _targetingCount;


    // Activation Filters
    public bool On_ActivationDelay(int turnCount)
    {
        if (_activationDelayTurnCount <= 0) return false;
        return turnCount <= _activationDelayTurnCount;
    }

    public bool MaxCount_Activated(int currentActivationCount)
    {
        if (_maxActivationCount <= 0) return false;
        return currentActivationCount >= _maxActivationCount;
    }
}