using System;
using UnityEngine;

/// <summary>
/// Condition that checks whether the player has an item with a given name.
///
/// [Portfolio Note] Original version used: GameState.Instance.HasItem(itemName)
/// Replaced with an injectable Func delegate for zero coupling to game singletons.
///
/// SETUP:
///   1. Create the asset: Assets → Create → Dialogue → Conditions → Has Item
///   2. Set itemName in the Inspector.
///   3. Call Initialize() at runtime to inject your inventory check function:
///
///      hasItemCondition.Initialize(itemName => InventoryManager.Instance.HasItem(itemName));
///
/// If Initialize() is never called, IsMet() logs a warning and returns false.
/// </summary>
[CreateAssetMenu(fileName = "HasItemCondition", menuName = "Dialogue/Conditions/Has Item")]
public class HasItemCondition : InteractionCondition
{
    [SerializeField]
    [Tooltip("The item name to check for in the player's inventory.")]
    private string itemName;

    // Injected at runtime — avoids coupling to a specific inventory singleton.
    private Func<string, bool> _hasItemCheck;

    /// <summary>
    /// Inject the inventory check function before this condition is evaluated.
    /// Called once by your interactable setup code.
    /// </summary>
    public void Initialize(Func<string, bool> hasItemCheck)
    {
        _hasItemCheck = hasItemCheck;
    }

    public override bool IsMet()
    {
        if (_hasItemCheck == null)
        {
            Debug.LogWarning($"[HasItemCondition] Not initialized. Call Initialize(Func<string,bool>) first. Item: '{itemName}'");
            return false;
        }
        return _hasItemCheck(itemName);
    }
}
