using Unity.VisualScripting;
using UnityEngine;

public class OnOffRepeating : Interactable_generic
{
    DiscreteClock clock;
    [SerializeField] GameObject obj;

    bool toggle = true;
    [SerializeField] bool eventActive;
    [SerializeField] float timeInterval;

    public override void EventActive()
    {

        if (clock == null)
        {
            clock = new DiscreteClock(timeInterval);
            Debug.Log("Clock instantiated");
        }
        else if (clock.trigger())
        {

            toggle = !toggle;

            obj.SetActive(toggle);
            Debug.Log("Clock triggered");

            if (requestAction)
            {
                eventActive = false;
                clock = null;
            }
        }
    }
   

    // Update is called once per frame
    public void Update()
    {
        if (requestAction && !eventActive)
        {
            requestAction = false; eventActive = true;
        }

        if (eventActive)
        {
            EventActive();
        }
    }
}
