using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class Grabbable : Interactable_generic
{
    [SerializeField] string objectName;
    GameManager gm;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        gm = GameObject.Find("GameManager").GetComponent<GameManager>();
    }

    // Update is called once per frame
    public override void EventActive()
    {
        gm.addToInventory(objectName);
        this.gameObject.SetActive(false);
        GameObject.Find("PopUpUI").GetComponentInChildren<TextMeshProUGUI>().text = null;
    }
    public override void RequestAction()
    {
        EventActive();
    }
}
