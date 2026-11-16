using UnityEngine;
using UnityEngine.UIElements;
using System.Collections.Generic;

public class MovingFlashGates : TransformableObject
{
    OnOffObject[] gateScripts;
    [SerializeField] bool wait;
    bool LastHitOne;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected override void Start()
    {
        base.Start();
        gateScripts = GetComponentsInChildren<OnOffObject>();
        LastHitOne = !wait;
    }

    // Update is called once per frame
    protected override void FixedUpdate()
    {
        base.FixedUpdate();

        if (!wait && transform.position == position1 && LastHitOne)
        {
            foreach (OnOffObject i in gateScripts)
            {
                i.RequestAction();
            }

            LastHitOne = !LastHitOne;
        }

        if (transform.position == position2 && !LastHitOne)
        {
            foreach (OnOffObject i in gateScripts)
            {
                i.RequestAction();
            }
            wait = false;

            LastHitOne = !LastHitOne;
        }
    }
}
