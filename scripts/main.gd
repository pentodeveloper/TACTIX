extends Node3D

const PLAYER_SCRIPT = preload("res://scripts/player.gd")
const DRONE_SCRIPT = preload("res://scripts/drone.gd")

var player: CharacterBody3D
var score := 0
var remaining := 0
var hud: Label
var menu: Control
var objective: Label
var started := false

func _ready() -> void:
	_setup_input()
	_setup_world()
	_setup_player()
	_setup_ui()
	Input.mouse_mode = Input.MOUSE_MODE_VISIBLE

func _setup_input() -> void:
	var bindings := {
		"jump": KEY_SPACE,
		"move_forward": KEY_W,
		"move_back": KEY_S,
		"move_left": KEY_A,
		"move_right": KEY_D
	}
	for action in bindings:
		if not InputMap.has_action(action):
			InputMap.add_action(action)
		var key_event := InputEventKey.new()
		key_event.physical_keycode = bindings[action]
		InputMap.action_add_event(action, key_event)

func _setup_world() -> void:
	var world_env := WorldEnvironment.new()
	var environment := Environment.new()
	environment.background_mode = Environment.BG_SKY
	var sky := Sky.new()
	var sky_material := ProceduralSkyMaterial.new()
	sky_material.sky_top_color = Color(0.12, 0.25, 0.38)
	sky_material.sky_horizon_color = Color(0.72, 0.78, 0.78)
	sky_material.ground_bottom_color = Color(0.20, 0.25, 0.22)
	sky_material.ground_horizon_color = Color(0.48, 0.54, 0.48)
	sky.sky_material = sky_material
	environment.sky = sky
	environment.ambient_light_source = Environment.AMBIENT_SOURCE_COLOR
	environment.ambient_light_color = Color(0.55, 0.64, 0.68)
	environment.ambient_light_energy = 0.8
	world_env.environment = environment
	add_child(world_env)
	var sun := DirectionalLight3D.new()
	sun.rotation_degrees = Vector3(-48, -32, 0)
	sun.light_energy = 1.25
	sun.shadow_enabled = true
	add_child(sun)
	_add_box(Vector3(0, -0.5, 0), Vector3(220, 1, 220), Color(0.27, 0.34, 0.27))
	for i in range(34):
		var x := randf_range(-48, 48)
		var z := randf_range(-48, 48)
		if Vector2(x, z).length() < 12.0:
			continue
		var h := randf_range(2.5, 7.0)
		_add_box(Vector3(x, h / 2.0, z), Vector3(randf_range(2.0, 4.5), h, randf_range(2.0, 4.5)), Color(0.34, 0.39, 0.38))
	for i in range(52):
		var x := randf_range(-55, 55)
		var z := randf_range(-55, 55)
		if Vector2(x, z).length() < 13.0:
			continue
		_add_tree(Vector3(x, 0, z))
	for i in range(8):
		var x := (i - 3.5) * 5.0
		_add_box(Vector3(x, 0.55, -13), Vector3(3, 1.1, 1.2), Color(0.43, 0.5, 0.49))
	_spawn_drones()

func _add_box(pos: Vector3, size: Vector3, color: Color) -> void:
	var body := StaticBody3D.new()
	body.position = pos
	var mesh := MeshInstance3D.new()
	var box := BoxMesh.new()
	box.size = size
	mesh.mesh = box
	var material := StandardMaterial3D.new()
	material.albedo_color = color
	mesh.material_override = material
	body.add_child(mesh)
	var collision := CollisionShape3D.new()
	var shape := BoxShape3D.new()
	shape.size = size
	collision.shape = shape
	body.add_child(collision)
	add_child(body)

