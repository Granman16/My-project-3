using UnityEngine;

public class Interactable_generic : MonoBehaviour
{
    protected bool requestAction = false;
    virtual public void EventActive() {}
    virtual public void RequestAction() 
    {
        requestAction = true;
    }
}
