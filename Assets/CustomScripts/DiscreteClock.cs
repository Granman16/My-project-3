using UnityEngine;

public class DiscreteClock: MonoBehaviour
{
    void Awake()
    {
        DontDestroyOnLoad(this.gameObject);
    }

    public void Initialize(float i)
    {
        intervalLen = i;
        start = Time.time;
        intervals = 0;
    }

    float start;

    int intervalLen;
    int intervals = 0;


    // Update is called once per frame
    bool DiscreteClockTrigger()
    {
        if (Time.time >= start + intervalLen * (intervals + 1))
        {
            intervals++;
            return true;
        }
        return false;
    }
}
