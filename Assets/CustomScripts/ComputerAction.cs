using System;
using System.Globalization;
using Unity.VisualScripting;
using UnityEngine;

[Serializable] public class ComputerAction {

    public Action purpose = null;
    public Func<bool> conditional = null;

    [SerializeField] MonoBehaviour Subject;
    [SerializeField] public string buttonMsg;
    [SerializeField] public string successMsg;
    [SerializeField] public string failMsg;

    [SerializeField] public bool isLocked;

    [SerializeField] MonoBehaviour ScriptEventOnExit;
    public Action SEOE_functiom;

    bool hasBeenPressed = false;


    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public void Initialize()
    {
        if (purpose != null) return;

        if (purpose == null && Subject is Interactable_generic i)
        {
            purpose = i.RequestAction;
        }

        else { purpose = () => { return; }; }


        if (SEOE_functiom != null) return;

        if (SEOE_functiom  == null && ScriptEventOnExit is Interactable_generic j)
        {
            SEOE_functiom = j.RequestAction;
        }
    }

    public string PressActionButton()
    {
       
        if ( this.conditional == null || this.conditional() == true)
        {
            if (!hasBeenPressed)
            {
                ComputerUIControl.LoneInstance.addExitEvent(SEOE_functiom);
            }

            this.purpose();
            hasBeenPressed = true;

            return successMsg;
        }
        else
        {
            return failMsg;
        }

    }
}
