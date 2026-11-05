using Unity.VisualScripting;
using UnityEditor.Experimental.GraphView;
using UnityEngine;

public class OnOffObject : Interactable_generic
{
    [SerializeField] protected GameObject thisObject;
    protected bool isActive = true;

    
    public override void EventActive()
    {
        isActive = !isActive;
        thisObject.SetActive(isActive);

    }


}
