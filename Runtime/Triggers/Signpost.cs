using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Example IInteractable implementation: a static signpost with dialogue.
/// Demonstrates how DialogueData + InteractionConditions work together.
///
/// SETUP:
///   1. Add this component to a GameObject with a Collider2D (trigger).
///   2. Assign a DialogueData ScriptableObject.
///   3. Assign an IDialogueView implementation (drag a component implementing IDialogueView).
///   4. Tag the player GameObject as "Player".
///
/// [Portfolio Note] Original version used GameState.Instance.ActivePlayerInteractable.
/// Replaced with a local _isPlayerInRange flag and direct reference management.
/// This makes the component self-contained with no global state dependency.
/// </summary>
public class Signpost : MonoBehaviour, IInteractable
{
    [SerializeField] private DialogueData dialogueData;

    // Assign a MonoBehaviour that implements IDialogueView
    // [Portfolio Note] SerializeField on an interface isn't directly supported.
    // Use a concrete type or a wrapper. See Display/SimpleDialogueView.cs.
    [SerializeField] private SimpleDialogueView dialogueView;

    private int  _currentLineIndex = -1;
    private bool _isPlayerInRange  = false;

    [Space]
    public UnityEvent onDialogueEnded;

    public string GetInteractionPrompt()
    {
        return "Press [X] to read the signpost.";
    }

    public void Interact()
    {
        if (_currentLineIndex == -1)
            StartDialogue();
        else
            ShowNextLine();
    }

    public void StartDialogue()
    {
        _currentLineIndex = GetNextValidIndex(0);
        if (_currentLineIndex == -1)
        {
            Debug.Log("[Signpost] No valid dialogue lines (all conditions unmet).");
            return;
        }
        ShowLine(_currentLineIndex);
    }

    public void ShowNextLine()
    {
        _currentLineIndex = GetNextValidIndex(_currentLineIndex + 1);
        if (_currentLineIndex == -1)
            EndDialogue(true);
        else
            ShowLine(_currentLineIndex);
    }

    /// <summary>
    /// Finds the next line index starting from startIndex whose condition is met.
    /// Returns -1 if no valid line exists.
    /// </summary>
    public int GetNextValidIndex(int startIndex)
    {
        for (int i = startIndex; i < dialogueData.dialogueLines.Length; i++)
        {
            var line = dialogueData.dialogueLines[i];
            if (line.condition == null || line.condition.IsMet())
                return i;
        }
        return -1;
    }

    public void ShowLine(int lineIndex)
    {
        var line = dialogueData.dialogueLines[lineIndex];
        dialogueView?.ShowDialogueLine(line.text);
    }

    public void EndDialogue(bool triggerEvents = false)
    {
        dialogueView?.HideDialogue();
        _currentLineIndex = -1;

        if (_isPlayerInRange)
            dialogueView?.ShowPrompt(GetInteractionPrompt());

        if (triggerEvents)
            onDialogueEnded?.Invoke();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            _isPlayerInRange = true;
            dialogueView?.ShowPrompt(GetInteractionPrompt());

            // [Portfolio Note] Wire to your interaction manager here.
            // Original: GameState.Instance.ActivePlayerInteractable = this;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            _isPlayerInRange = false;
            dialogueView?.HidePrompt();
            EndDialogue();

            // [Portfolio Note] Clear your interaction manager here.
            // Original: GameState.Instance.ActivePlayerInteractable = null;
        }
    }
}
