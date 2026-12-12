extends StaticBody3D

func hit() -> void:
	var drone = get_meta("drone")
	if is_instance_valid(drone):
		drone.destroy()