func _add_tree(pos: Vector3) -> void:
	var trunk := MeshInstance3D.new()
	var cylinder := CylinderMesh.new()
	cylinder.top_radius = 0.13
	cylinder.bottom_radius = 0.22
	cylinder.height = 1.6
	trunk.mesh = cylinder
	trunk.position = pos + Vector3(0, 0.8, 0)
	var bark := StandardMaterial3D.new()
	bark.albedo_color = Color(0.28, 0.21, 0.14)
	trunk.material_override = bark
	add_child(trunk)
	var crown := MeshInstance3D.new()
	var cone: CylinderMesh = CylinderMesh.new()
	cone.top_radius = 0.0
	cone.bottom_radius = 1.25
	cone.height = 3.2
	crown.mesh = cone
	crown.position = pos + Vector3(0, 2.8, 0)
	var leaves := StandardMaterial3D.new()
	leaves.albedo_color = Color(0.10, 0.25, 0.17)
	crown.material_override = leaves
	add_child(crown)

func _spawn_drones() -> void:
	for i in range(7):
		var drone := StaticBody3D.new()
		drone.set_script(DRONE_SCRIPT)
		drone.position = Vector3(randf_range(-13, 13), randf_range(2.5, 5.5), randf_range(-42, -15))
		drone.set_meta("game", self)
		add_child(drone)
		remaining += 1

func _setup_player() -> void:
	player = CharacterBody3D.new()
	player.set_script(PLAYER_SCRIPT)
	player.position = Vector3(0, 0.1, 8)
	add_child(player)

func _setup_ui() -> void:
	var layer := CanvasLayer.new()
	add_child(layer)
	var root := Control.new()
	root.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	layer.add_child(root)
	var top := Label.new()
	top.text = "TACTIX  /  TRAINING                                      SECTOR 07"
	top.position = Vector2(24, 20)
	top.add_theme_font_size_override("font_size", 18)
	root.add_child(top)
	objective = Label.new()
	objective.text = "Найди учебные дроны"
	objective.position = Vector2(24, 52)
	objective.add_theme_color_override("font_color", Color(0.65, 0.88, 0.94))
	root.add_child(objective)
	hud = Label.new()
	hud.text = "ЗДОРОВЬЕ  100                         СЧЁТ  0000"
	hud.position = Vector2(24, 660)
	hud.add_theme_font_size_override("font_size", 20)
	root.add_child(hud)
	var controls := Label.new()
	controls.text = "WASD — движение  |  Мышь — обзор  |  Space — прыжок  |  Shift — бег  |  ЛКМ — импульс"
	controls.position = Vector2(24, 690)
	controls.add_theme_font_size_override("font_size", 12)
	controls.add_theme_color_override("font_color", Color(0.72, 0.78, 0.8))
	root.add_child(controls)
	menu = PanelContainer.new()
	menu.set_anchors_and_offsets_preset(Control.PRESET_CENTER)
	menu.custom_minimum_size = Vector2(430, 270)
	menu.position -= Vector2(215, 135)
	root.add_child(menu)
	var content := VBoxContainer.new()
	content.add_theme_constant_override("separation", 14)
	menu.add_child(content)
	var title := Label.new()
	title.text = "TACTIX"
	title.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
	title.add_theme_font_size_override("font_size", 48)
	content.add_child(title)
	var subtitle := Label.new()
	subtitle.text = "ТРЕНИРОВОЧНЫЙ ПОЛИГОН"
	subtitle.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
	content.add_child(subtitle)
	var description := Label.new()
	description.text = "Исследуй локацию и порази летающие тренировочные дроны."
	description.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
	description.autowrap_mode = TextServer.AUTOWRAP_WORD_SMART
	content.add_child(description)
	var button := Button.new()
	button.text = "НАЧАТЬ"
	button.custom_minimum_size.y = 48
	button.pressed.connect(_start_game)
	content.add_child(button)

func _start_game() -> void:
	started = true
	menu.hide()
	Input.mouse_mode = Input.MOUSE_MODE_CAPTURED

func _unhandled_input(event: InputEvent) -> void:
	if event.is_action_pressed("ui_cancel"):
		if started:
			Input.mouse_mode = Input.MOUSE_MODE_VISIBLE
			menu.show()
			started = false
		else:
			get_tree().quit()

func drone_destroyed() -> void:
	score += 100
	remaining -= 1
	hud.text = "ЗДОРОВЬЕ  100                         СЧЁТ  %04d" % score
	objective.text = "Осталось дронов: %d" % remaining if remaining > 0 else "Полигон очищен! Тренировка завершена."

func is_game_started() -> bool:
	return started
