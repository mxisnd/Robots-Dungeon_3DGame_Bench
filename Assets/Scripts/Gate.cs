using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Terresquall;

public class Gate : PersistentObject
{
    public GameObject GateVisual;
    private Collider _gateCollider;
    private Vector3 closedPosition;
    public float OpenDuration = 2.2f;
    public float OpenTargetY = -1.5f;

    private bool isOpen;

    [System.Serializable]
    public new class SaveData : PersistentObject.SaveData
    {
        public bool isOpen;
    }

    private void Awake()
    {
        _gateCollider = GetComponent<Collider>();
        closedPosition = GateVisual.transform.position;
    }

    private void Start()
    {
        Bench.SaveFile currentSave = Bench.GetCurrentSaveFile();

        if (currentSave != null &&
            currentSave.slot == Bench.currentSlot)
        {
            Bench.QuickLoad(this);
        }
    }

    IEnumerator OpenGateAnimation()
    {
        float currentOpenDuration = 0;
        Vector3 startPos = GateVisual.transform.position;
        Vector3 targetPos = startPos + Vector3.up * OpenTargetY;

        while (currentOpenDuration < OpenDuration)
        {
            currentOpenDuration += Time.deltaTime;
            GateVisual.transform.position = Vector3.Lerp(startPos, targetPos, currentOpenDuration / OpenDuration);

            yield return null;
        }

        GateVisual.transform.position = targetPos;
        _gateCollider.enabled = false;
    }

    public void Open()
    {
        if (isOpen)
            return;

        isOpen = true;

        StartCoroutine(OpenGateAnimation());
    }

    public override PersistentObject.SaveData Save()
    {
        if (!CanSave())
            return null;

        return new SaveData
        {
            saveID = saveID,
            isOpen = isOpen
        };
    }

    public override bool Load(PersistentObject.SaveData loadedData)
    {
        SaveData data = loadedData as SaveData;

        if (data == null)
            return false;

        StopAllCoroutines();

        isOpen = data.isOpen;

        if (isOpen)
        {
            GateVisual.transform.position = closedPosition + Vector3.up * OpenTargetY;

            _gateCollider.enabled = false;
        }
        else
        {
            GateVisual.transform.position = closedPosition;
            _gateCollider.enabled = true;
        }

        return true;
    }
}