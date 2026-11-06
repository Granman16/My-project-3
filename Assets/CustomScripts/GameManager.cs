using NUnit.Framework;
using System.Collections.Generic;
using System.Globalization;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;


public class GameManager : MonoBehaviour
{
    public int PlayerHealth { get; set; } = 30;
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
    }

    public void Pause()
    {
        if (Time.timeScale == 0f) { Time.timeScale = 1f; }
        else {Time.timeScale = 0f; } 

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
        SceneManager.LoadScene("Level1");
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

    public void Update()
    {
        if (resetHealthNextFrame == true)
        {
            PlayerHealth = 30;
            resetHealthNextFrame = false;
        }

        if (PlayerHealth == 0)
        {
            Die();
            resetHealthNextFrame = true;
        }

    }


}