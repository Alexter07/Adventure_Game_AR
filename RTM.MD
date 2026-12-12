# Requirements Traceability Matrix (RTM)

## Lesson 01 — Dungeon and Player

### Verification Results

- Build: Successful.
- Automated tests: 21 passed, 0 failed, 0 skipped.
- Manual scenarios: All passed.
- Configuration: Release (Windows Smart App Control blocked Debug tests).

| Requirement / Reference | Implementation / Artifact | Verification / Evidence | Status | Notes |
| --- | --- | --- | --- | --- |
| AGB-FR-001 | Room constructor and Connect | RoomTests and RoomConnectionTests passed | VERIFIED | Three interconnected rooms |
| AGB-FR-002 | ShowRoom and LOOK | Manual room descriptions and LOOK passed | PARTIAL | Visible rooms implemented |
| AGB-FR-003 | Player.TryMove and GO | PlayerTests and manual movement passed | PARTIAL | Closed-door blocking pending |
| AGB-FR-004 | Missing-neighbor and invalid-direction handling | GO NORTH and GO UP rejection passed | PARTIAL | Invalid movement rejected |
| AGB-NFR-001–003 | Console interface and input guards | InputTests, manual grammar, whitespace and EOF passed | PARTIAL | Introductory command set |
| AGB-RULE-003 | Persistent CurrentRoom reference | PlayerTests and manual movement and LOOK passed | PARTIAL | Player location persists |

## Lesson 02 - Items and Inventory

### Verification Results

- Build: Successful.
- Automated tests: 32 passed, 0 failed, 0 skipped.
- Manual scenarios: All five passed.
- Configuration: Release.

| Requirement / Reference | Implementation / Artifact | Verification / Evidence | Status | Notes |
| --- | --- | --- | --- | --- |
| AGB-FR-008 | Room.Items, PlaceItem, ShowRoom | Room-collection test; Gallery LOOK | VERIFIED | Several collectible items in one room. |
| AGB-FR-009 | Player.TryTake, TAKE branch | Transfer and rejection tests; manual TAKE | VERIFIED | Current-room item selection. |
| AGB-FR-010 | Player.Inventory, ShowInventory | Multi-item test; empty and populated INVENTORY | VERIFIED | Multi-item possession and display. |
| AGB-FR-011 | Player.TryDrop, Room.PlaceItem, DROP branch | Drop/retake test; manual route | VERIFIED | Transfer to the current room. |
| AGB-RULE-001 | Initial placement and transfer operations | Source/destination membership checks | PARTIAL | Cross-room setup duplicates are not prevented. |
| AGB-RULE-002 | TryTake, TryDrop | Transfer and rejection tests | VERIFIED | Successful operations move the original reference. |
| AGB-RULE-003 | Persistent room and player collections | Travel/drop/retake tests; manual route | PARTIAL | Item changes persist in this lesson. |
| AGB-FR-002 | Extended ShowRoom | LOOK in the three visible rooms | PARTIAL | Dark-room visibility is not implemented. |
| AGB-FR-001 | Inherited Room.Connect | Room-connection regression tests | VERIFIED | Three interconnected rooms remain available. |
| AGB-FR-003 | Inherited TryMove, GO | Movement regression tests and manual route | PARTIAL | Closed-door blocking is not implemented. |
| AGB-FR-004 | Inherited TryMove, GO | Invalid-direction and absent-exit tests | PARTIAL | Doors and other blockers are not modeled. |
| AGB-NFR-001 | Console command loop | Manual command scenarios | VERIFIED | Current features use a text interface. |
| AGB-NFR-002 | TryTake, TryDrop, console messages | Success and rejection scenarios | PARTIAL | Supported commands provide explanatory feedback. |
| AGB-NFR-003 | Input and target checks, EOF handling | Inherited input tests; malformed-command scenarios | PARTIAL | Supported invalid commands and targets are handled. |


## Lesson 03 - Darkness and Grue

### Verification Results
- Build: Successful.
- Automated tests: Blocked by Windows Application Control (0x800711C7).
- Manual gameplay: Blocked by the same error.
- Debugger inspection: Pending.

| Requirement | Implementation | Status |
| --- | --- | --- |
| AGB-FR-005 | Room lighting and visibility | PARTIAL |
| AGB-FR-006 | Return direction and Grue hazard | PARTIAL |
| AGB-FR-003-004 | Movement and retreat | PARTIAL |
| AGB-FR-024 | Grue defeat | PARTIAL |
| AGB-FR-002 | Room descriptions and visibility | PARTIAL |
| AGB-NFR-006 | Grue encounter messages | IMPLEMENTED - UNVERIFIED |


