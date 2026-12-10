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

    [SerializeField] private bool _enemyTargetingAvailable;
    public bool enemyTargetingAvailable => _enemyTargetingAvailable;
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
        Tile currentTile = _enemy.movement.currentTile;
        int interactRange = _enemy.data.currentData.interactRange;

        List<Tile> interactRangeTiles = GameManager.instance.tileManager.Distanced_Tiles(currentTile, interactRange);
        List<ActivateCondition_Data> interactRangeDatas = new();

        foreach (Tile tile in interactRangeTiles)
        {
            interactRangeDatas.Add(new(tile, tile.CurrentOccupant_Interactable()));
        }
        interactRangeTiles = CustomData_Utility.Conditions_ActivateAvailableTiles(interactRangeDatas, _candidateTargetTileConditions);

        return interactRangeTiles;
    }

    public List<Tile> CurrentTarget_Tiles()
    {
        List<Tile> targetTiles = new();
        Tile currentTile = _enemy.movement.currentTile;


        switch (_currentTarget)
        {
            case EnemySkillTarget.CurrentTile:

                if (CustomData_Utility.Conditions_ActivateAvailable(new(currentTile, _enemy), _candidateTargetTileConditions) == false) break;

                targetTiles.Add(currentTile);
                break;


            case EnemySkillTarget.DamagingTargetTile:

                Tile damagingTile = _enemy.damagingTile;

                if (damagingTile == null) break;

                ActivateCondition_Data damagingData = new(damagingTile, damagingTile.CurrentOccupant_Interactable());
                if (CustomData_Utility.Conditions_ActivateAvailable(damagingData, _candidateTargetTileConditions) == false) break;

                targetTiles.Add(damagingTile);
                break;


            case EnemySkillTarget.InteractRangeTiles: return InteractRange_Tiles();
        }
        return targetTiles;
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


        switch (currentTarget)
        {
            case EnemySkillTarget.CurrentTile:

                if (currentTrigger == EnemySkillTrigger.Death) return currentTargetTiles;

                currentTargetTiles.Remove(enemy.movement.currentTile);
                return currentTargetTiles;


            case EnemySkillTarget.DamagingTargetTile: return currentTargetTiles;


            case EnemySkillTarget.InteractRangeTiles:

                int maxSpawnCount = Mathf.Min(_configurationData.targetingCount, interactRangeTiles.Count);

                for (int i = 0; i < maxSpawnCount; i++)
                {
                    int randIndex = UnityEngine.Random.Range(0, interactRangeTiles.Count);
                    interactRangeTiles.RemoveAt(randIndex);
                }
                return interactRangeTiles;
        }

        return new();
    }

    public List<IInteractable> CurrentTarget_Interactables()
    {
        List<Tile> interactRangeTiles = InteractRange_Tiles();
        List<IInteractable> interactables = new();

        /*
        for (int i = interactRangeTiles.Count - 1; i >= 0; i--)
        {
            IInteractable interactable = interactRangeTiles[i].CurrentOccupant_Interactable();
            if (interactable != null && (interactable is not Enemy || _includeEnemies)) continue;

            interactRangeTiles.RemoveAt(i);
        }
        if (_duplicateTargeting == false) interactRangeTiles.Remove(enemy.damagingTile);

        int rangeTileCount = interactRangeTiles.Count;
        if (rangeTileCount <= 0) return interactables;

        foreach (Tile tile in interactRangeTiles)
        {
            interactables.Add(tile.CurrentOccupant_Interactable());
        }
        */
        return interactables;
    }
    public List<IInteractable> CurrentTargetCount_Interactables()
    {
        List<IInteractable> targets = new();
        List<IInteractable> rangedInteractables = CurrentTarget_Interactables();

        /*
        switch (currentTarget)
        {
            case EnemySkillTarget.CurrentTile:

                if (_includeEnemies == false) return targets;

                targets.Add(enemy);
                return targets;


            case EnemySkillTarget.DamagingTargetTile:

                Tile damagingTile = enemy.damagingTile;
                if (damagingTile == null) return targets;

                IInteractable damagaingInteractable = damagingTile.CurrentOccupant_Interactable();

                if (damagaingInteractable == null) return targets;
                if (damagaingInteractable is Enemy && _includeEnemies == false) return targets;

                targets.Add(damagaingInteractable);
                return targets;


            case EnemySkillTarget.InteractRangeTiles:

                for (int i = 0; i < configurationData.activationCoolTime; i++)
                {
                    if (rangedInteractables.Count <= 0) break;

                    int randIndex = Random.Range(0, rangedInteractables.Count);
                    targets.Add(rangedInteractables[randIndex]);

                    if (_duplicateTargeting) continue;
                    rangedInteractables.RemoveAt(randIndex);
                }
                return targets;
        }
        */

        return targets;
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
