using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[System.Serializable]
public class StageCount_Probability
{
    [SerializeField][Range(0, 100)] private int[] _stageCountWeights;

    public int WeightRandom_StageCount()
    {
        if (_stageCountWeights.Length <= 0) return 0;

        int totalWeight = 0;
        for (int i = 0; i < _stageCountWeights.Length; i++)
        {
            totalWeight += _stageCountWeights[i];
        }
        if (totalWeight <= 0) return 0;

        int randWeight = Random.Range(0, totalWeight);
        for (int i = 0; i < _stageCountWeights.Length; i++)
        {
            if (randWeight < _stageCountWeights[i]) return i;
            randWeight -= _stageCountWeights[i];
        }
        return 0;
    }
}

[System.Serializable]
public class LevelSet_StagesData
{
    [SerializeField] private Stage_ScrObj[] _setStages;
    [SerializeField][Range(0, 3)] private int _fixedMaxStageCount;

    public int Fixed_MaxStageCount()
    {
        return Mathf.Max(1, _fixedMaxStageCount);
    }

    public List<Stage_ScrObj> SetAvailable_Stages()
    {
        List<Stage_ScrObj> setStages = new();

        for (int i = 0; i < _setStages.Length; i++)
        {
            setStages.Add(_setStages[i]);
        }
        return setStages;
    }
    public List<Stage_ScrObj> SetAvailable_Stages(StageType stageType)
    {
        List<Stage_ScrObj> setStages = new();

        for (int i = 0; i < _setStages.Length; i++)
        {
            Stage_ScrObj stage = _setStages[i];

            if (stage.stageType != stageType) continue;
            setStages.Add(_setStages[i]);
        }
        return setStages;
    }

    public Stage_ScrObj Random_SetAvailableStage()
    {
        int setStageCount = _setStages.Length;
        if (setStageCount <= 0) return null;

        return _setStages[UnityEngine.Random.Range(0, setStageCount)];
    }
}

public class StageMap_Manager : MonoBehaviour, ISaveLoadable, ISubscriptionHandler
{
    [Space(20)]
    [SerializeField] private UIPanel_ToggleController _mapToggleController;
    public UIPanel_ToggleController maptoggleController => _mapToggleController;

    [Space(20)]
    [SerializeField] private StageMap_Icon[] _icons;
    [SerializeField] private Sprite _hiddenStageIconSprite;

    [Space(20)]
    [SerializeField] private Image _playerIcon;
    [SerializeField][Range(0, 10)] private float _playerIconPositionUpdateDuration;

    [Space(20)]
    [SerializeField] private LevelSet_StagesData[] _levelSetStageDatas;

    [SerializeField] private StageCount_Probability[] _ifPreviousStageCountIs; // index + 1 is previous level stage count
    [SerializeField] private StageCount_Probability[] _ifPreviousEventCountIs; // index is previous event stage count


    private const int _maxStagePerLevel = 3;

    private StageMap_Data _data;
    public StageMap_Data data => _data;


    // MonoBehaviour
    private void Awake()
    {
        EventBus_GlobalController.Register(this);
        EventBus_GlobalController.Register(EventBus.AwakeLoad, Subscribe_All);

        EventBus_GlobalController.Register(EventBus.StartLoad, ToggleMenu);
    }

    private void OnDestroy()
    {
        UnSubscribe_All();

        EventBus_GlobalController.UnRegister(this);
        EventBus_GlobalController.UnRegister(Subscribe_All);

        EventBus_GlobalController.UnRegister(ToggleMenu);
    }


    // ISubscriptionHandler
    public void Subscribe_All()
    {
        GameManager manager = GameManager.instance;

        manager.deckBuildManager.deckUpdateCompleteBus.Register(0, ToggleMenu);

        manager.stageManager.setStageEventBus.Register(Stage_NotSelected);
        manager.handInventory.drawCardFromDeck.Register(Stage_NotSelected);

        TileManager tileManager = manager.tileManager;

        tileManager.tileHoverEventBus.Register(Stage_NotSelected);
        tileManager.tileSelectEventBus.Register(Stage_NotSelected);
    }

