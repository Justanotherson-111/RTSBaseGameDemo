using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class Unit : MonoBehaviour , IDamageable
{
    // Start is called before the first frame update
    private float unitHealth;
    public float unitMaxHealth;
    public HealthTracker healthTracker;
    Animator animator;
    NavMeshAgent agent;
    UnitType thisUnit;
    enum UnitType
    {
        Infantry,
        Tank
    }

    void Start()
    {
        UnitSelectionManager.Instance.allUnitsList.Add(gameObject);

        unitHealth = unitMaxHealth;
        UpdateHealthUI();

        animator = GetComponent<Animator>();
        agent = GetComponent<NavMeshAgent>();

    }

    private void UpdateHealthUI()
    {
        healthTracker.UpdateSliderValue(unitHealth, unitMaxHealth);

        if (unitHealth <= 0)
        {
            // Dying Logic


            // Destruction or Dying Animation


            // Dying Sound Effect
            Destroy(gameObject);

        }

    }

    private void OnDestroy()
    {
        UnitSelectionManager.Instance.allUnitsList.Remove(gameObject);
    }

    public void TakeDamage(float damageToInflict)
    {
        unitHealth -= damageToInflict;
        UpdateHealthUI();
    }
    private void Update()
    {
      if (agent.remainingDistance > agent.stoppingDistance)
        {
            animator.SetBool("isMoving", true);
        }
        else
        { 
            animator.SetBool("isMoving", false);
        }  
    }
}
