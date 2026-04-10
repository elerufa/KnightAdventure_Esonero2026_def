using UnityEngine;

public class DialogueTrigger : MonoBehaviour
{
    [TextArea(3, 10)]
    public string[] dialogueLines;

    [Header("Impostazioni Avvio/Fine")]
    [Tooltip("Spunta questo per far partire il dialogo appena inizia la scena")]
    public bool playOnStart = false; // <-- NUOVA SPUNTA

    public bool isFinalDialogue = false; // Spunta questo SOLO sull'Inspector dei genitori!

    public Dialogue dialogueManager;

    private void Start()
    {
        // Se playOnStart è vero, fai partire il dialogo in automatico
        if (playOnStart && dialogueManager != null)
        {
            dialogueManager.StartDialogue(dialogueLines, isFinalDialogue);
        }
    }

    private void OnMouseDown()
    {
        // Se NON è impostato per partire da solo, fallo partire al click
        if (!playOnStart && dialogueManager != null)
        {
            dialogueManager.StartDialogue(dialogueLines, isFinalDialogue);
        }
    }
}