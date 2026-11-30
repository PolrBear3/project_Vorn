using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "New ScriptableObject/New Activate Condition/is Interactable")]
public class Allow_Interactable : ActivateCondition_ScrObj
{
    [Space(20)]
    [SerializeField] private bool _isHero;

    [Space(10)]
    [SerializeField] private Card_ScrObj[] _cards;
    [SerializeField] private Enemy_ScrObj[] _enemies;


    // ActivateCondition_ScrObj
    public override bool Activate_Available(Tile activatingTile)
    {
        IInteractable activatingInteractable = activatingTile.CurrentOccupant_Interactable();
        if (activatingInteractable == null) return false;

        bool heroMatch = _isHero && activatingInteractable is Hero;
        return heroMatch || CardMatch(activatingInteractable) || EnemyMatch(activatingInteractable);
    }


    // Data
    private bool CardMatch(IInteractable interactable)
    {
        if (_cards.Length <= 0) return true;
        if (interactable is not Card card) return false;

        Card_ScrObj placedCard = card.data.cardScrObj;

        for (int i = 0; i < _cards.Length; i++)
        {
            if (placedCard == _cards[i]) return true;
        }
        return false;
    }
    private bool EnemyMatch(IInteractable interactable)
    {
        if (_enemies.Length <= 0) return true;
        if (interactable is not Enemy enemy) return false;

        Enemy_ScrObj spawnedEnemy = enemy.data.enemyScrObj;

        for (int i = 0; i < _enemies.Length; i++)
        {
            if (spawnedEnemy == _enemies[i]) return true;
        }
        return false;
    }
}
