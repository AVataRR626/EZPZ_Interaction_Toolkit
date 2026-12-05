//script for EZPZ Interaction Toolkit
//by Matt Cabanag
//created 27 Nov 2026

using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using Touch = UnityEngine.InputSystem.EnhancedTouch.Touch;

public class GeneralTouchEvent : MonoBehaviour
{
    public enum ClickMode { LEFT_CLICK, RIGHT_CLICK, ONE_TOUCH, TWO_TOUCH, ONE_TOUCH_LIFT };

    [Header("Primary Settings")]

    public ClickMode clickMode;
    public UnityEvent onClick;



    [Header("System Stuff - Usually Don't Touch")]
    public Mouse currentMouse;
    public Vector2 pointerScreenPos;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (Mouse.current != null)
            currentMouse = Mouse.current;

    }

    void Update()
    {
        TrackMouse();

        if (clickMode == ClickMode.LEFT_CLICK)
            LeftClickPoll();

        if (clickMode == ClickMode.RIGHT_CLICK)
            RightClickPoll();

        if (clickMode == ClickMode.ONE_TOUCH)
            OneTouchPoll();

        if (clickMode == ClickMode.TWO_TOUCH)
            TwoTouchPoll();

    }

    public void TrackMouse()
    {
        if (currentMouse != null)
        {
            pointerScreenPos = currentMouse.position.ReadValue();
        }
    }

    public void LeftClickPoll()
    {
        if (currentMouse != null)
        {
            if (currentMouse.leftButton.wasPressedThisFrame)
            {
                Debug.Log("-----PRESS----");
                onClick.Invoke();
            }
        }
    }

    public void RightClickPoll()
    {
        if (currentMouse != null)
        {
            if (currentMouse.rightButton.wasPressedThisFrame)
            {
                onClick.Invoke();
            }
        }
    }

    public void OneTouchPoll()
    {
        if (Touch.activeTouches.Count == 1)
        {
            Debug.Log("-----scmt ONE TOUCH----");

            pointerScreenPos = Touch.activeTouches[0].screenPosition;

            onClick.Invoke();
        }
    }

    public void TwoTouchPoll()
    {
        if (Touch.activeTouches.Count == 2)
        {
            Debug.Log("-----scmt TWO TOUCH----");

            pointerScreenPos = Touch.activeTouches[1].screenPosition;
            onClick.Invoke();
        }
    }
}
