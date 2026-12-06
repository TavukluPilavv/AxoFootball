# AxoFootball

A realistic 3D football game project targeting **PC and Android**.

> An original football game inspired by the genre. It does not use eFootball code, branding, player likenesses, or licensed assets.

## Current prototype foundation
- Rigidbody-based player movement and sprinting
- Ball possession and close-control dribbling
- Ground pass, lofted pass, and shot
- Follow camera
- Keyboard prototype controls

## Unity setup
1. Install a current Unity LTS version with **Android Build Support** (SDK, NDK and OpenJDK).
2. Create a 3D (URP recommended) Unity project named AxoFootball.
3. Copy the `Assets/` folder from this repository into the Unity project.
4. Add a football with a Sphere Collider and Rigidbody, then attach `FootballBall`.
5. Add a capsule player with a Rigidbody and attach `FootballPlayerController`; assign the ball and camera.
6. Attach `FootballCameraFollow` to the camera and assign the player target.

### Prototype keyboard controls
- **WASD**: move
- **Shift**: sprint
- **E**: ground pass
- **Q**: lofted pass
- **Space**: shoot
- **Left Ctrl**: close-control dribble toggle

The desktop prototype uses Unity's legacy Input Manager. For Android, add a UI joystick and buttons, attach `FootballTouchControls` to a scene object, assign the player, and wire the joystick's Vector2 change to `Move`, joystick release to `StopMoving`, and action buttons to `GroundPass`, `LoftedPass`, `Shoot`, `SprintPressed` and `SprintReleased`. The touch bridge disables keyboard polling automatically.

## New gameplay systems
- Select the nearest controlled teammate or cycle to the next player with `FootballTeamController`.
- Hold the pressure control to move the selected player toward the ball.
- Mobile action labels can show kick type, kick charge percentage, sprint state, and pressure state with separate UI fill bars.
- `FootballAnimationBridge` forwards movement, sprint, ball-control, pressure, and kick-charge states to an Animator.
- Sprinting consumes stamina; stamina recovers while not sprinting, and the mobile HUD can show the current stamina percentage.
- `FootballTeammateAI` supports Support, Defender, and Winger roles, with optional support anchors and possession-state input.
- `FootballMatchManager` supports halftime, second-half restart, full-time status, and pause/resume calls.
- `FootballTackleController` adds a short-range, cooldown-based ball challenge that can be connected to the mobile tackle button.
- `FootballTeamSelection` provides a simple two-team selection flow using scene roots and UI button callbacks.
- `FootballGoalkeeperController` predicts the ball position and performs a proximity-based automatic save impulse.
- `FootballGoalTrigger` reports goals to `FootballMatchManager`, which updates the score and clock, plays assigned audio clips, and resets kickoff positions.

## Stamina, tactics and match flow setup
- Assign a Filled Image and optional Text to `staminaFill` and `staminaLabel` on `FootballTouchControls`.
- Tune `maximumStamina`, `sprintStaminaDrain`, and `staminaRecovery` on each `FootballPlayerController`. Sprinting drains stamina only while moving; the player returns to normal speed when stamina is exhausted.
- Set each AI player role to Support, Defender, or Winger. Optionally assign `ownGoal`, `supportAnchor`, and call `SetTeamHasPossession(bool)` when your match logic knows which team has the ball.
- Assign `matchStatusText` on `FootballMatchManager` to display first half, halftime, second half, and full-time messages. `PauseMatch()` and `ResumeMatch()` can be connected to pause-menu buttons.

## Tackle and team selection setup
- Add `FootballTackleController` to the controlled player, assign the match ball, and tune tackle range, angle, cooldown, and impulse in the Inspector.
- Assign that component to `FootballTouchControls.tackleController` and connect the tackle button's OnClick event to `Tackle()`.
- Add `FootballTeamSelection` to a scene object, assign the two team root objects, selection panel, and optional label. Connect the two team buttons to `SelectHomeTeam()` and `SelectAwayTeam()`.
- The tackle action is a ball challenge prototype, not a full animation-driven sliding tackle or foul-detection system.

## App icon
- Original icon artwork source: `Assets/AppIcon/AxoFootballIcon.svg`.
- Import the SVG in Unity (install the 2D Vector package if your Unity version requires it), then use the imported sprite/texture in Player Settings > Icon.

## Unity wiring for the match prototype
1. Add `FootballTeamController` to a scene object; assign every controllable teammate and the match ball.
2. Assign that team controller to `FootballTouchControls`. Connect UI buttons to `SwitchPlayer`, `PressurePressed`, and `PressureReleased`; connect pass/shoot buttons to Pointer Down and Pointer Up charge methods.
3. Add `FootballAnimationBridge` to each animated player, then assign that player controller and its Animator. Add Animator parameters with these exact names and types: `Speed` (Float), `Sprinting` (Bool), `HasBall` (Bool), `Pressuring` (Bool), and `ChargingKick` (Bool). Create and assign your own animation clips and transitions; this script only sends parameters.
4. Put `FootballGoalkeeperController` on a goalkeeper with a Rigidbody and assign the ball and goal-center transform.
5. Add `FootballGoalTrigger` to each goal's trigger collider. Set `scoringTeam` to 0 or 1 and assign the same `FootballMatchManager`.
6. Assign score/clock Text fields, audio clips, kickoff ball position, and matching player spawn transforms in the match manager Inspector.

