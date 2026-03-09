/// <summary>
/// Abstracts the UI layer from the dialogue logic.
/// Implement this interface with whatever UI technology you use
/// (Unity UI Toolkit, uGUI, TextMeshPro, etc.).
///
/// The Signpost and other interactables depend on this interface,
/// not on a concrete UI implementation — making the system UI-agnostic.
///
/// See Runtime/Display/SimpleDialogueView.cs for a uGUI example implementation.
/// </summary>
public interface IDialogueView
{
    /// <summary>Displays the interaction prompt (e.g. "Press [X] to talk").</summary>
    void ShowPrompt(string promptText);

    /// <summary>Hides the interaction prompt.</summary>
    void HidePrompt();

    /// <summary>Shows a line of dialogue text.</summary>
    void ShowDialogueLine(string line);

    /// <summary>Hides the dialogue panel.</summary>
    void HideDialogue();

    /// <summary>True while the dialogue panel is visible.</summary>
    bool IsShowingDialogue { get; }
}
