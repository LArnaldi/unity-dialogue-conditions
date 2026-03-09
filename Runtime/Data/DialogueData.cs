using System;
using UnityEngine;

/// <summary>
/// A single line of dialogue, optionally gated by an InteractionCondition.
/// If condition is null, the line is always shown.
/// If condition is set, the line only appears when condition.IsMet() returns true.
/// </summary>
[Serializable]
public class DialogLine
{
    public int id;

    [Multiline]
    public string text;

    [SerializeField]
    public InteractionCondition condition;
}

/// <summary>
/// ScriptableObject container for a complete dialogue sequence.
/// Assign to a Signpost or NPC to define what they say.
///
/// Create asset: Assets → Create → Dialogue → DialogueData
///
/// How it works:
///   - dialogueLines is an ordered array of DialogLine entries.
///   - Signpost.GetNextValidIndex() iterates the array, skipping lines
///     whose condition.IsMet() returns false.
///   - This gives branching behaviour without any extra data structures.
/// </summary>
[CreateAssetMenu(fileName = "NewDialogue", menuName = "Dialogue/DialogueData")]
public class DialogueData : ScriptableObject
{
    /// <summary>Speaker name shown in the UI (NPC name, "Sign", etc.).</summary>
    public string entityName;

    [SerializeField]
    public DialogLine[] dialogueLines;
}