## Lesson 04 - Command Refactoring

### Verification Results
- Build: Successful.
- Automated tests: 39 passed, 0 failed, 0 skipped.
- Manual gameplay: Tested successfully.
- Configuration: Release.

| Requirement / Reference | Implementation / Artifact | Verification / Evidence | Status | Notes |
| --- | --- | --- | --- | --- |
| AGB-FR-002 | LookCommand | Manual LOOK | PARTIAL | Existing visibility preserved |
| AGB-FR-003-004 | GoCommand | Movement tests | PARTIAL | Existing movement preserved |
| AGB-FR-005-006 | Shared Grue enforcement | GrueCommandTests | PARTIAL | Lamp pending |
| AGB-FR-008-011 | TakeCommand, DropCommand, InventoryCommand | Automated and manual tests | PARTIAL | Existing inventory behavior preserved |
| AGB-NFR-006 | ICommand.DescribeInterruptedAttempt | CommandDispatchTests | VERIFIED | Polymorphic narration |
| Lesson 04 | ICommand and five concrete commands | 39 automated tests passed | VERIFIED | Command refactoring completed |


## Lesson 05 - Lamp

### Verification Results
- Build: Successful.
- Automated tests: 48 passed, 0 failed, 0 skipped.
- Manual gameplay: Passed.
- Configuration: Release.

| Requirement / Reference | Implementation / Artifact | Verification / Evidence | Status | Notes |
| --- | --- | --- | --- | --- |
| AGB-FR-002 | ShowRoom and light detection | Manual LOOK | PARTIAL | Lamp visibility implemented |
| AGB-FR-005 | Room and Lamp lighting | LampTests and manual gameplay | VERIFIED | Carried and dropped light |
| AGB-FR-006 | Grue hazard and Lamp exceptions | Automated and manual tests | PARTIAL | Safe reactivation and retreat |
| Lesson 05 | Lamp inheritance and UseCommand | 48 automated tests passed | VERIFIED | Lamp functionality implemented |


## Lesson 06 - Doors, Keys and Locks

### Verification Results
- Build: Successful.
- Automated tests: 57 passed, 0 failed, 0 skipped.
- Manual gameplay: Passed.
- Configuration: Release.

| Requirement / Reference | Implementation / Artifact | Verification / Evidence | Status | Notes |
| --- | --- | --- | --- | --- |
| AGB-FR-002 | ShowRoom door descriptions | Manual LOOK | PARTIAL | Door states displayed |
| AGB-FR-003-004 | Player.TryMove and Door | Automated and manual tests | PARTIAL | Closed passages block movement |
| Lesson 06 | Door and OpenCommand | DoorTests and manual gameplay | VERIFIED | Locked doors require matching keys |
| Lesson 06 | Shared door state | Movement and LOOK from both rooms | VERIFIED | Door remains open on both sides |


## Lesson 07 - Levers and World-State

### Verification Results
- Build: Successful.
- Automated tests: 65 passed, 0 failed, 0 skipped.
- Manual gameplay: Passed.
- Configuration: Release.

| Requirement / Reference | Implementation / Artifact | Verification / Evidence | Status | Notes |
| --- | --- | --- | --- | --- |
| AGB-FR-001 | Room.Connect and Lever | LeverTests and manual movement | PARTIAL | Dynamic room connections |
| AGB-FR-002 | ShowRoom mechanism display | Manual LOOK | PARTIAL | Lever state displayed |
| AGB-FR-003-004 | Player.TryMove | Automated and manual tests | PARTIAL | New passage becomes accessible |
| AGB-RULE-003 | Persistent world-state | Manual return to Storage | PARTIAL | Passage remains connected |
| Lesson 07 | Lever and InteractCommand | LeverTests and manual gameplay | VERIFIED | Activation and repeated interaction work |


## Lesson 08 - Goblins

### Verification Results
- Build: Successful.
- Automated tests: 76 passed, 0 failed, 0 skipped.
- Manual gameplay: Passed.
- Configuration: Release.

