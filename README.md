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

The scripts currently use Unity's legacy Input Manager for a quick desktop prototype. For Android, create on-screen joystick and action buttons and route their values into the same controller methods. Mobile UI and a complete playable scene are the next milestone.

## Planned milestones
1. Core movement, ball physics, passing, dribbling and shooting
2. Tackling, goalkeeper and teammate AI
3. Match rules, score, timer and team selection
4. Touch controls and Android performance
5. Menus, stadium, animations and online play

All code and assets should be original or appropriately licensed.
