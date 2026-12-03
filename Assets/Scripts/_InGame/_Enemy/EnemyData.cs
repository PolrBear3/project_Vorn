using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class EnemyData
{
    private Enemy_ScrObj _enemyScrObj;
    public Enemy_ScrObj enemyScrObj => _enemyScrObj;

    private InteractionData _currentData;
    public InteractionData currentData => _currentData;


    private int _movementCoolTime;
    public int movementCoolTime => _movementCoolTime;

    private int _currentMovementCoolTime;
    public int currentMovementCoolTime => _currentMovementCoolTime;


    // New
    public EnemyData(Enemy_ScrObj setEnemy)
    {
        _enemyScrObj = setEnemy;
        _currentData = new(setEnemy.interactionData);

        _movementCoolTime = setEnemy.movementCoolTime;
        _currentMovementCoolTime = 0;
    }


    // Movement Data
    public void Update_MovementCoolTime(int updateValue)
    {
        _movementCoolTime = updateValue;
    }

    public bool Update_MovementAvailable()
    {
        if (_currentMovementCoolTime <= 0)
        {
            _currentMovementCoolTime = _movementCoolTime;
            return true;
        }

        _currentMovementCoolTime--;
        return false;
    }
}
