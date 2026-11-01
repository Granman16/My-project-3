using UnityEngine;
using UnityEngine.SceneManagement;


public class GameManager : MonoBehaviour
{
    public int PlayerHealth { get; set; } = 20;

    public static GameManager Instance { get; private set; }

    /*[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)] 
    static void Initialize()
    {
        if (Instance != null)
            return;

        GameObject managerObject = new GameObject("GameManager");
        managerObject.AddComponent<GameManager>();
    }*/

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    void Pause()
    {
        if (Time.timeScale == 0f) { Time.timeScale = 1f; }
        else {Time.timeScale = 0f; }

    }

    public void TakeDamage(int change)
    {
        if (PlayerHealth - change > 0) { PlayerHealth -= change; }
        else {  Die(); }
    }
    public void Heal(int change)
    {
        if (PlayerHealth + change < 20) { PlayerHealth += change; }
        else { PlayerHealth += change; }
    }

    private void Die()
    {
        SceneManager.LoadScene("Level1");
        PlayerHealth = 20;
    }


}