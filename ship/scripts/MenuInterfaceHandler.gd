extends VBoxContainer

func _ready() -> void:
	pass

func _process(_delta: float) -> void:
	pass


func singleplayer_pressed() -> void:
	get_tree().change_scene_to_file("res://assets/scenes/scene.tscn")
	pass
