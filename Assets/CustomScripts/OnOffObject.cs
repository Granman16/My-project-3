using Unity.VisualScripting;
using UnityEditor.Experimental.GraphView;
using UnityEngine;

public class OnOffObject : Interactable_generic
{
    [SerializeField] protected GameObject thisObject;
    bool toggle = true;
    
    public override void EventActive()
    {
        toggle = !toggle;
        thisObject.SetActive(toggle);
        requestAction = false;
    }

    public override void RequestAction()
    {
        base.RequestAction();
        EventActive();
    }

}
