@tool
extends RichTextEffect
class_name RichTextTag

# Syntax: [tag][/tag]

# Define the tag name.
var bbcode = "tag"

func _process_custom_fx(char_fx):
	char_fx.visible = false
	return true
