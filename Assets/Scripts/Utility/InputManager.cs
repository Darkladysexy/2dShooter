using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// This class handles reading the input given by the player through input devices
/// </summary>
public class InputManager : MonoBehaviour
{
    // A global reference for the input manager that outher scripts can access to read the input
    public static InputManager instance;

    /// <summary>
    /// Description:
    /// Standard Unity Function called when the script is loaded
    /// Input:
    /// none
    /// Return:
    /// void (no return)
    /// </summary>
    private void Awake()
    {
        ResetValuesToDefault();
        // Set up the instance of this
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(this.gameObject);
        }
    }

    /// <summary>
    /// Description:
    /// Sets all the input variables to their default values so that nothing weird happens in the game if you accidentally
    /// set them in the editor
    /// Input:
    /// none
    /// Return:
    /// void
    /// </summary>
    void ResetValuesToDefault()
    {
        horizontalMoveAxis = default;
        verticalMoveAxis = default;

        horizontalLookAxis = default;
        verticalLookAxis = default;

        firePressed = default;
        fireHeld = default;

        pausePressed = default;

        jumpHeld = default;
        crouchHeld = default;
    }

    [Header("Player Movement Input")]
    [Tooltip("The move input along the horizontal")]
    public float horizontalMoveAxis;
    [Tooltip("The move input along the vertical")]
    public float verticalMoveAxis;
    public void ReadMovementInput(InputAction.CallbackContext context)
    {
        Vector2 inputVector = context.ReadValue<Vector2>();
        horizontalMoveAxis = inputVector.x;
        verticalMoveAxis = inputVector.y;
    }

    [Header("Look Around input")]
    public float horizontalLookAxis;
    public float verticalLookAxis;

    /// <summary>
    /// Description:
    /// Reads the movement input from the input actions's call back context.
    /// Input:
    /// InputAction.CallbackContext context
    /// Return:
    /// void
    /// </summary>
    /// <param name="context">The input action callback context meant to be read for movement</param>
    public void ReadMousePositionInput(InputAction.CallbackContext context)
    {
        Vector2 inputVector = context.ReadValue<Vector2>();
        if (Mathf.Abs(inputVector.x) > 1 && Mathf.Abs(inputVector.y) > 1)
        {
            horizontalLookAxis = inputVector.x;
            verticalLookAxis = inputVector.y;
        }
    }

    [Header("Player Fire Input")]
    [Tooltip("Whether or not the fire button was pressed this frame")]
    public bool firePressed;
    [Tooltip("Whether or not the fire button is being held")]
    public bool fireHeld;

    /// <summary>
    /// Description:
    /// Reads the fire input from the input action's callback context.
    /// Handles Hold interaction with started/performed/canceled phases.
    ///
    /// Input:
    /// InputAction.CallbackContext context
    /// Returns:
    /// void
    /// </summary>
    /// <param name="context">The input action callback context meant to be read for firing</param>
    public void ReadFireInput(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            // First frame of button press
            firePressed = true;
            fireHeld = true;
        }
        else if (context.performed)
        {
            // Repeated frames while button held (Hold interaction)
            firePressed = false;
            fireHeld = true;
        }
        else if (context.canceled)
        {
            // Button released
            firePressed = false;
            fireHeld = false;
        }
    }


    [Header("Pause Input")]
    public bool pausePressed;
    public void ReadPauseInput(InputAction.CallbackContext context)
    {
        pausePressed = !context.canceled;
        StartCoroutine(ResetPausePressed());
    }

    /// <summary>
    /// Description
    /// Coroutine that resets the pause pressed variable at the end of the frame
    /// Inputs:
    /// none
    /// Returns: 
    /// IEnumerator
    /// </summary>
    /// <returns>IEnumerator: Allows this to function as a coroutine</returns>
    IEnumerator ResetPausePressed()
    {
        yield return new WaitForEndOfFrame();
        pausePressed = false;
    }

    [Header("Jump / Crouch Input")]
    [Tooltip("True khi đang giữ Space — player to ra, đạn xuyên chướng ngại vật")]
    public bool jumpHeld;
    [Tooltip("True khi đang giữ Ctrl — player nhỏ lại, đạn địch hụt")]
    public bool crouchHeld;

    /// <summary>Đọc input Jump từ PlayerInput Action Event.</summary>
    public void ReadJumpInput(InputAction.CallbackContext context)
    {
        jumpHeld = !context.canceled;
    }

    /// <summary>Đọc input Crouch từ PlayerInput Action Event.</summary>
    public void ReadCrouchInput(InputAction.CallbackContext context)
    {
        crouchHeld = !context.canceled;
    }
}
