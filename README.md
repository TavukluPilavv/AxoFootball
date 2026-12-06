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

## New gameplay systems\n- Select the nearest controlled teammate or cycle to the next player with `FootballTeamController`.\n- Hold the pressure control to move the selected player toward the ball.\n- `FootballGoalkeeperController` predicts the ball position and performs a proximity-based automatic save impulse.\n- `FootballGoalTrigger` reports goals to `FootballMatchManager`, which updates the score and clock, plays assigned audio clips, and resets kickoff positions.\n\n## App icon\n- Original icon artwork source: `Assets/AppIcon/AxoFootballIcon.svg`.\n- Import the SVG in Unity (install the 2D Vector package if your Unity version requires it), then use the imported sprite/texture in Player Settings > Icon.\n\n## Unity wiring for the match prototype\n1. Add `FootballTeamController` to a scene object; assign every controllable teammate and the match ball.\n2. Assign that team controller to `FootballTouchControls`. Connect UI buttons to `SwitchPlayer`, `PressurePressed`, and `PressureReleased`; connect pass/shoot buttons to Pointer Down and Pointer Up charge methods.\n3. Put `FootballGoalkeeperController` on a goalkeeper with a Rigidbody and assign the ball and goal-center transform.\n4. Add `FootballGoalTrigger` to each goal's trigger collider. Set `scoringTeam` to 0 or 1 and assign the same `FootballMatchManager`.\n5. Assign score/clock Text fields, audio clips, kickoff ball position, and matching player spawn transforms in the match manager Inspector.\n\n## Planned milestones
1. Core movement, ball physics, passing, dribbling and shooting
2. Tackling, goalkeeper and teammate AI
3. Match rules, score, timer and team selection
4. Touch controls and Android performance
5. Menus, stadium, animations and online play

All code and assets should be original or appropriately licensed.
