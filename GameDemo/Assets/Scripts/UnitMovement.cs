using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;

public class UnitMovement : MonoBehaviour
{

    Camera cam;
    NavMeshAgent agent;
    public LayerMask ground;
    public bool isCommandToMove;

    DirectionIndicator directionIndicator;

    // Start is called before the first frame update
    private void Start()
    {
        cam = Camera.main;
        agent = GetComponent<NavMeshAgent>();
        directionIndicator = GetComponent<DirectionIndicator>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButtonDown(1) && IsMovingPossible())
        {
            RaycastHit hit;
            Ray ray = cam.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(ray, out hit, Mathf.Infinity, ground))
            {
                isCommandToMove = true;
                StartCoroutine(NoCommand());
                agent.SetDestination(hit.point);

                SoundManager.Instance.PlayUnitCommandSound();
                directionIndicator.DrawLine(hit);
            }
        }

        // Agent reached destination
        // if (agent.hasPath == false || agent.remainingDistance <= agent.stoppingDistance)
        // {
        //     isCommandToMove = false;
        // }
    }

    private bool IsMovingPossible()
    {
        return CursorManager.Instance.currentCursor != CursorManager.CursorType.UnAvailable;
    }

    IEnumerator NoCommand()
    {
        yield return new WaitForSeconds(2);
        isCommandToMove = false;
    }
}
