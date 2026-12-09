using System.Collections;
using UnityEngine;
using Terresquall;

public class AutoSave : MonoBehaviour
{
    private IEnumerator Start()
    {
        yield return null;
        Bench.SaveGameAsync();
    }
}