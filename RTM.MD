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
