using UnityEngine;
using UnityEngine.SceneManagement;


public class GameManager : MonoBehaviour
{
    public int PlayerHealth{get; set; }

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

    
}