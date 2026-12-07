using UnityEngine;
using System;
using Unity.VisualScripting;

[Serializable] public class ButtonAction
{


    //[SerializeField] MonoBehaviour Subject;

    public Action purpose = null;
    [SerializeField] public string buttonMsg;


    public ButtonAction(ActionCkass type)
    {

    }
    public ButtonAction()
    { }
}

public enum ActionCkass
{
    SWITCH_UI,
    SWITCH_SCENE,
    MANIPULATE_OBJECT,

    MANIPULATE_MULTIPLE
}
