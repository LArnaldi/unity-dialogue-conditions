using UnityEngine;

/// <summary>
/// Base ScriptableObject for all dialogue conditions.
/// This is the Strategy Pattern base — each subclass implements
/// a different condition check while sharing the same IsMet() interface.
///
/// Create new conditions by:
///   1. Create a new class inheriting from InteractionCondition.
///   2. Add [CreateAssetMenu] to make it creatable in the Editor.
///   3. Override IsMet() with your condition logic.
///   4. Assign the SO asset to a DialogLine.condition field.
///
/// See Examples/CustomCondition_Example.cs for a walkthrough.
/// </summary>
public class InteractionCondition : ScriptableObject
{
    /// <summary>
    /// Returns true if this condition is satisfied.
    /// Base implementation always returns true (no condition = always show).
    /// </summary>
    public virtual bool IsMet()
    {
        return true;
    }
}
