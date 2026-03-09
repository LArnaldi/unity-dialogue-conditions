/// <summary>
/// Contract for any object the player can interact with.
///
/// Implementors: Signpost, NPC, Door, Chest, etc.
///
/// Usage:
///   1. Implement IInteractable on your MonoBehaviour.
///   2. Return a prompt string from GetInteractionPrompt() (e.g. "Press [X] to talk").
///   3. Run your interaction logic in Interact().
///   4. Your proximity/trigger system sets a reference to the active IInteractable
///      and calls Interact() when the player presses the interact button.
/// </summary>
public interface IInteractable
{
    /// <summary>Returns the hint displayed to the player when in range.</summary>
    string GetInteractionPrompt();

    /// <summary>Executes the interaction (open dialogue, pick up item, etc.).</summary>
    void Interact();
}