| Requirement / Reference | Implementation / Artifact | Verification / Evidence | Status | Notes |
| --- | --- | --- | --- | --- |
| AGB-FR-002 | ShowRoom creature display | Manual LOOK | PARTIAL | Goblin displayed |
| AGB-FR-003-004 | Player.TryMove | GoblinTests and manual gameplay | PARTIAL | Guarded movement blocked |
| AGB-FR-024 | Player defeat and terminal handling | Automated and manual tests | PARTIAL | Goblin defeat terminates game |
| Lesson 08 | Goblin and PlayerHealth | GoblinTests | VERIFIED | Health transitions and guarded passage |
| Lesson 08 | Program terminal handling | Manual gameplay | VERIFIED | Game ends upon defeat |


## Lesson 09 - Potions and Weapons

### Verification Results
- Build: Successful.
- Automated tests: 87 passed, 0 failed, 0 skipped.
- Manual gameplay: Passed.
- Configuration: Release.

| Requirement / Reference | Implementation / Artifact | Verification / Evidence | Status | Notes |
| --- | --- | --- | --- | --- |
| AGB-FR-002 | ShowRoom | Manual LOOK | PARTIAL | Defeated creature removed |
| AGB-FR-003-004 | Player.TryMove | Manual movement | PARTIAL | Passage accessible after combat |
| Lesson 09 | Potion and Player | ItemUseTests and manual gameplay | VERIFIED | Healing and potion consumption |
| Lesson 09 | Weapon and Goblin | ItemUseTests and manual gameplay | VERIFIED | Goblin defeated |
| Lesson 09 | Item.TryUse and UseCommand | Automated and manual tests | VERIFIED | Polymorphic item behavior |
| Lesson 09 | Inventory | Manual INVENTORY | VERIFIED | Consumed potion removed |


## Lesson 10 - Treasure Chests and Victory

### Verification Results
- Build: Successful.
- Automated tests: 98 passed, 0 failed, 0 skipped.
- Manual gameplay: Passed.
- Complete victory sequence: Passed.
- Configuration: Release.

| Requirement / Reference | Implementation / Artifact | Verification / Evidence | Status | Notes |
| --- | --- | --- | --- | --- |
| Lesson 10 | TreasureChest | TreasureChestTests and manual gameplay | VERIFIED | Locked chest requires key |
| Lesson 10 | TreasureChest.TryOpen | Automated and manual tests | VERIFIED | Treasure released only once |
| Lesson 10 | IOpenable and OpenCommand | Automated and manual tests | VERIFIED | Doors and chests share interface |
| Lesson 10 | IInteractable and InteractCommand | InteractableTests and manual gameplay | VERIFIED | Lever activation preserved |
| Lesson 10 | Room and ShowRoom | Manual LOOK | VERIFIED | Chest state and treasure displayed |
| Lesson 10 | Program victory condition | Complete gameplay sequence | VERIFIED | Taking Treasure triggers victory |
| Lesson 10 | Program terminal handling | Manual gameplay | VERIFIED | Game terminates after victory |


## Final Baseline Door Correction

- Build: Successful.
- Automated tests: 98 passed, 0 failed, 0 skipped.
- Manual verification: Passed.
- Existing gameplay test setup updated to open the Wooden Door.

| Requirement / Reference | Implementation / Artifact | Verification / Evidence | Status | Notes |
| --- | --- | --- | --- | --- |
| AGB-FR-014 | Program.cs and Door.cs | Automated tests and manual gameplay | VERIFIED | Initially locked Iron Door and initially unlocked closed Wooden Door |
| AGB-FR-003-004 | Player.TryMove | Manual gameplay | VERIFIED | Closed door blocks movement |
| AGB-RULE-003 | Shared Door instance | Manual round trip | VERIFIED | Door state persists on both sides |


## Final GDD Requirements Traceability Matrix

Reference: Adventure Game GDD v1.7.0.

### Final Verification - December 12, 2026

- GitHub default branch: lesson-10.
- Fresh clone: Successful.
- Restore: Successful (3.0 seconds).
- Release build: Successful (6.5 seconds).
- Automated tests: 98 passed, 0 failed, 0 skipped.
- Complete victory sequence from fresh clone: Passed.
- Release configuration used due to earlier Windows Application Control restrictions.

