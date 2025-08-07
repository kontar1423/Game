extends Sprite2D

func _ready() -> void:
	pass

func _on_visibility_changed() -> void:
	if visible:
		await get_tree().create_timer(1).timeout
		self.visible = false
