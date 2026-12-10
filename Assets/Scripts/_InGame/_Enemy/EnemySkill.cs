using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum EnemySkillTrigger
{
    Spawn,
    PreMovement,
    AfterMovement,
    PreDamaging,
    AfterDamaging,
    HealthUpdate,
    Death
}

public enum EnemySkillTarget
{
    CurrentTile,
    DamagingTargetTile,
    InteractRangeTiles
}

[System.Serializable]
public class EnemySkill_TriggerData
{
    [SerializeField] private EnemySkillTrigger _trigger;
    public EnemySkillTrigger trigger => _trigger;

    [SerializeField] private EnemySkillTarget _target;
    public EnemySkillTarget target => _target;

    [Space(10)]
    [SerializeField] private EnemySkill[] _enemySkills;
    public EnemySkill[] enemySkills => _enemySkills;
}

[System.Serializable]
public class EnemySkill_ConfigurationData : Skill_ConfigurationData
{
    [Space(10)]
    [SerializeField][Range(0, 10)] private int _activationCoolTime;
    public int activationCoolTime => _activationCoolTime;
}

public abstract class EnemySkill : MonoBehaviour
{
    [Space(10)]
    [SerializeField] private EnemySkill_ConfigurationData _configurationData;
    public EnemySkill_ConfigurationData configurationData => _configurationData;

    [Space(20)]
    [Tooltip("Condition for triggering the skill.")]
    [SerializeField] private ActivateCondition_ScrObj[] _triggerConditions;

    [Tooltip("Condition for filtering skill trigger tiles.")]
    [SerializeField] private ActivateCondition_ScrObj[] _candidateTargetTileConditions;


    private Enemy _enemy;
    public Enemy enemy => _enemy;

    private EnemySkill_RunTimeData _runTimeData = new();
    public EnemySkill_RunTimeData runTimeData => _runTimeData;

    private EnemySkillTrigger _currentTrigger;
    public EnemySkillTrigger currentTrigger => _currentTrigger;

    private EnemySkillTarget _currentTarget;
    public EnemySkillTarget currentTarget => _currentTarget;


    // EnemySkillTarget
    public List<Tile> InteractRange_Tiles()
    {
        Tile currentTile = enemy.movement.currentTile;

        List<Tile> interactRangeTiles = GameManager.instance.tileManager.Distanced_Tiles(currentTile, enemy.data.currentData.interactRange);
        List<ActivateCondition_Data> interactRangeDatas = new();

        foreach (Tile tile in interactRangeTiles)
        {
            interactRangeDatas.Add(new(tile, tile.CurrentOccupant_Interactable()));
        }
        interactRangeTiles = CustomData_Utility.Conditions_ActivateAvailableTiles(interactRangeDatas, _candidateTargetTileConditions);

        if (_configurationData.includeCurrentTile) return interactRangeTiles;
        interactRangeTiles.Remove(currentTile);

        return interactRangeTiles;
    }
    public List<Tile> CurrentTarget_Tiles()
    {
        List<Tile> currentTargetTiles = new();

        Tile currentTile = enemy.movement.currentTile;
        List<Tile> interactRangeTiles = InteractRange_Tiles();

        switch (_currentTarget)
        {
            case EnemySkillTarget.CurrentTile:

                if (_configurationData.includeCurrentTile == false) break;
                if (CustomData_Utility.Conditions_ActivateAvailable(new(currentTile, enemy), _candidateTargetTileConditions) == false) break;

                currentTargetTiles.Add(currentTile);
                break;


            case EnemySkillTarget.DamagingTargetTile:

                Tile actionTargetingTile = enemy.damagingTile;
                if (actionTargetingTile == null) break;

                ActivateCondition_Data actionTargetingData = new(actionTargetingTile, actionTargetingTile.CurrentOccupant_Interactable());
                if (CustomData_Utility.Conditions_ActivateAvailable(actionTargetingData, _candidateTargetTileConditions) == false) break;

                currentTargetTiles.Add(actionTargetingTile);
                break;


            case EnemySkillTarget.InteractRangeTiles:

                currentTargetTiles = interactRangeTiles;
                break;
        }

        return currentTargetTiles;
    }


