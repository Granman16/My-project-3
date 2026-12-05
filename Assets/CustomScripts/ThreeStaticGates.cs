using UnityEngine;

public class ThreeStaticGates : Interactable_generic
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (requestAction)
        {
            EventActive();
        }
    }

    public override void EventActive()
    {
        MonoBehaviour[] children = GetComponentsInChildren<OnOffObject>();

        foreach (OnOffObject i in  children)
        {
            i.RequestAction();
        }
        requestAction = false;
    }
}
