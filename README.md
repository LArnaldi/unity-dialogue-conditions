# Unity Dialogue & Condition System

**Unity 2022+** · **C#** · **Strategy Pattern** · **ScriptableObject Architecture** · **Interface-based Design**

A ScriptableObject-driven dialogue system with an extensible condition system. Dialogue lines are gated by pluggable `InteractionCondition` assets — add new conditions without touching any existing code.

---

## Architecture

```
IInteractable (interface)
└── Signpost : MonoBehaviour, IInteractable
        │
        ├── DialogueData (SO) ─── DialogLine[]
        │                              └── InteractionCondition (SO, optional)
        │                                    ├── HasItemCondition
        │                                    ├── HasEquipmentCondition
        │                                    └── [your custom conditions]
        │
        └── IDialogueView (interface)
                └── SimpleDialogueView : MonoBehaviour, IDialogueView
                        (uGUI implementation — swap for UI Toolkit, etc.)
```

---

## Strategy Pattern: Conditions

Each `InteractionCondition` is a ScriptableObject asset that answers one question: **"is this condition met?"**

```csharp
public class InteractionCondition : ScriptableObject
{
    public virtual bool IsMet() => true;
}
```

Dialogue lines reference a condition asset. If `condition == null`, the line always shows. If `condition.IsMet()` returns false, the line is skipped.

This gives branching behaviour with zero code in the dialogue data layer.

### Built-in Conditions

| Condition | Menu Path | Description |
|---|---|---|
| `HasItemCondition` | Dialogue/Conditions/Has Item | Checks if the player has a named item |
| `HasEquipmentCondition` | Dialogue/Conditions/Has Equipment | Checks if an EquipmentSO is equipped (negatable) |

---

## How to Create a Custom Condition

1. Create a new script:

```csharp
[CreateAssetMenu(menuName = "Dialogue/Conditions/My Condition")]
public class MyCondition : InteractionCondition
{
    [SerializeField] private int requiredLevel = 5;

    public override bool IsMet()
    {
        return PlayerStats.Instance.Level >= requiredLevel;
    }
}
```

2. Create the asset in the Editor (right-click → Create → Dialogue → Conditions → My Condition).
3. Assign the asset to a `DialogLine.condition` in a `DialogueData` SO.

**Nothing else changes.** See `Examples/CustomCondition_Example.cs` for a full example.

---

## IDialogueView: Swap Your UI

The `Signpost` depends on `IDialogueView`, not on any concrete UI class. Implement the interface to use your own UI technology:

```csharp
public interface IDialogueView
{
    void ShowPrompt(string promptText);
    void HidePrompt();
    void ShowDialogueLine(string line);
    void HideDialogue();
    bool IsShowingDialogue { get; }
}
```

A uGUI implementation is provided in `Runtime/Display/SimpleDialogueView.cs`.

---

## How to Set Up a Signpost

1. Create a `DialogueData` asset: right-click → **Create → Dialogue → DialogueData**
2. Add dialogue lines. Optionally assign condition SO assets to individual lines.
3. Add `Signpost` to a GameObject with a `Collider2D` (Is Trigger = true).
4. Assign the `DialogueData` and a `SimpleDialogueView` in the Inspector.
5. Tag the player with `"Player"`.

The Signpost handles Enter/Exit trigger events, prompt display, and line pagination automatically.

---

## Interaction Flow

```
Player enters trigger
    → Signpost.OnTriggerEnter2D → view.ShowPrompt()
Player presses interact
    → Signpost.Interact() → GetNextValidIndex() → view.ShowDialogueLine()
Player presses interact again
    → next valid line (skipping unmet conditions)
No more lines
    → Signpost.EndDialogue() → view.HideDialogue() → onDialogueEnded.Invoke()
Player exits trigger
    → Signpost.OnTriggerExit2D → view.HidePrompt() → EndDialogue()
```

---

## Condition Injection (HasItemCondition, HasEquipmentCondition)

These conditions use `Func<>` delegates instead of singleton calls for clean decoupling:

```csharp
// Wire your inventory system at setup time:
hasItemCondition.Initialize(itemName => InventoryManager.Instance.HasItem(itemName));
hasEquipmentCondition.Initialize(equipment => InventoryManager.Instance.HasItem(equipment));
```

---

## Requirements

- Unity 2022.3+
- TextMeshPro (for `SimpleDialogueView`)
- No third-party dependencies
