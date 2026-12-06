extends Node3D

const BLUE := Color(0.08, 0.48, 1.0)
const PURPLE := Color(0.62, 0.20, 0.95)
const GREEN := Color(0.08, 0.38, 0.19)

var player: CharacterBody3D
var ball: RigidBody3D
var camera: Camera3D
var score_blue := 0
var score_purple := 0
var match_seconds := 0.0
var match_started := false
var joystick := Vector2.ZERO
var ui_score: Label
var ui_clock: Label
var ui_message: Label

func _ready() -> void:
	_build_world()
	_build_hud()
	_show_menu()

func _build_world() -> void:
	var world_env := WorldEnvironment.new()
	var env := Environment.new()
	env.background_mode = Environment.BG_COLOR
	env.background_color = Color(0.025, 0.035, 0.075)
	env.ambient_light_source = Environment.AMBIENT_SOURCE_COLOR
	env.ambient_light_color = Color(0.7, 0.78, 1.0)
	env.ambient_light_energy = 0.8
	world_env.environment = env
	add_child(world_env)

	var sun := DirectionalLight3D.new()
	sun.rotation_degrees = Vector3(-55, -25, 0)
	sun.light_energy = 1.25
	add_child(sun)

	_make_box("Pitch", Vector3(0, -0.15, 0), Vector3(34, 0.3, 22), GREEN)
	_make_box("CenterLine", Vector3(0, 0.012, 0), Vector3(0.12, 0.025, 22), Color.WHITE)
	_make_box("CenterStripe", Vector3(0, 0.014, 0), Vector3(0.08, 0.03, 22), Color.WHITE)
	_make_box("LeftGoalBar", Vector3(-16.8, 1.1, 0), Vector3(0.25, 2.2, 7), Color.WHITE)
	_make_box("RightGoalBar", Vector3(16.8, 1.1, 0), Vector3(0.25, 2.2, 7), Color.WHITE)
	_make_box("TopTouchLine", Vector3(0, 0.02, -10.8), Vector3(34, 0.04, 0.12), Color.WHITE)
	_make_box("BottomTouchLine", Vector3(0, 0.02, 10.8), Vector3(34, 0.04, 0.12), Color.WHITE)

	player = CharacterBody3D.new()
	player.name = "AXO_BLUE_Player"
	add_child(player)
	player.position = Vector3(-5, 0.8, 0)
	var capsule := CapsuleMesh.new()
	capsule.radius = 0.42
	capsule.height = 1.65
	var visual := MeshInstance3D.new()
	visual.mesh = capsule
	visual.material_override = _material(BLUE)
	player.add_child(visual)
	var collision := CollisionShape3D.new()
	var shape := CapsuleShape3D.new()
	shape.radius = 0.42
	shape.height = 1.65
	collision.shape = shape
	player.add_child(collision)

	for i in range(5):
		_make_player(Vector3(2.0 + float(i % 3) * 3.2, 0.8, -6.0 + float(i / 3) * 9.0), PURPLE, "Purple_%d" % i)
	for i in range(4):
		_make_player(Vector3(-10.0 + float(i % 2) * 2.0, 0.8, -7.0 + float(i) * 4.5), BLUE, "Blue_%d" % i)

	ball = RigidBody3D.new()
	ball.name = "Football"
	ball.position = Vector3(0, 0.65, 0)
	ball.mass = 0.45
	ball.linear_damp = 0.8
	add_child(ball)
	var sphere := SphereMesh.new()
	sphere.radius = 0.32
	sphere.height = 0.64
	var ball_visual := MeshInstance3D.new()
	ball_visual.mesh = sphere
	ball_visual.material_override = _material(Color.WHITE)
	ball.add_child(ball_visual)
	var ball_collision := CollisionShape3D.new()
	var ball_shape := SphereShape3D.new()
	ball_shape.radius = 0.32
	ball_collision.shape = ball_shape
	ball.add_child(ball_collision)

	camera = Camera3D.new()
	camera.position = Vector3(0, 25, 22)
	camera.rotation_degrees = Vector3(-48, 0, 0)
	camera.current = true
	add_child(camera)

