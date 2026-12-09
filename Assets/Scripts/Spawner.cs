using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using Terresquall;

public class Spawner : PersistentObject
{
    private List<SpawnPoint> spawnPointList;
    private List<Character> spawnedCharacter;

    // Associates each spawned enemy with its original spawn point
    private Dictionary<Character, SpawnPoint> enemySpawnPoints = new Dictionary<Character, SpawnPoint>();

    private bool hasSpawned;
    private bool allEnemiesEliminated;

    public UnityEvent AllSpawnedEnemyEliminated;

    [System.Serializable]
    public new class SaveData : PersistentObject.SaveData
    {
        public bool hasSpawned;
        public bool allEnemiesEliminated;

        public List<string> killedEnemies = new List<string>();
    }

    public SaveData data = new SaveData();

    private void Awake()
    {
        var spawnPointArray = transform.parent.GetComponentsInChildren<SpawnPoint>();

        spawnPointList = new List<SpawnPoint>(spawnPointArray);
        spawnedCharacter = new List<Character>();
    }

    private void Start()
    {
        Bench.SaveFile currentSave = Bench.GetCurrentSaveFile();

        if (currentSave != null)
        {
            Bench.QuickLoad(this);
        }
    }

    private void Update()
    {
        if (!hasSpawned || allEnemiesEliminated)
            return;

        RecordKilledEnemies();

        if (spawnedCharacter.Count == 0)
        {
            allEnemiesEliminated = true;
            AllSpawnedEnemyEliminated?.Invoke();
        }
    }

    // Record enemies that have been killed
    private void RecordKilledEnemies()
    {
        for (int i = spawnedCharacter.Count - 1; i >= 0; i--)
        {
            Character c = spawnedCharacter[i];

            if (c == null || c.CurrentState == Character.CharacterState.Dead)
            {
                if (enemySpawnPoints.TryGetValue(c, out SpawnPoint point))
                {
                    if (!data.killedEnemies.Contains(point.spawnID))
                    {
                        data.killedEnemies.Add(point.spawnID);
                    }

                    enemySpawnPoints.Remove(c);
                }

                spawnedCharacter.RemoveAt(i);
            }
        }
    }

    public void SpawnCharacters()
    {
        if (hasSpawned || allEnemiesEliminated)
            return;

        hasSpawned = true;

        foreach (SpawnPoint point in spawnPointList)
        {
            if (point.EnemyToSpawn == null)
                continue;

            // Do not spawn enemies that have already died
            if (data.killedEnemies.Contains(point.spawnID))
                continue;

            GameObject spawnedGameObject = Instantiate( point.EnemyToSpawn, point.transform.position, point.transform.rotation);

            Character enemy = spawnedGameObject.GetComponent<Character>();

            spawnedCharacter.Add(enemy);
            enemySpawnPoints.Add(enemy, point);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            SpawnCharacters();
        }
    }

    public override PersistentObject.SaveData Save()
    {
        if (!CanSave())
            return null;

        RecordKilledEnemies();

        data.saveID = saveID;
        data.hasSpawned = hasSpawned;
        data.allEnemiesEliminated = allEnemiesEliminated;

        return data;
    }

    public override bool Load(PersistentObject.SaveData loadedData)
    {
        SaveData savedData = loadedData as SaveData;

        if (savedData == null)
            return false;

        data = savedData;

        hasSpawned = false;
        allEnemiesEliminated = data.allEnemiesEliminated;

        // Respawn only surviving enemies
        if (data.hasSpawned && !allEnemiesEliminated)
        {
            SpawnCharacters();
        }

        return true;
    }
}