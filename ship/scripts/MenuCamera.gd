extends Camera3D

@onready
var tween = create_tween()
var cameraPositionInitial = Vector3(1, -0.6, 1.85)
var cameraPositionFinal = Vector3(1, -0.35, 3.4)

func _ready() -> void:
	tween.set_trans(Tween.TRANS_CUBIC)
	tween.set_ease(Tween.EASE_OUT)
	
	position = cameraPositionInitial
	$CanvasLayer/VBoxContainer.modulate = Color(1, 1, 1, 0)
	
	tween.tween_property(self, "position", cameraPositionFinal, 2.5)
	tween.tween_property($CanvasLayer/VBoxContainer, "modulate", Color(1, 1, 1, 1), 2.5)
	pass

func _process(_delta: float) -> void:
	# self.position = self.position.lerp(cameraPositionFinal, delta)
	pass
