using UnityEngine;

/// <summary>
/// Example: How to create a custom InteractionCondition.
///
/// This example creates a time-of-day condition that shows different
/// dialogue lines depending on the hour.
///
/// STEPS:
///   1. Create a new script inheriting InteractionCondition.
///   2. Add [CreateAssetMenu] to make it creatable in the Editor.
///   3. Override IsMet() with your logic.
///   4. Create the asset: Assets → Create → Dialogue → Conditions → [your condition].
///   5. Assign it to a DialogLine.condition field in a DialogueData SO.
///
/// That's it. No changes needed to Signpost, DialogueData, or any other class.
/// This is the Strategy Pattern in action.
/// </summary>
[CreateAssetMenu(fileName = "TimeOfDayCondition", menuName = "Dialogue/Conditions/Time Of Day")]
public class TimeOfDayCondition_Example : InteractionCondition
{
    [Tooltip("Hour (0-23) from which this line becomes available.")]
    [SerializeField] private int fromHour = 6;

    [Tooltip("Hour (0-23) until which this line is available (exclusive).")]
    [SerializeField] private int toHour = 18;

    /// <summary>
    /// Returns true if the current real-world hour is within [fromHour, toHour).
    /// Replace with your game's time system if you have one.
    /// </summary>
    public override bool IsMet()
    {
        int currentHour = System.DateTime.Now.Hour;
        return currentHour >= fromHour && currentHour < toHour;
    }
}