    public void UnSubscribe_All()
    {
        GameManager manager = GameManager.instance;

        manager.deckBuildManager.deckUpdateCompleteBus.UnRegister(ToggleMenu);

        manager.stageManager.setStageEventBus.UnRegister(Stage_NotSelected);
        manager.handInventory.drawCardFromDeck.UnRegister(Stage_NotSelected);

        TileManager tileManager = manager.tileManager;

        tileManager.tileHoverEventBus.UnRegister(Stage_NotSelected);
        tileManager.tileSelectEventBus.UnRegister(Stage_NotSelected);
    }


    // ISaveLoadable
    public void Save_Data()
    {
        ES3.Save("StageMap_Manager/StageMap_Data", _data, SaveKeys.GamePlayFile);
    }

    public void Load_Data()
    {
        if (ES3.KeyExists("StageMap_Manager/StageMap_Data", SaveKeys.GamePlayFile) == false)
        {
            Set_NewData();
            return;
        }
        _data = ES3.Load<StageMap_Data>("StageMap_Manager/StageMap_Data", SaveKeys.GamePlayFile);
    }


    // Data
    private int Available_StageCount(List<StageData> targetDatas)
    {
        int count = 0;

        for (int i = 0; i < targetDatas.Count; i++)
        {
            if (targetDatas[i] == null) continue;
            count++;
        }
        return count;
    }
    private int StageType_Count(List<StageData> targetDatas, StageType targetType)
    {
        int count = 0;

        for (int i = 0; i < targetDatas.Count; i++)
        {
            StageData data = targetDatas[i];
            if (data == null) continue;

            if (targetType != targetDatas[i].stage.stageType) continue;
            count++;
        }
        return count;
    }


    private void AddRandomStages_toTargetData(List<StageData> targetData, List<Stage_ScrObj> addStages, int addAmount)
    {
        if (targetData == null || addStages == null) return;

        for (int i = 0; i < addAmount; i++)
        {
            if (addStages.Count <= 0) return;
            int randStageIndex = UnityEngine.Random.Range(0, addStages.Count);

            targetData.Add(new(addStages[randStageIndex]));
            addStages.RemoveAt(randStageIndex);
        }
    }
    private List<StageData> NewRun_StageDatas(LevelSet_StagesData newLevelStageDatas, int totalStageCount, int eventStageCount)
    {
        List<StageData> newRunDatas = new();

        List<Stage_ScrObj> eventStages = newLevelStageDatas.SetAvailable_Stages(StageType.Event);
        AddRandomStages_toTargetData(newRunDatas, eventStages, eventStageCount);

        List<Stage_ScrObj> battleStages = newLevelStageDatas.SetAvailable_Stages(StageType.Battle);
        AddRandomStages_toTargetData(newRunDatas, battleStages, totalStageCount - newRunDatas.Count);

        // duplicate stage fill
        List<Stage_ScrObj> availableStages = newLevelStageDatas.SetAvailable_Stages();
        AddRandomStages_toTargetData(newRunDatas, availableStages, totalStageCount - newRunDatas.Count);

        // empty stage fill
        for (int i = 0; i < _maxStagePerLevel; i++)
        {
            if (newRunDatas.Count >= _maxStagePerLevel) break;
            newRunDatas.Add(null);
        }

        // shuffle
        for (int i = 0; i < newRunDatas.Count; i++)
        {
            StageData tempData = newRunDatas[i];
            int randIndex = UnityEngine.Random.Range(i, newRunDatas.Count);

            newRunDatas[i] = newRunDatas[randIndex];
            newRunDatas[randIndex] = tempData;
        }
        return newRunDatas;
    }

