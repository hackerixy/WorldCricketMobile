extends Node3D

const TEAMS := ["India", "Australia", "England", "Pakistan", "New Zealand", "South Africa", "Sri Lanka", "Bangladesh", "Afghanistan", "West Indies", "Ireland", "Zimbabwe", "Netherlands", "Scotland", "Nepal", "USA", "UAE", "Oman", "Namibia", "Papua New Guinea"]
const BALL_START := Vector3(0, 1.25, -15.0)
var runs := 0
var wickets := 0
var balls := 0
var max_balls := 12
var active := false
var innings_over := false
var delivery_time := 0.0
var ball: MeshInstance3D
var delivery: Tween
var score_label: Label
var over_label: Label
var status_label: Label
var team_label: Label
var bowl_button: Button
var hit_button: Button

func _ready() -> void:
    randomize()
    _build_ground()
    _build_ui()
    _refresh()
    _status("Tap BOWL to start")

func _build_ground() -> void:
    var world := WorldEnvironment.new()
    var env := Environment.new()
    env.background_mode = Environment.BG_COLOR
    env.background_color = Color(0.035, 0.12, 0.075)
    env.ambient_light_source = Environment.AMBIENT_SOURCE_COLOR
    env.ambient_light_color = Color(0.75, 0.8, 0.72)
    env.ambient_light_energy = 0.8
    world.environment = env
    add_child(world)
    var sun := DirectionalLight3D.new()
    sun.rotation_degrees = Vector3(-52, -25, 0)
    sun.light_energy = 1.2
    add_child(sun)
    var camera := Camera3D.new()
    camera.position = Vector3(0, 11, 23)
    camera.rotation_degrees = Vector3(-22, 0, 0)
    camera.fov = 55
    add_child(camera)
    camera.current = true
    _box("Outfield", Vector3(0, -0.6, 0), Vector3(66, 1, 56), Color(0.1, 0.36, 0.16))
    _box("Pitch", Vector3(0, -0.02, -1.5), Vector3(5.5, 0.12, 25), Color(0.68, 0.53, 0.34))
    _box("Pitch centre", Vector3(0, 0.05, -1.5), Vector3(2.6, 0.03, 24), Color(0.76, 0.64, 0.45))
    for z in [-12.2, 9.2]:
        _box("Crease", Vector3(0, 0.09, z), Vector3(5, 0.025, 0.12), Color(0.96, 0.93, 0.82))
        for x in [-0.34, 0.0, 0.34]:
            _box("Stump", Vector3(x, 0.72, z), Vector3(0.09, 1.35, 0.09), Color(0.92, 0.88, 0.72))
    for i in range(24):
        var a := TAU * float(i) / 24.0
        var stand := _box("Stadium stand", Vector3(sin(a) * 29, 1.1, cos(a) * 24), Vector3(2.5, 3, 5), Color(0.16, 0.2, 0.24))
        stand.rotation.y = -a
    _player(Vector3(0, 0, 8.4), Color(0.12, 0.28, 0.85), true)
    _player(Vector3(0, 0, -13), Color(0.82, 0.19, 0.16), false)
    for i in range(9):
        var a := TAU * float(i) / 9.0
        _player(Vector3(sin(a) * 10, 0, cos(a) * 9), Color(0.9, 0.78, 0.18), false)
    ball = MeshInstance3D.new()
    var sphere := SphereMesh.new()
    sphere.radius = 0.22
    sphere.height = 0.44
    ball.mesh = sphere
    var red := StandardMaterial3D.new()
    red.albedo_color = Color(0.75, 0.045, 0.06)
    ball.material_override = red
    ball.position = BALL_START
    add_child(ball)

func _box(label: String, pos: Vector3, size: Vector3, color: Color) -> MeshInstance3D:
    var n := MeshInstance3D.new()
    n.name = label
    var m := BoxMesh.new()
    m.size = size
    n.mesh = m
    var mat := StandardMaterial3D.new()
    mat.albedo_color = color
    mat.roughness = 0.9
    n.material_override = mat
    n.position = pos
    add_child(n)
    return n

func _player(pos: Vector3, shirt: Color, bat_player: bool) -> void:
    _box("Player body", pos + Vector3(0, 1.1, 0), Vector3(0.72, 1.05, 0.42), shirt)
    _box("Player head", pos + Vector3(0, 1.9, 0), Vector3(0.42, 0.48, 0.42), Color(0.66, 0.43, 0.29))
    _box("Player legs", pos + Vector3(0, 0.35, 0), Vector3(0.62, 0.7, 0.4), Color(0.12, 0.13, 0.16))
    if bat_player:
        var bat_mesh := _box("Bat", pos + Vector3(0.58, 0.75, -0.18), Vector3(0.16, 1.35, 0.34), Color(0.78, 0.59, 0.31))
        bat_mesh.rotation.z = -0.22

