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



    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public void Initialize()
    {
        if (purpose == null && Subject is Interactable_generic i)
        {
            purpose = i.RequestAction;
        }
        else { purpose = () => { return; }; }

    }

    public string PressActionButton()
    {
        if ( this.conditional == null || this.conditional() == true)
        {
            this.purpose();
            return successMsg;
        }
        else
        {
            return failMsg;
        }
    }
}
