using System.Collections;
using UnityEngine;

// Makes an enemy appear a set time after the level starts.
//
// Two ways to use it:
//  1. Drag an enemy that is already placed in the scene into "Enemy"
//     (best: you can set its patrol points in the Inspector as usual).
//     It is hidden at start and switched on after the delay.
//  2. Drag the enemy PREFAB from the Project window into "Enemy" and set
//     "Spawn Point". A new copy is created there after the delay.
//     (EnemyController finds the Player by tag on its own.)
public class EnemySpawner : MonoBehaviour
{
    [SerializeField] GameObject enemy;
    [SerializeField] Transform spawnPoint;      // only used for a prefab; empty = this object's position
    [SerializeField] float delaySeconds = 15f;

    bool _enemyIsInScene;

    void Awake()
    {
        if (enemy == null) return;

        // A scene object has a valid scene; a prefab asset does not.
        _enemyIsInScene = enemy.scene.IsValid();
        if (_enemyIsInScene)
            enemy.SetActive(false);
    }

    void Start()
    {
        if (enemy == null)
        {
            Debug.LogWarning("EnemySpawner: no enemy assigned.", this);
            return;
        }

        StartCoroutine(SpawnAfterDelay());
    }

    IEnumerator SpawnAfterDelay()
    {
        // Scaled time: the countdown pauses while the game is paused.
        yield return new WaitForSeconds(delaySeconds);

        if (_enemyIsInScene)
        {
            enemy.SetActive(true);
        }
        else
        {
            Transform at = spawnPoint != null ? spawnPoint : transform;
            Instantiate(enemy, at.position, at.rotation);
        }
    }
}
