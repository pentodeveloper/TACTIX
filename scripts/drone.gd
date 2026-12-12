extends Node3D

var base_y := 3.0
var phase := 0.0
var time := 0.0
var game

func _ready() -> void:
	base_y = position.y
	phase = randf() * TAU
	game = get_meta("game")
	var core := MeshInstance3D.new()
	var mesh := SphereMesh.new()
	mesh.radius = 0.48
	mesh.height = 0.96
	core.mesh = mesh
	var gold := StandardMaterial3D.new()
	gold.albedo_color = Color(0.9, 0.57, 0.2)
	gold.emission_enabled = true
	gold.emission = Color(0.35, 0.12, 0.02)
	core.material_override = gold
	add_child(core)
	var collision := StaticBody3D.new()
	collision.set_script(load("res://scripts/drone_target.gd"))
	var shape_node := CollisionShape3D.new()
	var shape := SphereShape3D.new()
	shape.radius = 0.7
	shape_node.shape = shape
	collision.add_child(shape_node)
	collision.position = Vector3.ZERO
	add_child(collision)
	var ring := MeshInstance3D.new()
	var torus := TorusMesh.new()
	torus.inner_radius = 0.72
	torus.outer_radius = 0.8
	ring.mesh = torus
	ring.rotation.x = PI / 2
	var cyan := StandardMaterial3D.new()
	cyan.albedo_color = Color(0.3, 0.85, 0.92)
	ring.material_override = cyan
	add_child(ring)
	collision.set_meta("drone", self)

func _process(delta: float) -> void:
	time += delta
	position.y = base_y + sin(time * 1.7 + phase) * 0.45
	rotation.y += delta * 0.7

func destroy() -> void:
	game.drone_destroyed()
	queue_free()
