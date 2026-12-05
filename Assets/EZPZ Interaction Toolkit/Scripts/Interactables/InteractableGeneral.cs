//EZPZ Interaction Toolkit
//by Matt Cabanag
//created 8 Apr 2022

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UIElements;

public class InteractableGeneral : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerEnterHandler, IPointerExitHandler //, , , IPointerClickHandler
{
    [Header("Primary Interaction Events (in desktop mode: Mouse)")]
    [Tooltip("In desktop mode: this is for when you press your mouse button (not release)")]
    public UnityEvent onPrimaryInteract;
    [Tooltip("In desktop mode: this is for when you release the mouse button")]
    public UnityEvent onPrimaryInteractLift;    

    [Header("Secondary Interaction Events (i.e. desktop mode: [F])")]
    [Tooltip("In desktop mode: this is for when you press [F] (not release)")]
    public UnityEvent onSecondaryInteract;
    [Tooltip("In desktop mode: this is for when you release [F]")]
    public UnityEvent onSecondaryInteractLift;

    [Header("Hover Settings")]
    public UnityEvent onHoverEnter;
    public UnityEvent onHoverExit;
    //public UnityEvent onHoldInteract;
    [Tooltip("Text to show when user is 'mouse hovering' on the object.")]
    public string hoverText;
    [Tooltip("Set to 0 or less to use default set on RaycastInteractor.")]
    public float customTouchDistance = -1;

    [Header("Held Object Customisations")]
    [Tooltip("Text to show when object is being held.")]
    public string heldText;
    [Tooltip("Block secondary events unless item is being held. Good for 'eating' type interactions.")]
    public bool restrictSecondaryToHeldOnly;
    [Tooltip("Set to 0 or less to use default set on RaycastInteractor")]
    public float customHoldDistance = -1;

    //[Header("For Legacy Compatibility")]
    //[Tooltip("This event is the same as onPrimaryInteract. Use that instead. This is only here to keep old things from breaking.")]
    //public UnityEvent onFirstInteract;

    [Header("==== Advanced Setting - Be Careful!!! ====")]
    [Tooltip("Be careful not to set up circular relays. This will cause infinite loops and crashes.")]
    public InteractableGeneral eventRelay;
    public UnityEvent onPrimaryInteractBackground;
    public UnityEvent onPrimaryInteractLiftBackground;
    public UnityEvent onSecondaryInteractBackground;    
    public UnityEvent onSecondaryInteractLiftBackground;
    public UnityEvent onHoverEnterBackground;
    public UnityEvent onHoverExitBackground;
    

    private void Start()
    {
        //attach background events
        onPrimaryInteract.AddListener(OnPrimaryInteractBackground);
        onPrimaryInteractLift.AddListener(OnPrimaryInteractLiftBackground);
        onSecondaryInteract.AddListener(OnSecondaryInteractBackground);
        onSecondaryInteractLift.AddListener(OnSecondaryInteractLiftBackground);
        onHoverEnter.AddListener(OnHoverEnterBackground);
        onHoverExit.AddListener(OnHoverExitBackground);

        //link events to event relay object
        if (eventRelay != null)
        {
            onPrimaryInteract.AddListener(RelayOnPrimaryInteract);
            onPrimaryInteractLift.AddListener(RelayOnPrimaryInteractLift);

            onSecondaryInteract.AddListener(RelayOnSecondaryInteract);
            onSecondaryInteractLift.AddListener(RelayOnSecondaryInteractLift);

            onHoverEnter.AddListener(RelayOnHoverEnter);
            onHoverExit.AddListener(RelayOnHoverExit);

            //onFirstInteract.AddListener(RelayOnFirstInteract);

            customTouchDistance = eventRelay.customTouchDistance;
            customHoldDistance = eventRelay.customHoldDistance;

            hoverText = eventRelay.hoverText;
            heldText = eventRelay.heldText;
        }
    }

    public void PulseUp()
    {
        PushButtonPulse p = GetComponent<PushButtonPulse>();

        if(p != null)
        {
            p.PulseUp();
        }
    }

    public void PulseDown()
    {
        PushButtonPulse p = GetComponent<PushButtonPulse>();

        if (p != null)
        {
            p.PulseDown();
        }
    }

    public void Pulse()
    {
        PushButtonPulse p = GetComponent<PushButtonPulse>();

        if (p != null)
        {
            p.Pulse();
        }
    }

    public void ParentPulseUp()
    {
        if(transform.parent != null)
            gameObject.transform.parent.SendMessage("PulseUp", SendMessageOptions.DontRequireReceiver);
    }

    public void ParentPulseDown()
    {
        if (transform.parent != null)
            gameObject.transform.parent.SendMessage("PulseDown", SendMessageOptions.DontRequireReceiver);
    }

    public void ParentPulse()
    {
        if (transform.parent != null)
            gameObject.transform.parent.SendMessage("Pulse", SendMessageOptions.DontRequireReceiver);
    }

    public void LoadScene(string newScene)
    {
        GenUtils.LoadScene(newScene);
    }

    public void RelayOnPrimaryInteract()
    {
        if (eventRelay != null)
            eventRelay.onPrimaryInteract.Invoke();
    }

    public void RelayOnPrimaryInteractLift()
    {
        if (eventRelay != null)
            eventRelay.onPrimaryInteractLift.Invoke();
    }

    public void RelayOnSecondaryInteract()
    {
        if(eventRelay != null)
            eventRelay.onSecondaryInteract.Invoke();
    }

    public void RelayOnSecondaryInteractLift()
    {
        if (eventRelay != null)
            eventRelay.onSecondaryInteractLift.Invoke();
    }

    //public void RelayOnFirstInteract()
    //{
        //if (eventRelay != null)
            //eventRelay.onFirstInteract.Invoke();
    //}

    public void RelayOnHoverEnter()
    {
        if (eventRelay != null)
            eventRelay.onHoverEnter.Invoke();
    }

    public void RelayOnHoverExit()
    {
        if (eventRelay != null)
            eventRelay.onHoverExit.Invoke();
    }

    public void OnPrimaryInteractBackground()
    {
        onPrimaryInteractBackground.Invoke();
    }

    public void OnPrimaryInteractLiftBackground()
    {   
        onPrimaryInteractLiftBackground.Invoke();
    }

    public void OnSecondaryInteractBackground()
    {   
        onSecondaryInteractBackground.Invoke();
    }

    public void OnSecondaryInteractLiftBackground()
    {   
        onSecondaryInteractLiftBackground.Invoke();
    }

    public void OnHoverEnterBackground()
    {
        onHoverEnterBackground.Invoke();
    }

    public void OnHoverExitBackground()
    {
        onHoverExitBackground.Invoke();
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        Debug.Log("OnPointerDown: " + gameObject.name);
        //Debug.Log("----OnPointerDown:" + eventData.pointerClick.name);
        onPrimaryInteract.Invoke();
        //ParentPulse();
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        Debug.Log("OnPointerUp: " + gameObject.name);
        onPrimaryInteractLift.Invoke();
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        Debug.Log("OnPointerEnter: " + gameObject.name);
        //Debug.Log("----OnPointerEnter:" + eventData.pointerClick.name);
        onHoverEnter.Invoke();
        //ParentPulseUp();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        Debug.Log("OnPointerExit: " + gameObject.name);
        //Debug.Log("----OnPointerExit:" + eventData.pointerClick.name);
        onHoverExit.Invoke();
        //ParentPulseDown();
    }

    public void OpenURL(string url)
    {
        Application.OpenURL(url);
    }
}
