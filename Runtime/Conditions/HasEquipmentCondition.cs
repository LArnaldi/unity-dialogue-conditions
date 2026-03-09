using System;
using UnityEngine;

/// <summary>
/// Condition that checks whether a specific equipment item (EquipmentSO) is in the inventory.
/// Supports negation: set negateCondition = true to require the item to be ABSENT.
///
/// [Portfolio Note] Original version used: InventoryManager.Instance.HasItem(equipment)
/// Replaced with an injectable Func delegate for zero coupling to game singletons.
///
/// SETUP:
///   1. Create the asset: Assets → Create → Dialogue → Conditions → Has Equipment
///   2. Assign the EquipmentSO asset and set negateCondition if needed.
///   3. Call Initialize() at runtime:
///
///      hasEquipmentCondition.Initialize(item => InventoryManager.Instance.HasItem(item));
///
/// If Initialize() is never called, IsMet() logs a warning and returns false.
/// </summary>
[CreateAssetMenu(fileName = "HasEquipmentCondition", menuName = "Dialogue/Conditions/Has Equipment")]
public class HasEquipmentCondition : InteractionCondition
{
    [Tooltip("The equipment ScriptableObject to check for.")]
    public EquipmentSO equipment;

    [Tooltip("If true, the condition is met when the player does NOT have the item.")]
    [SerializeField]
    private bool negateCondition = false;

    // Injected at runtime
    private Func<EquipmentSO, bool> _hasItemCheck;

    /// <summary>
    /// Inject the inventory check function before this condition is evaluated.
    /// </summary>
    public void Initialize(Func<EquipmentSO, bool> hasItemCheck)
    {
        _hasItemCheck = hasItemCheck;
    }

    public override bool IsMet()
    {
        if (_hasItemCheck == null)
        {
            Debug.LogWarning("[HasEquipmentCondition] Not initialized. Call Initialize(Func<EquipmentSO,bool>) first.");
            return false;
        }
        return negateCondition ^ _hasItemCheck(equipment);
    }
}
