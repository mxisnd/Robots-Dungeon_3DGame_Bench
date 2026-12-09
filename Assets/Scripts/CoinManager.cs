using System.Collections.Generic;
using UnityEngine;
using Terresquall;

public class CoinManager : PersistentObject
{
    public static CoinManager instance;

    [System.Serializable]
    public new class SaveData : PersistentObject.SaveData
    {
        public List<string> collectedCoins = new List<string>();
    }

    private SaveData data = new SaveData();

    private void Awake()
    {
        instance = this;
    }

    private void Start()
    {
        Bench.SaveFile currentSave = Bench.GetCurrentSaveFile();

        if (currentSave != null && currentSave.slot == Bench.currentSlot)
        {
            Bench.QuickLoad(this);
        }
    }

    public void CollectCoin(string coinID)
    {
        if (!data.collectedCoins.Contains(coinID))
        {
            data.collectedCoins.Add(coinID);
        }
    }

    public bool IsCollected(string coinID)
    {
        return data.collectedCoins.Contains(coinID);
    }

    public override PersistentObject.SaveData Save()
    {
        if (!CanSave())
            return null;

        data.saveID = saveID;
        return data;
    }

    public override bool Load(PersistentObject.SaveData loadedData)
    {
        if (!(loadedData is SaveData savedData))
            return false;

        data = savedData;

        return true;
    }
}