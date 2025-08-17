using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class UnitSelectionManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public static UnitSelectionManager Instance { get; set; }

    public List<GameObject> allUnitList = new List<GameObject>();
    public List<GameObject> unitsSelected = new List<GameObject>();
    public Camera cam;
    public LayerMask Clickable;
    public LayerMask ground;
    public GameObject groundMarker;
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            Instance = this;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            RaycastHit hit;
            Ray ray = cam.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(ray, out hit, Mathf.Infinity, Clickable))
            {

                if (Input.GetKey(KeyCode.LeftShift))
                {
                    MultipleSelect(hit.collider.gameObject);
                }
                else
                {
                    SelectByClicking(hit.collider.gameObject);
                }
            }
            else
            {
                if (!Input.GetKey(KeyCode.LeftShift))
                {
                    DeselectAll();
                }

            }
        }


        if (Input.GetMouseButtonDown(1) && unitsSelected.Count > 0)
        {
            RaycastHit hit;
            Ray ray = cam.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(ray, out hit, Mathf.Infinity, ground))
            {

                groundMarker.transform.position = hit.point;
                groundMarker.SetActive(false);
                groundMarker.SetActive(true);
            }
        }

    }

    private void MultipleSelect(GameObject gameObject)
    {
        if (!unitsSelected.Contains(gameObject))
        {
            unitsSelected.Add(gameObject);
            SelectUnit(gameObject, true);
        }
        else
        {
            SelectUnit(gameObject, false);
            unitsSelected.Remove(gameObject);
        }
    }

    private void SelectByClicking(GameObject gameObject)
    {
        DeselectAll();
        unitsSelected.Add(gameObject);
        EnableUnitMovement(gameObject, true);
    }

    private void SelectUnit(GameObject gameObject, bool v)
    {
        TriggerSelectionIndicator(gameObject, v);
        EnableUnitMovement(gameObject, v);
    }


    private void EnableUnitMovement(GameObject gameObject, bool v)
    {
        gameObject.GetComponent<UnitMovement>().enabled = v;
    }

    public void DeselectAll()
    {
        foreach (var unit in unitsSelected)
        {
            SelectUnit(unit, false);

        }
        unitsSelected.Clear();
    }

    private void TriggerSelectionIndicator(GameObject gameObject, bool isVisible)
    {
        gameObject.transform.GetChild(0).gameObject.SetActive(isVisible);
    }

    internal void DragSelect(GameObject unit)
    {
        if (!unitsSelected.Contains(unit))
        {
            unitsSelected.Add(unit);
            SelectUnit(unit, true);
        }
    }
}
