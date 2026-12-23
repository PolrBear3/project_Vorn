using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InteractionData_UpdateController : MonoBehaviour
{
    [Space(20)]
    [SerializeField] private Animator_Controller[] _healthUpdateAnimators;

    [Space(20)]
    [SerializeField] private SpriteRenderer _stateUpdateRenderer;
    [SerializeField] private Animator_Controller[] _stateUpdateAnimators;

    [Space(10)]
    [SerializeField] private Color _stealthColor;

    [Space(20)]
    [SerializeField] private bool _preserveAfterDeath;


    private InteractionData _targetData;
    public InteractionData targetData => _targetData;


    private EventBus_Controller _healthUpdateActionBus = new();
    public EventBus_Controller healthUpdateActionBus => _healthUpdateActionBus;

    private EventBus_Controller _deathUpdateActionBus = new();
    public EventBus_Controller deathUpdateActionBus => _deathUpdateActionBus;

    public Action OnDeathDataUpdate;


    // Data
    public void Set_Data(InteractionData targetData)
    {
        if (targetData == null) return;
        _targetData = targetData;
    }


    // Animator_Controller
    public bool CurrentAnimatorState_Playing()
    {
        for (int i = 0; i < _healthUpdateAnimators.Length; i++)
        {
            if (_healthUpdateAnimators[i].CurrentState_Playing()) return true;
        }
        return false;
    }
    private void Play_AnimatorState(string animState)
    {
        if (animState == null) return;

        for (int i = 0; i < _healthUpdateAnimators.Length; i++)
        {
            _healthUpdateAnimators[i].Play_State(animState);
        }
    }


    // Health
    public IEnumerator Handle_HealthUpdate(int healthModifyValue)
    {
        if (this == null || _targetData == null) yield break;

        int currentHealth = _targetData.currentHealth;

        if (currentHealth <= 0 || healthModifyValue != 0)
        {
            Play_AnimatorState(currentHealth <= 0 || healthModifyValue < 0 ? OccupantAnimation.Damaged : OccupantAnimation.Healed);

            yield return null;
            while (CurrentAnimatorState_Playing()) yield return null;
        }

        yield return _healthUpdateActionBus.RunSequential_DelayBusEvents();

        if (_targetData.currentHealth > 0) yield break;

        Play_AnimatorState(OccupantAnimation.Remove);

        yield return null;
        while (CurrentAnimatorState_Playing()) yield return null;

        OnDeathDataUpdate?.Invoke();
        yield return _deathUpdateActionBus.RunSequential_DelayBusEvents();

        if (_preserveAfterDeath) yield break;
        Destroy(gameObject);
    }


    // State
    private Animator_Controller Empty_StateUpdateAnimator()
    {
        foreach (Animator_Controller animator in _stateUpdateAnimators)
        {
            bool occupied = false;

            foreach (InteractableState state in Enum.GetValues(typeof(InteractableState)))
            {
                string stateName = InteractableState_Animation.InteractableState_AnimationName(state, true);

                if (string.IsNullOrEmpty(stateName)) continue;
                if (animator.currentState != stateName) continue;

                occupied = true;
                break;
            }

            if (occupied == false && animator.CurrentState_Playing() == false) return animator;
        }

        return null;
    }
    private Animator_Controller StateUpdated_Animator(InteractableState updatedState)
    {
        for (int i = 0; i < _stateUpdateAnimators.Length; i++)
        {
            Animator_Controller animator = _stateUpdateAnimators[i];
            string stateName = InteractableState_Animation.InteractableState_AnimationName(updatedState, true);

            if (animator.currentState != stateName) continue;
            return animator;
        }
        return null;
    }

    public IEnumerator Handle_StateUpdate(InteractableState updatedState)
    {
        bool stateAdded = _targetData.Has_State(updatedState);
        Animator_Controller stateAnimator = StateUpdated_Animator(updatedState);

        if (stateAdded && stateAnimator != null) yield break;
        if (stateAdded == false && stateAnimator == null) yield break;

        Animator_Controller updateAnimator = stateAdded ? Empty_StateUpdateAnimator() : stateAnimator;
        if (updateAnimator == null) yield break;

        string updateStateName = InteractableState_Animation.InteractableState_AnimationName(updatedState, stateAdded);
        updateAnimator.Play_State(updateStateName);

        yield return null;
        while (updateAnimator.CurrentState_Playing()) yield return null;
    }
    public IEnumerator Handle_StateUpdate()
    {
        if (_targetData == null) yield break;

        foreach (InteractableState state in Enum.GetValues(typeof(InteractableState)))
        {
            if (_targetData.Has_State(state)) continue;
            yield return Handle_StateUpdate(state);
        }

        foreach (InteractableState state in Enum.GetValues(typeof(InteractableState)))
        {
            if (_targetData.Has_State(state) == false) continue;
            yield return Handle_StateUpdate(state);
        }
    }
}
