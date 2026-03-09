using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// uGUI implementation of IDialogueView.
/// Uses TextMeshPro for text and standard Image/RawImage for backgrounds.
///
/// Attach this component to your dialogue canvas GameObject and assign
/// the UI element references in the Inspector.
///
/// Then drag this component into Signpost.dialogueView.
/// </summary>
public class SimpleDialogueView : MonoBehaviour, IDialogueView
{
    [Header("Prompt UI")]
    [SerializeField] private Image promptImage;

    [Header("Dialogue UI")]
    [SerializeField] private RawImage       dialogueBackground;
    [SerializeField] private TextMeshProUGUI dialogueText;

    public bool IsShowingDialogue { get; private set; }

    public void ShowPrompt(string promptText)
    {
        if (promptImage != null)
            promptImage.gameObject.SetActive(true);
    }

    public void HidePrompt()
    {
        if (promptImage != null)
            promptImage.gameObject.SetActive(false);
    }

    public void ShowDialogueLine(string line)
    {
        HidePrompt();

        if (dialogueBackground != null) dialogueBackground.gameObject.SetActive(true);
        if (dialogueText != null)
        {
            dialogueText.gameObject.SetActive(true);
            dialogueText.text = line;
        }

        IsShowingDialogue = true;
    }

    public void HideDialogue()
    {
        if (dialogueBackground != null) dialogueBackground.gameObject.SetActive(false);
        if (dialogueText       != null) dialogueText.gameObject.SetActive(false);
        IsShowingDialogue = false;
    }
}