| Requirement ID | Status | Evidence (Component, Artifact, Source File) | Notes |
|---|---|---|---|
| AGB-FR-001 | VERIFIED | Room.cs, Program.cs, RoomConnectionTests | Interconnected dungeon rooms |
| AGB-FR-002 | VERIFIED | Program.cs, LookCommand.cs | Visible descriptions and contents |
| AGB-FR-003 | VERIFIED | Player.cs, GoCommand.cs, PlayerTests | Movement and closed-door blocking |
| AGB-FR-004 | VERIFIED | PlayerTests, DoorTests, GoblinTests | Invalid and blocked movement |
| AGB-FR-005 | VERIFIED | Program.cs, DarknessStateTests, GrueCommandTests | Darkness and illumination |
| AGB-FR-006 | VERIFIED | Program.cs, GrueCommandTests | Hazard precedence and safe exceptions |
| AGB-FR-007 | VERIFIED | Lamp.cs, UseCommand.cs, GrueCommandTests | Lamp toggling and persistent illumination |
| AGB-FR-008 | VERIFIED | Room.cs, ItemTests | Room item collections |
| AGB-FR-009 | VERIFIED | Player.cs, TakeCommand.cs, TakeTests | Item collection |
| AGB-FR-010 | VERIFIED | Player.cs, InventoryCommand.cs | Multiple carried items and inventory display |
| AGB-FR-011 | VERIFIED | Player.cs, DropCommand.cs | Items returned to current room |
| AGB-FR-012 | VERIFIED | UseCommand.cs, ItemUseTests | Carried item usage |
| AGB-FR-013 | VERIFIED | Lamp.cs, Potion.cs, Weapon.cs, ItemUseTests | Distinct item effects |
| AGB-FR-014 | VERIFIED | Program.cs, Door.cs, TreasureChest.cs | Locked and unlocked closed objects |
| AGB-FR-015 | VERIFIED | DoorTests, TreasureChestTests, GrueCommandTests | Compatible keys and persistent ownership |
| AGB-FR-016 | VERIFIED | IOpenable.cs, OpenCommand.cs | Opening and repeated opening |
| AGB-FR-017 | VERIFIED | Lever.cs, InteractCommand.cs, LeverTests | Persistent passage activation |
| AGB-FR-018 | VERIFIED | Room.cs, GoblinTests | Room creature management |
| AGB-FR-019 | VERIFIED | Program.cs, Goblin.cs, GrueCommandTests | Distinct creature behavior |
| AGB-FR-020 | VERIFIED | Player.cs, GoblinTests, ItemUseTests | Wounding, defeat and creature removal |
| AGB-FR-021 | VERIFIED | TreasureChest.cs, Program.cs | Initially locked treasure chest |
| AGB-FR-022 | VERIFIED | TreasureChestTests, GrueCommandTests | Treasure released after opening |
| AGB-FR-023 | VERIFIED | Program.cs, fresh-clone gameplay | Obtaining treasure triggers victory |
| AGB-FR-024 | VERIFIED | PlayerHealth.cs, GrueCommandTests, GoblinTests | Defeat terminates gameplay |
| AGB-FR-025 | VERIFIED | Program.cs, manual QUIT | Voluntary termination |
| AGB-RULE-001 | VERIFIED | Program.cs, Room.cs, Player.cs | Unique initial placement and item transfers |
| AGB-RULE-002 | VERIFIED | Player.cs, TakeTests, manual DROP | Inventory transfers |
| AGB-RULE-003 | VERIFIED | DoorTests, LeverTests, ItemUseTests | Persistent world state |
| AGB-RULE-004 | VERIFIED | Item.cs, OpenCommand.cs, InteractCommand.cs | Unsupported actions rejected |
| AGB-RULE-005 | VERIFIED | Lamp.cs, Potion.cs, Weapon.cs | Polymorphic behavior |
| AGB-NFR-001 | VERIFIED | Program.cs, manual gameplay | Console interface |
| AGB-NFR-002 | VERIFIED | Command implementations, manual gameplay | Explanatory feedback |
| AGB-NFR-003 | VERIFIED | InputTests, CommandDispatchTests, GrueCommandTests | Input validation and safe rejection |
| AGB-NFR-004 | PARTIAL | Automated tests and repeatable gameplay paths | Victory path verified; final demonstration recording pending |
| AGB-NFR-005 | VERIFIED | README.MD, solution, fresh-clone verification | Restore, build, test and run successful in Release |
| AGB-NFR-006 | VERIFIED | ICommand.cs, GrueCommandTests | Context-sensitive Grue narration |

### Verification Notes

Earlier Lesson 03 execution restrictions were overcome in later
Release builds. The final automated suite passes, including the
inherited darkness and Grue tests. The original Lesson 03 debugger
inspection was not independently confirmed.

The consolidated matrix records final verification status and
supplements the historical lesson entries above.

