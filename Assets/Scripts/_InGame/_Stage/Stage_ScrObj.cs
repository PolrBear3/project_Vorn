using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum StageType { Battle, Event }

public abstract class Stage_ScrObj : ScriptableObject
{
    public abstract StageType stageType { get; }


    [Space(20)]
    [SerializeField] private Sprite _stageIcon;
    public Sprite stageIcon => _stageIcon;

    [SerializeField] private string _stageName;
    public string stageName => _stageName;
}