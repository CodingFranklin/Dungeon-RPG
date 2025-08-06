using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    
    [Header("Player")]
    private PlayerMovement _playerMovement;
    private RogueHAnimator _rogueHAnimator;
    public bool isDead = false;
    
    


    private void Awake()
    {
        instance = this;
        _playerMovement = GameObject.Find("Player").GetComponent<PlayerMovement>();
        _rogueHAnimator = GameObject.Find("RogueHooded").GetComponent<RogueHAnimator>();
    }

    
    void Start()
    {
        
    }

    
    void Update()
    {
        if (!isDead)
        {
            // Player Movement
            _playerMovement.Move(); 
            _playerMovement.Dodge();

            // Player Animation
            _rogueHAnimator.Movement();
            _rogueHAnimator.MeleeAttack();
            _rogueHAnimator.RangedAttack();
        }
        
        
    }
}