func _build_hud() -> void:
	var layer := CanvasLayer.new()
	add_child(layer)
	var root := Control.new()
	root.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	layer.add_child(root)

	ui_score = Label.new()
	ui_score.text = "AXO BLUE FC  0  -  0  AXO PURPLE FC"
	ui_score.add_theme_font_size_override("font_size", 25)
	ui_score.add_theme_color_override("font_color", Color.WHITE)
	ui_score.position = Vector2(20, 18)
	root.add_child(ui_score)

	ui_clock = Label.new()
	ui_clock.text = "00:00"
	ui_clock.add_theme_font_size_override("font_size", 22)
	ui_clock.position = Vector2(20, 55)
	root.add_child(ui_clock)

	ui_message = Label.new()
	ui_message.text = "AXOFOOTBALL"
	ui_message.add_theme_font_size_override("font_size", 32)
	ui_message.add_theme_color_override("font_color", Color.WHITE)
	ui_message.set_anchors_and_offsets_preset(Control.PRESET_CENTER)
	ui_message.position = Vector2(-150, -110)
	root.add_child(ui_message)

	var menu_button := _button("MAÇA BAŞLA", Vector2(-110, -25), root)
	menu_button.pressed.connect(_start_match)

	var pass_button := _button("PAS", Vector2(-210, 180), root)
	pass_button.pressed.connect(_pass_ball)
	var shoot_button := _button("ŞUT", Vector2(-110, 180), root)
	shoot_button.pressed.connect(_shoot_ball)
	var sprint_button := _button("DEPAR", Vector2(0, 180), root)
	sprint_button.button_down.connect(func(): player.set_meta("sprint", true))
	sprint_button.button_up.connect(func(): player.set_meta("sprint", false))

	var up := _button("▲", Vector2(90, 90), root)
	up.button_down.connect(func(): joystick.y = -1.0)
	up.button_up.connect(func(): joystick.y = 0.0)
	var down := _button("▼", Vector2(90, 150), root)
	down.button_down.connect(func(): joystick.y = 1.0)
	down.button_up.connect(func(): joystick.y = 0.0)
	var left := _button("◀", Vector2(35, 120), root)
	left.button_down.connect(func(): joystick.x = -1.0)
	left.button_up.connect(func(): joystick.x = 0.0)
	var right := _button("▶", Vector2(145, 120), root)
	right.button_down.connect(func(): joystick.x = 1.0)
	right.button_up.connect(func(): joystick.x = 0.0)

func _button(caption: String, offset: Vector2, parent: Control) -> Button:
	var b := Button.new()
	b.text = caption
	b.position = Vector2(get_viewport().get_visible_rect().size.x, get_viewport().get_visible_rect().size.y) * 0.5 + offset
	b.size = Vector2(90, 48)
	b.add_theme_font_size_override("font_size", 17)
	parent.add_child(b)
	return b

func _show_menu() -> void:
	match_started = false
	ui_message.text = "AXOFOOTBALL\nAXO BLUE FC  vs  AXO PURPLE FC\nMAÇA BAŞLA"

func _start_match() -> void:
	match_started = true
	ui_message.text = "MAÇ BAŞLADI!"
	await get_tree().create_timer(2.0).timeout
	if is_instance_valid(ui_message):
		ui_message.text = ""

func _process(delta: float) -> void:
	if not match_started:
		return
	match_seconds += delta
	ui_clock.text = "%02d:%02d" % [int(match_seconds) / 60, int(match_seconds) % 60]
	var input_dir := Vector2.ZERO
	input_dir.x = Input.get_axis("ui_left", "ui_right") + joystick.x
	input_dir.y = Input.get_axis("ui_up", "ui_down") + joystick.y
	if input_dir.length() > 1.0:
		input_dir = input_dir.normalized()
	var speed := 8.0 if player.get_meta("sprint", false) else 5.0
	player.velocity = Vector3(input_dir.x * speed, 0, input_dir.y * speed)
	player.move_and_slide()
	camera.position = Vector3(player.position.x, 25, player.position.z + 22)
	camera.look_at(player.position)

func _pass_ball() -> void:
	if not match_started:
		return
	var direction := Vector3(1, 0.12, 0).normalized()
	ball.apply_central_impulse(direction * 7.0)

func _shoot_ball() -> void:
	if not match_started:
		return
	var direction := Vector3(1, 0.35, -0.05).normalized()
	ball.apply_central_impulse(direction * 15.0)

func _make_player(pos: Vector3, color: Color, node_name: String) -> void:
	var body := StaticBody3D.new()
	body.name = node_name
	body.position = pos
	add_child(body)
	var mesh := MeshInstance3D.new()
	var capsule := CapsuleMesh.new()
	capsule.radius = 0.4
	capsule.height = 1.6
	mesh.mesh = capsule
	mesh.material_override = _material(color)
	body.add_child(mesh)

func _make_box(node_name: String, pos: Vector3, size: Vector3, color: Color) -> void:
	var body := StaticBody3D.new()
	body.name = node_name
	body.position = pos
	add_child(body)
	var mesh := MeshInstance3D.new()
	var box := BoxMesh.new()
	box.size = size
	mesh.mesh = box
	mesh.material_override = _material(color)
	body.add_child(mesh)
	var collision := CollisionShape3D.new()
	var shape := BoxShape3D.new()
	shape.size = size
	collision.shape = shape
	body.add_child(collision)

func _material(color: Color) -> StandardMaterial3D:
	var mat := StandardMaterial3D.new()
	mat.albedo_color = color
	mat.roughness = 0.82
	return mat
