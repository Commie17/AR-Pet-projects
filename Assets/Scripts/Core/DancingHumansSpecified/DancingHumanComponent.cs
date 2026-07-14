using System;
using System.Collections.Generic;
using UnityEngine;

public class DancingHumanComponent : MonoBehaviour, IDancingHuman
{
    [SerializeField] private HumansTypes humanType;
    [SerializeField] private List<RuntimeAnimatorController> dances;
    
    private Animator _animator;

    private float _speed = 2.0f;
    private float _energy = 100.0f;
    
    private bool _isDancing = true;

    private void Awake()
    {
        CashObjects();
    }

    private void OnEnable()
    {
        CashObjects();
    }

    private void CashObjects()
    {
        _animator = GetComponent<Animator>();

        if (!_animator)
            throw new NullReferenceException("[DANCING HUMAN COMPONENT] No animator found]");
    }

    private void Update()
    {
        UpdateState();
        UpdateEnergy();
        UpdateAnimator();
    }

    private void UpdateState()
    {
        switch (_energy)
        {
            case < 0.0001f:
                _isDancing = false;
                return;
            case >= 100.00001f:
                _isDancing = true;
                break;
        }
    }
    
    private void UpdateEnergy()
    {
        _energy = _isDancing ? 
            _energy - Time.deltaTime * _speed * (float)humanType:
            Time.deltaTime * _speed * 2.0f + _energy ;
    }

    private void UpdateAnimator()
    {
        if(_isDancing != _animator.enabled)
        {
            _animator.enabled = _isDancing;
        }
    }

    public void SetDanceType(HumansTypes humansType)
    {
        humanType = humansType;
        _animator.runtimeAnimatorController = dances[(int)humanType];
    }

    public HumansTypes GetDanceType()
    {
        return humanType;
    }

    public void SetSpeed(float speed)
    {
        _speed = speed;
        _animator.speed = speed;
    }

    public float GetSpeed()
    {
        return _speed;
    }

    public float GetEnergy()
    {
        return _energy;
    }
}
