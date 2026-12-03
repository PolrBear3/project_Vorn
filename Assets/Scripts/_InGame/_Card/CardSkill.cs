using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum CardSkillTrigger
{
    Place,
    PreUpdate,
    AfterUpdate,
    PreTargeting,
    AfterTargeting,
    HealthUpdate,
    Death
}

public enum CardSkillTarget
{
    CurrentTile,
    TargetingTile,
    TargetingTiles,
    InteractRangeTile,
    InteractRangeTiles
}

[System.Serializable]
public class CardSkill_TriggerData
{
    [SerializeField] private CardSkillTrigger _trigger;
    public CardSkillTrigger trigger => _trigger;

    [SerializeField] private CardSkillTarget _target;
    public CardSkillTarget target => _target;

    [Space(10)]
    [SerializeField] private CardSkill[] _cardSkills;
    public CardSkill[] cardSkills => _cardSkills;
}

[System.Serializable]
public class CardSkill_ConfigurationData : Skill_ConfigurationData
{
    [Space(10)]
    [SerializeField] private bool _includeCurrentTile;
    public bool includeCurrentTile => _includeCurrentTile;

    [SerializeField] private bool _duplicateTargeting;
    public bool duplicateTargeting => _duplicateTargeting;
}

public abstract class CardSkill : MonoBehaviour
{
    [Space(10)]
    [SerializeField] private CardSkill_ConfigurationData _configurationData;

    [Space(20)]
    [Tooltip("Condition for triggering the skill.")]
    [SerializeField] private ActivateCondition_ScrObj[] _currentTileConditions;

    [Tooltip("Condition for filtering skill trigger tiles.")]
    [SerializeField] private ActivateCondition_ScrObj[] _candidateTargetTileConditions;


    private Card _card;
    public Card card => _card;

    private CardSkill_RunTimeData _runTimeData = new();
    public CardSkill_RunTimeData runTimeData => _runTimeData;

    private CardSkillTrigger _currentTrigger;
    public CardSkillTrigger currentTrigger => _currentTrigger;

    private CardSkillTarget _currentTarget;
    public CardSkillTarget currentTarget => _currentTarget;


    // Targeting Datas
    public List<Tile> InteractRange_Tiles()
    {
        List<Tile> interactRangeTiles = GameManager.instance.tileManager.Distanced_Tiles(_card.placedTile, _card.data.currentData.interactRange);
        List<ActivateCondition_Data> interactRangeDatas = new();

        foreach (Tile tile in interactRangeTiles)
        {
            interactRangeDatas.Add(new(tile, tile.CurrentOccupant_Interactable()));
        }
        interactRangeTiles = CustomData_Utility.Conditions_ActivateAvailableTiles(interactRangeDatas, _candidateTargetTileConditions);

        if (_configurationData.includeCurrentTile) return interactRangeTiles;
        interactRangeTiles.Remove(_card.placedTile);

        return interactRangeTiles;
    }
    public List<Tile> CurrentTarget_Tiles()
    {
        List<Tile> currentTargetTiles = new();

        Tile placedTile = _card.placedTile;
        List<Tile> interactRangeTiles = InteractRange_Tiles();

        switch (_currentTarget)
        {
            case CardSkillTarget.CurrentTile:

                if (_configurationData.includeCurrentTile == false) break;
                if (CustomData_Utility.Conditions_ActivateAvailable(new(placedTile, card), _candidateTargetTileConditions) == false) break;

                currentTargetTiles.Add(placedTile);
                break;


            case CardSkillTarget.TargetingTile:

                Tile actionTargetingTile = _card.actionTargetingTile;

                if (actionTargetingTile == null) break;

                ActivateCondition_Data actionTargetingData = new(actionTargetingTile, actionTargetingTile.CurrentOccupant_Interactable());
                if (CustomData_Utility.Conditions_ActivateAvailable(actionTargetingData, _candidateTargetTileConditions) == false) break;

                currentTargetTiles.Add(actionTargetingTile);
                break;


            case CardSkillTarget.TargetingTiles:

                List<Tile> recentTargetingTiles = new(_card.tileTargeting.recentTargetingTiles);
                List<ActivateCondition_Data> racentTargetingDatas = new();

                foreach (Tile tile in recentTargetingTiles)
                {
                    racentTargetingDatas.Add(new(tile, tile.CurrentOccupant_Interactable()));
                }

                currentTargetTiles = CustomData_Utility.Conditions_ActivateAvailableTiles(racentTargetingDatas, _candidateTargetTileConditions);
                break;


            case CardSkillTarget.InteractRangeTile:

                int rangeTileCount = interactRangeTiles.Count;
                if (rangeTileCount <= 0) break;

                int randIndex = Random.Range(0, rangeTileCount);

                currentTargetTiles.Add(interactRangeTiles[randIndex]);
                break;


            case CardSkillTarget.InteractRangeTiles:

                currentTargetTiles = interactRangeTiles;
                break;
        }

        return currentTargetTiles;
    }