    public List<Tile> SpawnTarget_Tiles()
    {
        List<Tile> currentTargetTiles = CurrentTarget_Tiles();
        for (int i = currentTargetTiles.Count - 1; i >= 0; i--)
        {
            if (currentTargetTiles[i].currentOccupant == null) continue;
            currentTargetTiles.RemoveAt(i);
        }

        List<Tile> interactRangeTiles = InteractRange_Tiles();
        for (int i = interactRangeTiles.Count - 1; i >= 0; i--)
        {
            if (interactRangeTiles[i].currentOccupant == null) continue;
            interactRangeTiles.RemoveAt(i);
        }

        int targetingCount = _configurationData.targetingCount;
        targetingCount = targetingCount <= 0 ? currentTargetTiles.Count : targetingCount;


        switch (currentTarget)
        {
            case EnemySkillTarget.CurrentTile:

                if (currentTrigger == EnemySkillTrigger.Death) return currentTargetTiles;

                currentTargetTiles.Remove(enemy.movement.currentTile);
                return currentTargetTiles;


            case EnemySkillTarget.DamagingTargetTile: return currentTargetTiles;


            case EnemySkillTarget.InteractRangeTiles:

                int removeCount = interactRangeTiles.Count - Mathf.Min(targetingCount, interactRangeTiles.Count);

                for (int i = 0; i < removeCount; i++)
                {
                    int randIndex = Random.Range(0, interactRangeTiles.Count);
                    interactRangeTiles.RemoveAt(randIndex);
                }
                return interactRangeTiles;
        }

        return new();
    }

    private List<Tile> OccupantTiles(List<Tile> filteringTiles)
    {
        List<Tile> occupantTiles = new();

        for (int i = 0; i < filteringTiles.Count; i++)
        {
            Tile filteringTile = filteringTiles[i];

            if (filteringTile.CurrentOccupant_Interactable() == null) continue;
            occupantTiles.Add(filteringTile);
        }
        return occupantTiles;
    }
    public List<IInteractable> CurrentTarget_Interactables()
    {
        List<IInteractable> targetInteractables = new();

        List<Tile> interactRangeTiles = OccupantTiles(InteractRange_Tiles());
        List<Tile> currentTargetTiles = OccupantTiles(CurrentTarget_Tiles());

        int targetingCount = _configurationData.targetingCount;
        targetingCount = targetingCount <= 0 ? currentTargetTiles.Count : targetingCount;


        switch (currentTarget)
        {
            case EnemySkillTarget.InteractRangeTiles:

                bool duplicateTargeting = _configurationData.duplicateTargeting;

                if (duplicateTargeting == false) interactRangeTiles.Remove(enemy.damagingTile);

                for (int i = 0; i < targetingCount; i++)
                {
                    if (interactRangeTiles.Count <= 0) return targetInteractables;

                    int randIndex = Random.Range(0, interactRangeTiles.Count);
                    targetInteractables.Add(interactRangeTiles[randIndex].CurrentOccupant_Interactable());

                    if (duplicateTargeting) continue;
                    interactRangeTiles.RemoveAt(randIndex);
                }

                return targetInteractables;
        }


        foreach (Tile tile in currentTargetTiles)
        {
            targetInteractables.Add(tile.CurrentOccupant_Interactable());
        }
        return targetInteractables;
    }


    // Main
    public void Set_Data(Enemy enemy, EnemySkillTrigger setTrigger, EnemySkillTarget setTarget)
    {
        _enemy = enemy;

        _currentTrigger = setTrigger;
        _currentTarget = setTarget;

        _runTimeData.Update_ActivationCoolTime(_configurationData.activationCoolTime);
    }

    public IEnumerator Trigger_Skill()
    {
        if (_configurationData.On_ActivationDelay(_enemy.data.currentData.turnCount)) yield break;
        if (_configurationData.MaxCount_Activated(_runTimeData.activationCount)) yield break;

        Tile currentTile = _enemy.movement.currentTile;
        if (CustomData_Utility.Conditions_ActivateAvailable(new(currentTile, currentTile.CurrentOccupant_Interactable()), _triggerConditions) == false) yield break;

        if (_runTimeData.On_ActivationCoolTime(_configurationData.activationCoolTime)) yield break;
        _runTimeData.Track_ActivationCount();

        yield return Activate_Skill();
    }
    public abstract IEnumerator Activate_Skill();
}
