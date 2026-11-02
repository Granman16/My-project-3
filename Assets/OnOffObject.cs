using Unity.VisualScripting;
using UnityEngine;

public class OnOffObject : Interactable_generic
{
    GameObject gm;
    bool isActive = true;

    public void Awake()
    {
        gm = GameObject.Find("Scifi_WidthLaser_barrier.001");
    }
    public override void EventActive()
    {
        isActive = !isActive;
        gm.SetActive(isActive);

    }

}
