using System;
using System.Collections;
using System.Collections.Generic;
using UnityEditor.SceneManagement;
using UnityEngine;

public class EnemyManager : MonoBehaviour, ISubscriptionHandler
{
    private EnemyManager_Data _data = new();  // for save & load
    public EnemyManager_Data data => _data;

    private List<Enemy> _spawnedEnemies = new();
    public List<Enemy> spawnedEnemies => _spawnedEnemies;


    [Space(20)]
    [SerializeField] private ToolTip _enemyHoverToolTip;


    // MonoBehaviour
    private void Awake()
    {
        EventBus_GlobalController.Register(this);
        EventBus_GlobalController.Register(EventBus.AwakeLoad, Subscribe_All);
    }

    private void OnDestroy()
    {
        UnSubscribe_All();

        EventBus_GlobalController.UnRegister(this);
        EventBus_GlobalController.UnRegister(Subscribe_All);
    }


    // ISubscriptionHandler
    public void Subscribe_All()
    {
        GameManager manager = GameManager.instance;

        StageManager stageManager = manager.stageManager;
        EventBus_Controller endTurnBus = stageManager.endTurnEventBus;

        stageManager.setStageEventBus.Register(1, Spawn_CurrentSpawnData);

        endTurnBus.Register(3, Run_EnemyActions);
        endTurnBus.Register(3, Update_SpawnData);
        endTurnBus.Register(3, Spawn_CurrentSpawnData);

        endTurnBus.Register(StageEnemies_Cleared);
        stageManager.endStageEventBus.Register(StageEnemies_NotCleared);

        manager.tileManager.tileHoverEventBus.Register(0, Hover_Enemy);
        endTurnBus.OnSequentialDelayFinish += Hover_Enemy;

        endTurnBus.Register(0, _enemyHoverToolTip.UnToggle);
        endTurnBus.Register(0, UnToggle_EnemyStats);
    }

    public void UnSubscribe_All()
    {
        // from Set_Data
        GameManager manager = GameManager.instance;

        StageManager stageManager = manager.stageManager;
        EventBus_Controller endTurnBus = stageManager.endTurnEventBus;

        stageManager.setStageEventBus.UnRegister(Spawn_CurrentSpawnData);

        endTurnBus.UnRegister(Run_EnemyActions);
        endTurnBus.UnRegister(Update_SpawnData);
        endTurnBus.UnRegister(Spawn_CurrentSpawnData);

        endTurnBus.UnRegister(StageEnemies_Cleared);
        stageManager.endStageEventBus.UnRegister(StageEnemies_NotCleared);

        manager.tileManager.tileHoverEventBus.UnRegister(Hover_Enemy);
        endTurnBus.OnSequentialDelayFinish -= Hover_Enemy;

        endTurnBus.UnRegister(_enemyHoverToolTip.UnToggle);
        endTurnBus.UnRegister(UnToggle_EnemyStats);
    }


    // Data
    private Enemy Spawned_Enemy(Tile targetTile)
    {
        for (int i = 0; i < _spawnedEnemies.Count; i++)
        {
            Enemy enemy = _spawnedEnemies[i];

            if (enemy.movement.currentTile != targetTile) continue;
            return enemy;
        }
        return null;
    }
    public List<Enemy> DistanceRanged_Enemies(Tile pivotTile, int distance)
    {
        Vector2 pivotTilePos = pivotTile.data.position;
        List<Enemy> enemies = new(_spawnedEnemies);

        for (int i = enemies.Count - 1; i >= 0; i--)
        {
            if (Utility.Chebyshev_Distance(pivotTilePos, enemies[i].movement.currentTile.data.position) <= distance) continue;
            enemies.RemoveAt(i);
        }
        return enemies;
    }

