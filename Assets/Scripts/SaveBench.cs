using Terresquall;
using TMPro;
using UnityEngine;

public class SaveBench : SavePoint
{

    [Header("Text Hint")]
    [Tooltip("Optional text that appears when the player is inside the Save Point range.")]
    public TMP_Text textHint;

    [Tooltip("When checked, the text hint is hidden while no valid target is inside the Save Point range.")]
    public bool hideTextHintWhenOutOfRange = true;

    [Tooltip("Text shown when a valid target enters the Save Point range.")]
    public string defaultTextHint = "Press E to Save";

    [Tooltip("Text shown when the game is saving.")]
    public string savingTextHint = "Game Saving...";

    [Tooltip("Text shown after the game has been saved.")]
    public string savedTextHint = "Game Saved";

    protected virtual void OnEnable()
    {
#if ENABLE_INPUT_SYSTEM
        interactKeys.Enable();
#endif
    }

    protected virtual void OnDisable()
    {
#if ENABLE_INPUT_SYSTEM
        interactKeys.Disable();
#endif
    }

    protected override void Start()
    {
        base.Start();

        // Add callbacks to show the saved text when we save.
        Bench.OnSaveBegin += (Bench.SaveFile s, Bench.SaveType t) => {
            if (textHint)
            {
                textHint.text = savingTextHint;
                textHint.gameObject.SetActive(true);
            }
        };
        Bench.OnSaveComplete += (Bench.SaveFile s, Bench.SaveType t) => {
            if (textHint)
            {
                textHint.text = savedTextHint;
                textHint.gameObject.SetActive(true);
            }
        };

        // Set the text to the default and hide it.
        if (textHint)
        {
            textHint.text = defaultTextHint;
            textHint.gameObject.SetActive(!hideTextHintWhenOutOfRange);
        }
    }

    // Override the HandleRangeEntry() function to add our own code to it
    // to reset the text hint and show the text.
    protected override bool HandleRangeEntry(Component other)
    {
        if (base.HandleRangeEntry(other))
        {
            if (textHint)
            {
                textHint.text = defaultTextHint;
                textHint.gameObject.SetActive(true);
            }
            return true;
        }
        return false;
    }

    // Override the HandleRangeExit() function to add our own code to it
    // to reset the text hint and hide it.
    protected override bool HandleRangeExit(Component other)
    {
        if (base.HandleRangeExit(other))
        {
            if (textHint)
            {
                textHint.text = defaultTextHint;
                if (objectsInRange.Count == 0 && hideTextHintWhenOutOfRange)
                    textHint.gameObject.SetActive(false);
            }
            return true;
        }
        return false;
    }
}