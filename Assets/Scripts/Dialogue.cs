using UnityEngine;
using TMPro;
using System.Collections;
using UnityEngine.SceneManagement;

public class Dialogue : MonoBehaviour
{
    public TextMeshProUGUI textComponent;
    public float textSpeed;
    private string[] lines;
    private int index;

    [Header("Impostazioni Fine Livello")]
    public GameObject victoryPanel;
    public GameObject heartsCanvas; // <-- NUOVA VARIABILE PER I CUORI

    private bool isFinalDialogue;
    [HideInInspector] public bool dialogueActive;

    private void Awake()
    {
        gameObject.SetActive(false);
    }

    public void StartDialogue(string[] newLines, bool isFinal)
    {
        dialogueActive = true;
        lines = newLines;
        isFinalDialogue = isFinal;
        index = 0;
        textComponent.text = string.Empty;
        gameObject.SetActive(true);
        StopAllCoroutines();
        StartCoroutine(TypeLine());
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            if (textComponent.text == lines[index])
            {
                NextLine();
            }
            else
            {
                StopAllCoroutines();
                textComponent.text = lines[index];
            }
        }
    }

    IEnumerator TypeLine()
    {
        foreach (char c in lines[index].ToCharArray())
        {
            textComponent.text += c;
            yield return new WaitForSeconds(textSpeed);
        }
    }

    void NextLine()
    {
        if (index < lines.Length - 1)
        {
            index++;
            textComponent.text = string.Empty;
            StartCoroutine(TypeLine());
        }
        else
        {
            dialogueActive = false; // Il dialogo finisce

            // 1. SPEGNI IL BOX DEL DIALOGO
            gameObject.SetActive(false);

            if (isFinalDialogue)
            {
                // 2. ATTIVA IL PANNELLO DELLA VITTORIA
                if (victoryPanel != null) victoryPanel.SetActive(true);

                // 3. SPEGNI IL CANVAS DEI CUORI
                if (heartsCanvas != null) heartsCanvas.SetActive(false);

                // Ferma il tempo di gioco
                Time.timeScale = 0f;
            }
        }
    }
}