    public bool StageEnemies_NotCleared()
    {
        StageData currentStageData = GameManager.instance.stageManager.stageMap.data.Current_StageData();

        return currentStageData != null && _spawnedEnemies.Count > 0;
    }
    private bool StageEnemies_Cleared()
    {
        return StageEnemies_NotCleared() == false;
    }


    // Spawn
    private Enemy Spawn(Enemy_ScrObj spawnEnemy, Tile spawnTile)
    {
        if (spawnEnemy == null || spawnTile == null) return null;
        Vector2 spawnPos = (Vector2)spawnTile.transform.position + spawnEnemy.spawnOffset;

        GameObject enemyObj = Instantiate(spawnEnemy.spawnPrefab, spawnPos, Quaternion.identity);
        enemyObj.transform.SetParent(transform);

        spawnTile.Update_CurrentOccupant(enemyObj);

        if (enemyObj.TryGetComponent(out Enemy spawnedEnemy) == false)
        {
            Destroy(enemyObj);
            return null;
        }
        _spawnedEnemies.Add(spawnedEnemy);

        spawnedEnemy.Set_Data(spawnEnemy);
        spawnedEnemy.movement.Set_CurrentTile(spawnTile);
        spawnedEnemy.animator.Play_State(OccupantAnimation.Set);

        return spawnedEnemy;
    }

    public IEnumerator DelaySpawn(Enemy_ScrObj spawnEnemy, Tile spawnTile, InteractionData rootData)
    {
        Enemy enemy = Spawn(spawnEnemy, spawnTile);
        if (enemy == null) yield break;

        enemy.data.currentData.Track_VariantCount(rootData);

        yield return null;
        while (enemy.animator.CurrentState_Playing()) yield return null;

        yield return enemy.spawnSkillBus.RunSequential_DelayBusEvents();
    }
    public IEnumerator DelaySpawn(Enemy_ScrObj spawnEnemy, Tile spawnTile)
    {
        yield return DelaySpawn(spawnEnemy, spawnTile, null);
    }


    private IEnumerator Update_SpawnData()
    {
        if (_spawnedEnemies.Count > 0) yield break;

        StageMap_Data stageMapData = GameManager.instance.stageManager.stageMap.data;

        StageData currentStageData = stageMapData.Current_StageData();
        if (currentStageData == null) yield break;

        if (currentStageData.Update_EnemySpawnData() && EdgeSpawn_Tiles().Count > 0) yield break;
        stageMapData.Complete_CurrentStageData();
    }

    private List<Tile> EdgeSpawn_Tiles()
    {
        List<Tile> edgedSpawnTiles = GameManager.instance.tileManager.Edged_Tiles();

        for (int i = edgedSpawnTiles.Count - 1; i >= 0; i--)
        {
            if (edgedSpawnTiles[i].currentOccupant == null) continue;
            edgedSpawnTiles.RemoveAt(i);
        }
        return edgedSpawnTiles;
    }
    private IEnumerator Sequential_DelaySpawn(Enemy_SpawnData spawnData)
    {
        List<Enemy_ScrObj> spawnEnemies = spawnData.Spawn_Enemies();
        List<Tile> edgedSpawnTiles = EdgeSpawn_Tiles();

        for (int i = 0; i < spawnEnemies.Count; i++)
        {
            if (edgedSpawnTiles.Count <= 0) yield break;

            Tile spawnTile = edgedSpawnTiles[UnityEngine.Random.Range(0, edgedSpawnTiles.Count)];
            edgedSpawnTiles.Remove(spawnTile);

            yield return DelaySpawn(spawnEnemies[i], spawnTile);
        }
    }

    private IEnumerator Spawn_CurrentSpawnData()
    {
        if (_spawnedEnemies.Count > 0) yield break;

        StageData currentStageData = GameManager.instance.stageManager.stageMap.data.Current_StageData();
        if (currentStageData == null) yield break;

        Enemy_SpawnData spawnData = currentStageData.Current_EnemySpawnData();
        if (spawnData == null) yield break;

        yield return Sequential_DelaySpawn(spawnData);
    }


