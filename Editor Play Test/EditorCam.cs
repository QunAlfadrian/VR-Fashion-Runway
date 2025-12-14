using System;
using UnityEngine;
using UnityEngine.InputSystem;

#if UNITY_EDITOR
public class EditorCam : MonoBehaviour
{
    private InputSystem_Actions playerInput;

    [Header("State variables for rotation")]
    [SerializeField] private float mouseX = 0f;
    [SerializeField] private float mouseY = 0f;
    [SerializeField] private float mouseZ = 0f;

    [Header("Configuration Constants")]
    [SerializeField][Range(0, 1)] private float LookSensitivityX = 0.5f;
    [SerializeField][Range(0, 1)] private float LookSensitivityY = 0.5f;
    [SerializeField] private float LookClampMinY = -85f;
    [SerializeField] private float LookClampMaxY = 85f;


    [Header("State tracking Alt key")]
    [SerializeField] private bool isToggleActive = false;

    void Awake()
    {
        playerInput = new InputSystem_Actions();    
    }

    void OnEnable()
    {
        playerInput.EditorCam.Enable();
        InitializeEditorCamModifier();
        InitializeEditorCamLook();
    }

    void OnDisable()
    {
        DisableEditorCamModifier();
        DisableEditorCamLook();
        playerInput.EditorCam.Disable();
    }

    #region EditorCam Modifier
    private void InitializeEditorCamModifier()
    {
        playerInput.EditorCam.Toggle.started += OnEditorCamTogglePressed;
        playerInput.EditorCam.Toggle.canceled += OnEditorCamTogglePressed;
    }

    private void DisableEditorCamModifier()
    {
        playerInput.EditorCam.Toggle.started -= OnEditorCamTogglePressed;
        playerInput.EditorCam.Toggle.canceled -= OnEditorCamTogglePressed;
    }

    private void OnEditorCamTogglePressed(InputAction.CallbackContext context)
    {
        isToggleActive = !isToggleActive;
    }
    #endregion

    #region EditorCam Look
    private void InitializeEditorCamLook()
    {
        playerInput.EditorCam.Look.started += OnEditorLook;
        playerInput.EditorCam.Look.performed += OnEditorLook;
        playerInput.EditorCam.Look.canceled += OnEditorLook;
    }

    private void DisableEditorCamLook()
    {
        playerInput.EditorCam.Look.started -= OnEditorLook;
        playerInput.EditorCam.Look.performed -= OnEditorLook;
        playerInput.EditorCam.Look.canceled -= OnEditorLook;
    }

    private void OnEditorLook(InputAction.CallbackContext context)
    {
        Vector2 delta = context.ReadValue<Vector2>();

        if (isToggleActive)
        {
            // Apply horizontal rotation (Yaw)
            mouseX += delta.x * LookSensitivityX;
            
            // Handle horizontal wraparound (-180 to 180)
            if (mouseX <= -180) 
            {
                mouseX += 360;
            } 
            else if (mouseX > 180) 
            {
                mouseX -= 360;
            }
            
            // Apply vertical rotation (Pitch)
            mouseY -= delta.y * LookSensitivityY;
            
            // Clamp vertical rotation
            mouseY = Mathf.Clamp(mouseY, LookClampMinY, LookClampMaxY);

            // Apply the rotation to the camera
            Quaternion rot = Quaternion.Euler(mouseY, mouseX, mouseZ);
            Camera.main.transform.rotation = rot;
        }
    }
    #endregion
}
#endif
