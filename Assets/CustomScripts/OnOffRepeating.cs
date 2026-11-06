using Unity.VisualScripting;
using UnityEngine;

public class OnOffRepeating : Interactable_generic
{
    DiscreteClock clock;
    [SerializeField] GameObject obj;

    bool toggle = true;
    bool isActive = true;

    void EventActice()
    {
        isActive = !isActive;
    }

    void Toggle()
    {
        toggle = !toggle;
        obj.SetActive(toggle);
    }


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    public void Update()
    {
        if (isActive)
        {
            if (clock == null)
            {
                clock = new DiscreteClock(1.0f);
                Debug.Log("Clock instantiated");
            }
            else if (clock.trigger())
            {
                Toggle();
                Debug.Log("Clock triggered");
            }
        }
    }
}