    // Hover
    private List<Tile> Enemy_InteractRangeTiles(Enemy targetEnemy)
    {
        if (targetEnemy == null) return null;

        Tile currentTile = targetEnemy.movement.currentTile;
        int interactRange = targetEnemy.data.currentData.interactRange;

        List<Tile> interactRangeTiles = GameManager.instance.tileManager.Distanced_Tiles(currentTile, interactRange);
        interactRangeTiles.Remove(currentTile);

        return interactRangeTiles;
    }

    private void Indicate_EnemyCurrentTile(Enemy hoverEnemy)
    {
        Tile indicateTargetTile = hoverEnemy.TargetTile();
        if (indicateTargetTile == null) return;

        indicateTargetTile.indicatorAnimController.Play_State(UIAnimation.Restricted);
    }
    private void Indicate_EnemyTiles(Enemy targetEnemy)
    {
        if (targetEnemy == null) return;
        List<Tile> indicateTiles = Enemy_InteractRangeTiles(targetEnemy);

        foreach (Tile tile in indicateTiles)
        {
            tile.indicatorAnimController.Play_State(UIAnimation.Toggle);
        }
        Indicate_EnemyCurrentTile(targetEnemy);
    }

    private void ToggleEnemy_StatIndications(Enemy toggleEnemy)
    {
        foreach (Enemy enemy in _spawnedEnemies)
        {
            bool isHoveringEnemy = enemy == toggleEnemy;

            enemy.healthBar.Toggle_ValueBox(isHoveringEnemy);

            HealthModify_Indicator modifyIndicator = enemy.modifyIndicator;
            modifyIndicator.gameObject.SetActive(isHoveringEnemy);

            if (isHoveringEnemy == false) continue;
            modifyIndicator.Update_ModifyValue(enemy.data.currentData.healthModifyValue);
        }
    }
    private void UnToggle_EnemyStats()
    {
        foreach (Enemy enemy in _spawnedEnemies)
        {
            enemy.healthBar.Toggle_ValueBox(false);
            enemy.modifyIndicator.gameObject.SetActive(false);
        }
    }

    private void Hover_Enemy()
    {
        GameManager manager = GameManager.instance;

        StageManager stageManager = manager.stageManager;

        if (stageManager.endTurnEventBus.DelayBus_Running()) return;
        if (stageManager.stageMap.Stage_NotSelected()) return;

        TileManager tileManager = manager.tileManager;
        Tile hoveringTile = tileManager.hoveringTile;

        Enemy hoveringEnemy = Spawned_Enemy(hoveringTile);
        ToggleEnemy_StatIndications(hoveringEnemy);

        if (hoveringTile == null || hoveringTile.currentOccupant == null)
        {
            tileManager.Reset_TileIndicators();
            _enemyHoverToolTip.Toggle(false);

            return;
        }

        if (hoveringEnemy == null) return;
        Indicate_EnemyTiles(hoveringEnemy);

        // ToolTip
        if (manager.cursor.draggingCard != null) return;

        CharacterScrObj enemyScrObj = hoveringEnemy.data.enemyScrObj;

        _enemyHoverToolTip.ToggleOn_CursorPoint(true);
        _enemyHoverToolTip.Update_Contents(enemyScrObj.toolTipBaseSprite, null, enemyScrObj.characterName, enemyScrObj.characterDescription);
    }


