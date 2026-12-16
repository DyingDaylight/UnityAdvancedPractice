using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class SaveLoadInputController : MonoBehaviour
{
    [SerializeField] private InputActionReference saveAction;
    [SerializeField] private InputActionReference loadAction;

    private void OnEnable()
    {
        saveAction.action.performed += HandleSave;
        loadAction.action.performed += HandleLoad;

        saveAction.action.Enable();
        loadAction.action.Enable();
    }

    private void OnDisable()
    {
        saveAction.action.performed -= HandleSave;
        loadAction.action.performed -= HandleLoad;
        
        saveAction.action.Disable();
        loadAction.action.Disable();
    }

    private void HandleSave(InputAction.CallbackContext obj)
    {
        Debug.Log($"Save requested");
    }

    private void HandleLoad(InputAction.CallbackContext obj)
    {
        Debug.Log($"Load requested");
    }
}
