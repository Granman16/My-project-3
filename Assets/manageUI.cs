using TMPro;
using UnityEngine;

public class manageUI : MonoBehaviour
{
    string healthInfo;
    TextMeshProUGUI HealthUI;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    
    void Start()
    {
        HealthUI = GetComponentInChildren<TextMeshProUGUI>();

    }

    // Update is called once per frame
    void Update()
    {
        healthInfo = $"Health: {GameManager.Instance.PlayerHealth}";
        HealthUI.text = healthInfo;
    }
}