    private List<List<StageData>> NewRun_StageDatas_byLevel()
    {
        int levelCount = _levelSetStageDatas.Length;
        if (levelCount <= 0) return null;

        List<List<StageData>> generatedDatas = new();
        int previousStageCount = 1;

        for (int i = 0; i < levelCount; i++)
        {
            LevelSet_StagesData levelSetStagesData = _levelSetStageDatas[i];

            int randStageCount = _ifPreviousStageCountIs[previousStageCount - 1].WeightRandom_StageCount() + 1; // index + 1 level stage count
            randStageCount = Mathf.Clamp(randStageCount, 1, levelSetStagesData.Fixed_MaxStageCount()); // set available stage count

            int previousLevelEventCount = generatedDatas.Count > 0 ? StageType_Count(generatedDatas[i - 1], StageType.Event) : 0;

            int randEventStageCount = _ifPreviousEventCountIs[previousLevelEventCount].WeightRandom_StageCount(); // set event stage count
            randEventStageCount = Mathf.Min(randEventStageCount, randStageCount);

            List<StageData> newStageDatas = NewRun_StageDatas(levelSetStagesData, randStageCount, randEventStageCount); // combine set stages
            previousStageCount = Available_StageCount(newStageDatas);

            generatedDatas.Add(newStageDatas); // add to level
        }
        return generatedDatas;
    }
    private void Assign_HiddenStates_toStageDatas(List<List<StageData>> levelStageDatas)
    {
        for (int i = 0; i < levelStageDatas.Count; i++)
        {
            List<StageData> stageDatas = levelStageDatas[i];
            List<int> candidateIndexes = new();

            for (int j = 0; j < stageDatas.Count; j++)
            {
                if (stageDatas[j] == null) continue;
                candidateIndexes.Add(j);
            }

            if (candidateIndexes.Count <= 1) continue;
            int hideCount = Random.Range(0, stageDatas.Count - 1);

            for (int j = 0; j < hideCount; j++)
            {
                int candidateIndex = Random.Range(0, candidateIndexes.Count);
                int hideStageIndex = candidateIndexes[candidateIndex];

                stageDatas[hideStageIndex].Hide_Stage();
                candidateIndexes.RemoveAt(candidateIndex);
            }
        }
    }

    private void Set_NewData()
    {
        List<List<StageData>> newStageDatas = NewRun_StageDatas_byLevel();
        Assign_HiddenStates_toStageDatas(newStageDatas);

        _data = new(newStageDatas);

        List<StageData> startingStageDatas = _data.TargetLevel_StageDatas(0, false);
        StageData startingStage = startingStageDatas[UnityEngine.Random.Range(0, startingStageDatas.Count)];

        if (_data.TargetStage_onCurrentLevel(startingStage, out int levelStageIndex) == false) return;
        _data.Update_CurrentLevel_StageIndex(levelStageIndex);
    }


    public bool Is_BattleStage()
    {
        StageData currentStageData = _data.Current_StageData();
        if (currentStageData == null) return false;

        return currentStageData.stage is BattleStage_ScrObj;
    }

    public bool Is_EventStage(out EventStage_ScrObj currentEventStage)
    {
        StageData currentStageData = _data.Current_StageData();

        currentEventStage = null;

        if (currentStageData == null) return false;
        if (currentStageData.stage is not EventStage_ScrObj eventStage) return false;

        currentEventStage = eventStage;
        return true;
    }
    public bool Is_EventStage()
    {
        return Is_EventStage(out EventStage_ScrObj _);
    }


    // Menu
    public bool Selecting_Stage()
    {
        return _mapToggleController.toggled;
    }
    public bool Stage_NotSelected()
    {
        if (_data == null) return false;
        return _data.stageSelected == false;
    }

    public void ToggleMenu()
    {
        bool toggle =
            Stage_NotSelected() &&
            _data.FinalLevel_Complete() == false &&
            GameManager.instance.deckBuildManager.data.DeckUpdate_NotComplete() == false;

        _mapToggleController.Toggle(toggle);
        if (toggle == false) return;

        Update_MapIconVisuals();
        Update_PlayerIcon_Visual();
        Update_PlayerIcon_Position();
    }


    // Stage Map Icon
    private bool Target_StageData_IconIndex(StageData targetData, out int iconIndex)
    {
        iconIndex = 0;

        List<StageData> updateDatas = _data.StageDatas(true);
        if (updateDatas == null || updateDatas.Count <= 0) return false;

        for (int i = 0; i < updateDatas.Count; i++)
        {
            if (targetData != updateDatas[i]) continue;

            iconIndex = i;
            return true;
        }
        return false;
    }

