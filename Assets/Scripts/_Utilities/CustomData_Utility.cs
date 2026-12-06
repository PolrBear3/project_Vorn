using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class CustomData_Utility
{
    public static bool Conditions_ActivateAvailable(ActivateCondition_Data data, ActivateCondition_ScrObj[] conditions)
    {
        if (conditions.Length <= 0) return true;

        for (int i = 0; i < conditions.Length; i++)
        {
            ActivateCondition_ScrObj condition = conditions[i];

            if (condition == null) continue;
            if (condition.Activate_Available(data)) continue;

            return false;
        }
        return true;
    }
    public static List<Tile> Conditions_ActivateAvailableTiles(List<ActivateCondition_Data> datas, ActivateCondition_ScrObj[] conditions)
    {
        List<Tile> availableTiles = new();

        for (int i = 0; i < datas.Count; i++)
        {
            ActivateCondition_Data data = datas[i];

            if (Conditions_ActivateAvailable(data, conditions) == false) continue;
            availableTiles.Add(data.activatingTile);
        }
        return availableTiles;
    }
}
