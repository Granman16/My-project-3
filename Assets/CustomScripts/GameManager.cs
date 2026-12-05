using NUnit.Framework;
using System.Collections.Generic;
using System.Globalization;
using Unity.VisualScripting;
using Unity.VisualScripting.Antlr3.Runtime;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;


public class GameManager : MonoBehaviour
{


    public int PlayerHealth { get; set; }
    public static GameManager Instance { get; private set; }
    bool resetHealthNextFrame = false;

    List<string> inventory = new List<string>();

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        DontDestroyOnLoad(gameObject);
        Debug.Log("HEALTH: " + PlayerHealth);
        PlayerHealth = 30;
        Debug.Log($"HealthTest: {GameManager.Instance.PlayerHealth}");

    }


    public void TakeDamage(int change)
    {
        if (PlayerHealth - change > 0) { PlayerHealth -= change; }
        else { PlayerHealth = 0; }
    }
    public void Heal(int change)
    {
        if (PlayerHealth + change < 30) { PlayerHealth += change; }
        else { PlayerHealth += change; }
    }

    private void Die()
    {
        GameObject.Find("UIManager").GetComponent<manageUI>().isDead = true;
        resetHealthNextFrame = true;
    }

    public void addToInventory(string itemName)
    {
        inventory.Add(itemName);
    }

    public bool checkInventory(string itemName)
    {
        foreach (string item in inventory)
        {
            if (itemName == item) return true;
        }
        return false;
    }

    public void removeFromInventory(string itemName)
    {
        foreach (string item in inventory)
        {
            if (item == itemName)
            {
                inventory.Remove(itemName);
            }
        }
    }

    public void Update()
    {
        if (resetHealthNextFrame == true && GameObject.Find("UIManager").GetComponent<manageUI>().paused == false)
        {
            PlayerHealth = 30;
            resetHealthNextFrame = false;
        }

        if (PlayerHealth == 0)
        {
            Die();
        }

    }


}