    private void Update_MapIconVisuals()
    {
        if (_data == null) return;

        List<StageData> updateDatas = _data.StageDatas(true);
        if (updateDatas == null || updateDatas.Count <= 0) return;

        for (int i = 0; i < _icons.Length; i++)
        {
            StageMap_Icon icon = _icons[i];
            StageData dataToUpdate = i < updateDatas.Count ? updateDatas[i] : null;

            bool stageAvailable = dataToUpdate != null & dataToUpdate?.stage != null;
            icon.image.color = stageAvailable ? Color.white : Color.clear;

            if (stageAvailable == false) continue;

            Sprite iconSprite = dataToUpdate.stage.stageIcon;
            icon.image.sprite = iconSprite != null && dataToUpdate.hidden == false ? iconSprite : _hiddenStageIconSprite;

            if (_data.TargetStage_onCurrentLevel(dataToUpdate, out int _))
            {
                icon.Update_UnlockVisuals(true);
                continue;
            }

            icon.Toggle_HoverLock(true);

            if (dataToUpdate.stageCompleted || _data.TargetStage_CurrentLevel(dataToUpdate) > _data.currentLevel)
            {
                icon.Update_CompletedState();
                continue;
            }
            icon.Update_UnlockVisuals(false);
        }
    }
    public IEnumerator SelectStage_byMapIcon(StageMap_Icon selectedIcon)
    {
        if (Stage_NotSelected() == false) yield break;

        GameManager manager = GameManager.instance;
        if (manager.deckBuildManager.data.DeckUpdate_NotComplete()) yield break;

        List<StageData> currentStageDatas = _data.StageDatas(true);

        for (int i = 0; i < _icons.Length; i++)
        {
            if (selectedIcon != _icons[i]) continue;

            StageData selectedData = currentStageDatas[i];

            if (selectedData == null) yield break;
            if (_data.TargetStage_onCurrentLevel(selectedData, out int levelStageIndex) == false) yield break;

            List<StageData> currentLevelDatas = _data.TargetLevel_StageDatas(_data.currentLevel, false);
            foreach (StageData data in currentLevelDatas)
            {
                if (Target_StageData_IconIndex(data, out int iconIndex) == false) continue;
                _icons[iconIndex].Toggle_HoverLock(true);
            }

            _data.Update_CurrentLevel_StageIndex(levelStageIndex);
            selectedData.Update_QueueEvents();

            yield return Update_PlayerIcon_Position(selectedData);
            manager.Continue_GamePlay();

            yield break;
        }
    }


    // Player Icon
    private void Update_PlayerIcon_Visual()
    {
        Hero_ScrObj selectedHero = GameManager.instance.heroManager.data.selectedHero;
        if (selectedHero == null) return;

        _playerIcon.sprite = selectedHero.stageMapIconSprite;
    }

    private void Update_PlayerIcon_Position()
    {
        List<StageData> previousLevelDatas = _data.TargetLevel_StageDatas(_data.currentLevel - 1, true);

        for (int i = 0; i < previousLevelDatas.Count; i++)
        {
            StageData previousData = previousLevelDatas[i];

            if (previousData == null || previousData.stageCompleted == false) continue;
            if (Target_StageData_IconIndex(previousData, out int previousIconIndex) == false) continue;

            _playerIcon.transform.SetParent(_icons[previousIconIndex].playerIconAnchor);
            _playerIcon.rectTransform.anchoredPosition = Vector2.zero;

            return;
        }
    }
    private IEnumerator Update_PlayerIcon_Position(StageData updatedStageData)
    {
        _playerIcon.transform.SetParent(_mapToggleController.togglePanelRect);

        if (Target_StageData_IconIndex(updatedStageData, out int iconIndex) == false) yield break;
        StageMap_Icon destinationIcon = _icons[iconIndex];

        LeanTween.move(_playerIcon.gameObject, destinationIcon.playerIconAnchor.position, _playerIconPositionUpdateDuration);
        while (LeanTween.isTweening(_playerIcon.rectTransform)) yield return null;
    }
}