## Referee and restart rules
- `FootballBoundaryTrigger` can award throw-ins, corners, goal kicks, and free kicks at Inspector-assigned restart spots.
- `FootballMatchRules` displays the awarded restart and plays an assigned whistle clip.
- `RegisterFoul` issues yellow cards, sends a player off after a second yellow, or applies a direct red card.
- Sent-off players stop receiving movement input and cannot continue playing.

## Unity setup for match rules
1. Add `FootballMatchRules` to a scene object and assign the ball, message UI, AudioSource, and whistle clip.
2. Place trigger colliders on the touchlines and goal-line areas. Add `FootballBoundaryTrigger` and choose the restart type and awarded team for each area.
3. Assign a restart marker Transform to each trigger so the ball is placed at the correct location.
4. Connect foul detection or referee UI events to `RegisterFoul(offender, directRed)`. This prototype does not yet decide fouls automatically.

## Original stadium, club identity and match presentation
- `AxoFootballStadiumBuilder` can generate a striped 105 x 68 metre pitch, pitch markings, goals, stands, simple crowd blocks and floodlight towers at runtime. Add it to an empty GameObject in a scene and leave `Build On Start` enabled. Generated geometry is a prototype environment, not a finished licensed stadium asset.
- `AxoFootballTeamIdentity` applies custom kit colors and creates a floating team label. Add it to a player/kit root and set the club name, abbreviation and colors in the Inspector. Example club identities are AXO BLUE FC and AXO PURPLE FC.
- `AxoFootballMatchPresentation` creates a runtime scoreboard, match clock and two-button team selection panel. Add it to a scene object and assign the `FootballMatchManager` and `FootballTeamSelection` references. The team-selection component still needs its home/away team root objects assigned so selecting a club activates the correct squad.
- The presentation uses Unity UI (uGUI) and creates an EventSystem if one is not already present. It uses original AxoFootball colors and layout rather than copying eFootball branding, licensed clubs, or proprietary assets.
- For a playable scene, you still need to add player/ball prefabs, colliders, Rigidbody components, goal triggers, spawn points, camera and mobile input bindings. The generated stadium and HUD do not automatically create a complete match simulation.

## One-click Unity starter setup (PC + Android)
This repository now includes a Unity project skeleton targeting **Unity 2022.3.62f1**:
- `Packages/manifest.json` installs Unity UI and required built-in modules.
- `ProjectSettings/ProjectVersion.txt` pins the editor version.
- `Assets/Editor/AxoFootballProjectSetup.cs` adds **AxoFootball > Setup Project and Create Starter Scenes**. Open the project in Unity, wait for package import, then run that command to create enabled menu and match starter scenes and set application identifiers.
- `AxoFootballMainMenu` creates an original title menu with Play and Quit buttons.
- `AxoFootballProceduralPlayer` creates a simple capsule-based player visual with a procedural run cycle. Add it to a player object with `FootballPlayerController`; select team kit colors in the Inspector.
- The generated match scene includes the procedural stadium and match presentation. Add and wire player/ball prefabs, goals, team roots, `FootballMatchManager`, camera target, and touch controls before expecting a complete match.
- **PC build:** in Unity, open File > Build Settings, select Windows/Mac/Linux, ensure both starter scenes are enabled, then Build.
- **Android build:** install Android Build Support (SDK, NDK and OpenJDK) in Unity Hub, switch Build Settings to Android, set orientation and package settings, then Build. Test on a real device.

### Graphics and asset status
The procedural footballer is a lightweight placeholder mesh made from primitives, not eFootball-quality scanned/rigged 3D athletes. The stadium and UI are original prototype graphics. High-fidelity player models, detailed crowd/stadium assets, motion-captured animation clips, audio, and device-tested APK/PC binaries are not included. Add original or properly licensed assets to reach production visual quality. The procedural player animation does not require an Animator Controller; the optional `FootballAnimationBridge` still requires a correctly configured Animator and animation clips.
## Planned milestones
1. Core movement, ball physics, passing, dribbling and shooting
2. Tackling, goalkeeper and teammate AI
3. Match rules, score, timer and team selection
4. Touch controls and Android performance
5. Menus, stadium, animations and online play

All code and assets should be original or appropriately licensed.


## Mobile HUD wiring
- Assign the kick power Image (set Image Type to Filled) to `kickPowerFill`.
- Assign optional Filled Images to `sprintStateFill` and `pressureStateFill`; they switch between empty and full while the corresponding control is held.
- Assign optional Text fields to `kickActionLabel`, `sprintLabel`, and `pressureLabel` to display the action names and states.
- For pass, through-pass, lofted-pass, and shot buttons, wire Pointer Down to the matching `Begin...` method and Pointer Up to `ReleaseKick`. Wire Pointer Exit to `CancelKick` if leaving the button should cancel the kick.
- The joystick's Vector2 callback should call `Move`; its release callback should call `StopMoving`. A second joystick tap within the configured window cancels a charged kick.
- Keep sprint and pressure buttons wired to both their Pressed and Released methods. The touch-control script manages the label and fill state; it does not create the visual UI objects automatically.
