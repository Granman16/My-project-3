using UnityEngine;

public class DiscreteClock: MonoBehaviour
{
    void Awake()
    {
        DontDestroyOnLoad(this.gameObject);
    }

    public DiscreteClock(float i)
    {
        intervalLength = i;
        start = Time.time;
        intervals = 0;
    }

    float start;

    float intervalLength;
    int intervals = 0;


    // Update is called once per frame
    public bool trigger()
    {
        if (Time.time >= start + intervalLength * (intervals + 1))
        {
            intervals++;
            return true;
        }
        return false;
    }
}