func _build_ui() -> void:
    var layer := CanvasLayer.new()
    add_child(layer)
    var panel := ColorRect.new()
    panel.color = Color(0.015, 0.035, 0.045, 0.86)
    panel.position = Vector2(18, 16)
    panel.size = Vector2(390, 118)
    layer.add_child(panel)
    team_label = _label(layer, Vector2(34, 24), 23, "WORLD CRICKET")
    score_label = _label(layer, Vector2(34, 57), 34, "0/0")
    over_label = _label(layer, Vector2(190, 68), 21, "0.0 overs")
    status_label = _label(layer, Vector2(28, 145), 22, "Ready")
    status_label.add_theme_color_override("font_color", Color(1, 0.88, 0.42))
    bowl_button = _button(layer, Vector2(760, 570), Vector2(220, 105), "BOWL")
    bowl_button.pressed.connect(_bowl)
    hit_button = _button(layer, Vector2(1010, 570), Vector2(220, 105), "HIT  🏏")
    hit_button.pressed.connect(_hit)
    var reset := _button(layer, Vector2(1070, 22), Vector2(170, 54), "NEW MATCH")
    reset.add_theme_font_size_override("font_size", 19)
    reset.pressed.connect(_reset)
    var hint := _label(layer, Vector2(28, 665), 16, "BOWL to deliver  •  HIT as the ball reaches the batter")
    hint.add_theme_color_override("font_color", Color(0.9, 0.94, 0.9))

func _label(parent: Node, pos: Vector2, size: int, value: String) -> Label:
    var n := Label.new()
    n.position = pos
    n.text = value
    n.add_theme_font_size_override("font_size", size)
    n.add_theme_color_override("font_color", Color.WHITE)
    parent.add_child(n)
    return n

func _button(parent: Node, pos: Vector2, size: Vector2, value: String) -> Button:
    var n := Button.new()
    n.position = pos
    n.size = size
    n.text = value
    n.add_theme_font_size_override("font_size", 25)
    var style := StyleBoxFlat.new()
    style.bg_color = Color(0.08, 0.39, 0.25)
    style.set_corner_radius_all(18)
    style.set_border_width_all(2)
    style.border_color = Color(0.65, 0.85, 0.7)
    n.add_theme_stylebox_override("normal", style)
    parent.add_child(n)
    return n

func _process(delta: float) -> void:
    if active:
        delivery_time += delta

func _bowl() -> void:
    if active or innings_over:
        return
    active = true
    delivery_time = 0.0
    ball.position = BALL_START
    _status("Ball delivered — time your shot!")
    delivery = create_tween()
    delivery.set_trans(Tween.TRANS_QUAD).set_ease(Tween.EASE_IN)
    delivery.tween_property(ball, "position", Vector3(0, 0.35, 7.5), 1.35)
    delivery.tween_callback(_missed)

func _hit() -> void:
    if not active or innings_over:
        return
    if delivery and delivery.is_running():
        delivery.kill()
    var score := 0
    if delivery_time < 0.88:
        score = 4
    elif delivery_time < 1.16:
        score = 2
    elif delivery_time < 1.42:
        score = 1
    active = false
    balls += 1
    if score == 0:
        wickets += 1
        _status("BOWLED! Timing missed.")
    else:
        score = mini(6, score + randi_range(0, 2))
        runs += score
        _status("SIX!" if score == 6 else ("FOUR!" if score == 4 else "+%d runs" % score))
    _end_ball()

func _missed() -> void:
    if not active:
        return
    active = false
    balls += 1
    wickets += 1
    _status("WICKET! You left the delivery.")
    _end_ball()

func _end_ball() -> void:
    ball.position = BALL_START
    _refresh()
    if wickets >= 10 or balls >= max_balls:
        innings_over = true
        bowl_button.disabled = true
        hit_button.disabled = true
        _status("INNINGS COMPLETE  •  Final score %d/%d" % [runs, wickets])

func _refresh() -> void:
    team_label.text = "INDIA  vs  AUSTRALIA"
    score_label.text = "%d/%d" % [runs, wickets]
    over_label.text = "%d.%d overs" % [int(balls / 6), balls % 6]

func _status(value: String) -> void:
    if is_instance_valid(status_label):
        status_label.text = value

func _reset() -> void:
    if delivery and delivery.is_running():
        delivery.kill()
    runs = 0
    wickets = 0
    balls = 0
    active = false
    innings_over = false
    ball.position = BALL_START
    bowl_button.disabled = false
    hit_button.disabled = false
    _refresh()
    _status("New 2-over match — bowl when ready")
