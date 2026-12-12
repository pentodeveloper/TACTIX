extends StaticBody3D

var base_y := 3.0
var phase := 0.0
var elapsed := 0.0
var game

func _ready() -> void:
	base_y = position.y
	phase = randf() * TAU
	game = get_meta("game")
	var collision := CollisionShape3D.new()
	var shape := SphereShape3D.new()
	shape.radius = 0.68
	collision.shape = shape
	add_child(collision)
	var core := MeshInstance3D.new()
	var sphere := SphereMesh.new()
	sphere.radius = 0.48
	sphere.height = 0.96
	core.mesh = sphere
	var gold := StandardMaterial3D.new()
	gold.albedo_color = Color(0.9, 0.57, 0.2)
	gold.emission_enabled = true
	gold.emission = Color(0.35, 0.12, 0.02)
	core.material_override = gold
	add_child(core)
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

func _process(delta: float) -> void:
	elapsed += delta
	position.y = base_y + sin(elapsed * 1.7 + phase) * 0.45
	rotate_y(delta * 0.7)

func hit() -> void:
	game.drone_destroyed()
	queue_free()