    // Target Tiles (Codex Version)
    // todo does this version search for condition tiles first then taunt?
    private int TargetTile_PathDistance(Tile startingTile, Tile targetTile)
    {
        TileManager tileManager = GameManager.instance.tileManager;
        if (targetTile.currentOccupant == null)
        {
            int distance = tileManager.PathFind_RouteTiles(startingTile, targetTile).Count;
            return distance > 0 ? distance : int.MaxValue;
        }

        int closestDistance = int.MaxValue;
        foreach (Tile approachTile in tileManager.PivotSurrounding_Tiles(targetTile))
        {
            if (approachTile == startingTile) return 0;
            if (approachTile.currentOccupant != null) continue;

            int distance = tileManager.PathFind_RouteTiles(startingTile, approachTile).Count;
            if (distance > 0 && distance < closestDistance) closestDistance = distance;
        }
        return closestDistance;
    }
    private void AssignClosest_TargetTiles(List<Enemy> availableEnemies, List<Tile> targetTiles, bool checkConditions, Dictionary<Enemy, Tile> assignedDatas, HashSet<Tile> assignedTiles)
    {
        // Calculate each eligible pair once, then reserve the closest pairs first.
        List<(Enemy enemy, Tile tile, int distance)> pairs = new();
        foreach (Enemy enemy in availableEnemies)
        {
            if (checkConditions && enemy.targetTileConditions.Length <= 0) continue;

            foreach (Tile tile in targetTiles)
            {
                if (tile == null || tile == enemy.movement.currentTile || assignedTiles.Contains(tile)) continue;

                IInteractable target = tile.CurrentOccupant_Interactable();
                if (target != null && target.interactionDataUpdater.targetData.currentHealth <= 0) continue;
                if (checkConditions && CustomData_Utility.Conditions_ActivateAvailable(
                    new(tile, target), enemy.targetTileConditions) == false) continue;

                int distance = TargetTile_PathDistance(enemy.movement.currentTile, tile);
                if (distance == int.MaxValue) continue;
                pairs.Add((enemy, tile, distance));
            }
        }

        // Stable tie-breaking follows enemy order, then target-tile order.
        while (pairs.Count > 0)
        {
            int closestIndex = 0;
            for (int i = 1; i < pairs.Count; i++)
            {
                if (pairs[i].distance < pairs[closestIndex].distance) closestIndex = i;
            }

            var closest = pairs[closestIndex];
            assignedDatas.Add(closest.enemy, closest.tile);
            assignedTiles.Add(closest.tile);
            availableEnemies.Remove(closest.enemy);
            pairs.RemoveAll(pair => pair.enemy == closest.enemy || pair.tile == closest.tile);
        }
    }

    public Dictionary<Enemy, Tile> Enemy_TileTargeting_Datas()
    {
        Dictionary<Enemy, Tile> assignedDatas = new();
        List<Enemy> availableEnemies = new(_spawnedEnemies);
        availableEnemies.RemoveAll(enemy => enemy == null || enemy.movement.currentTile == null ||
            enemy.data.currentData.currentHealth <= 0);

        GameManager manager = GameManager.instance;
        List<Tile> tauntTiles = new();
        foreach (Card card in manager.cardManager.placedCards)
        {
            if (card == null || card.placedTile == null || card.data.currentData.currentHealth <= 0) continue;
            if (card.data.currentData.Has_State(InteractableState.Taunt) == false) continue;
            tauntTiles.Add(card.placedTile);
        }

        HashSet<Tile> assignedTiles = new();

        // swap order for preference:
        AssignClosest_TargetTiles(availableEnemies, tauntTiles, false, assignedDatas, assignedTiles); // taunt
        AssignClosest_TargetTiles(availableEnemies, manager.tileManager.tiles, true, assignedDatas, assignedTiles); // condition

        return assignedDatas;
    }


    // Actions
    private IEnumerator Run_EnemyActions()
    {
        Hero currentHero = GameManager.instance.heroManager.spawnedHero;
        if (currentHero != null && currentHero.data.currentData.currentHealth <= 0) yield break;

        List<Enemy> actionEnemies = new(_spawnedEnemies);

        for (int i = actionEnemies.Count - 1; i >= 0; i--)
        {
            Enemy enemy = actionEnemies[i];
            if (enemy == null) continue;

            yield return enemy.Run_EndTurnActions();
        }

        yield break;
    }
}