    public List<Tile> SpawnTarget_Tiles(int spawnCount)
    {
        if (spawnCount <= 0) return new();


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
            case CardSkillTarget.CurrentTile:

                if (currentTrigger == CardSkillTrigger.Death) return currentTargetTiles;

                currentTargetTiles.Remove(_card.placedTile);
                return currentTargetTiles;


            case CardSkillTarget.TargetingTile: return currentTargetTiles;


            case CardSkillTarget.TargetingTiles:

                for (int i = currentTargetTiles.Count - 1; i >= 0; i--)
                {
                    if (currentTargetTiles.Count <= spawnCount) break;
                    currentTargetTiles.RemoveAt(i);
                }
                return currentTargetTiles;


            case CardSkillTarget.InteractRangeTile:

                if (interactRangeTiles.Count <= 0) return interactRangeTiles;

                List<Tile> interactRangeTile = new()
                {
                    interactRangeTiles[UnityEngine.Random.Range(0, interactRangeTiles.Count)]
                };
                return interactRangeTile;


            case CardSkillTarget.InteractRangeTiles:

                int removeCount = interactRangeTiles.Count - Mathf.Min(spawnCount, interactRangeTiles.Count);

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
        List<Tile> nonOccupantTiles = new();

        for (int i = 0; i < filteringTiles.Count; i++)
        {
            Tile filteringTile = filteringTiles[i];

            if (filteringTile.CurrentOccupant_Interactable() == null) continue;
            nonOccupantTiles.Add(filteringTile);
        }
        return nonOccupantTiles;
    }

    public List<IInteractable> CurrentTarget_Interactables()
    {
        List<IInteractable> targetInteractables = new();


        List<Tile> interactRangeTiles = OccupantTiles(InteractRange_Tiles());
        List<Tile> currentTargetTiles = OccupantTiles(CurrentTarget_Tiles());


        switch (currentTarget)
        {
            case CardSkillTarget.TargetingTiles:

                foreach (Tile tile in currentTargetTiles)
                {
                    targetInteractables.Add(tile.CurrentOccupant_Interactable());
                }
                return targetInteractables;


            case CardSkillTarget.InteractRangeTile:

                int rangeTileCount = interactRangeTiles.Count;
                if (rangeTileCount <= 0) return targetInteractables;

                targetInteractables.Add(interactRangeTiles[Random.Range(0, rangeTileCount)].CurrentOccupant_Interactable());
                return targetInteractables;
        }


        foreach (Tile tile in currentTargetTiles)
        {
            targetInteractables.Add(tile.CurrentOccupant_Interactable());
        }
        return targetInteractables;
    }
    public List<IInteractable> CurrentTarget_Interactables(int targetingCount)
    {
        List<IInteractable> targetInteractables = new();
        if (targetingCount <= 0) return targetInteractables;


        List<Tile> interactRangeTiles = OccupantTiles(InteractRange_Tiles());
        List<Tile> currentTargetTiles = OccupantTiles(CurrentTarget_Tiles());


        switch (currentTarget)
        {
            case CardSkillTarget.TargetingTiles:

                for (int i = 0; i < currentTargetTiles.Count; i++)
                {
                    if (targetInteractables.Count >= targetingCount) break;
                    targetInteractables.Add(currentTargetTiles[i].CurrentOccupant_Interactable());
                }
                return targetInteractables;


            case CardSkillTarget.InteractRangeTile:

                if (interactRangeTiles.Count <= 0) return targetInteractables;

                targetInteractables.Add(interactRangeTiles[Random.Range(0, interactRangeTiles.Count)].CurrentOccupant_Interactable());
                return targetInteractables;


            case CardSkillTarget.InteractRangeTiles:

                bool duplicateTargeting = _configurationData.duplicateTargeting;

                if (duplicateTargeting == false)
                {
                    List<Tile> recentTargetingTiles = new(_card.tileTargeting.recentTargetingTiles);
                    foreach (Tile targetedTile in recentTargetingTiles)
                    {
                        interactRangeTiles.Remove(targetedTile);
                    }
                }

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
    public void Set_Data(Card card, CardSkillTrigger setTrigger, CardSkillTarget setTarget)
    {
        _card = card;

        _currentTrigger = setTrigger;
        _currentTarget = setTarget;
    }

    public IEnumerator Trigger_Skill()
    {
        if (_configurationData.On_ActivationDelay(_card.data.currentData.turnCount)) yield break;
        if (_configurationData.MaxCount_Activated(_runTimeData.activationCount)) yield break;

        if (CustomData_Utility.Conditions_ActivateAvailable(new(_card.placedTile, _card), _currentTileConditions) == false) yield break;

        _runTimeData.Track_ActivationCount();
        yield return Activate_Skill();
    }
    public abstract IEnumerator Activate_Skill();
}
