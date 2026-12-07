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
    # Three continuous seating tiers give the ground a proper stadium bowl.
    for tier in range(3):
        var radius_x := 28.0 + float(tier) * 2.8
        var radius_z := 23.0 + float(tier) * 2.8
        for i in range(48):
            var a := TAU * float(i) / 48.0
            var stand := _box("Stadium tier %d" % tier, Vector3(sin(a) * radius_x, 1.2 + float(tier) * 2.1, cos(a) * radius_z), Vector3(2.2, 2.0, 5.4), Color(0.13 + tier * 0.025, 0.17 + tier * 0.025, 0.22 + tier * 0.025))
            stand.rotation.y = -a
    # Instanced crowd: thousands of spectators without thousands of scene nodes.
    var crowd := MultiMesh.new()
    crowd.transform_format = MultiMesh.TRANSFORM_3D
    crowd.use_colors = true
    var spectator_mesh := CapsuleMesh.new()
    spectator_mesh.radius = 0.11
    spectator_mesh.height = 0.42
    crowd.mesh = spectator_mesh
    crowd.instance_count = 1800
    for i in range(crowd.instance_count):
        var angle := randf() * TAU
        var tier := randi_range(0, 2)
        var rx := 29.0 + float(tier) * 2.8
        var rz := 24.0 + float(tier) * 2.8
        var p := Vector3(sin(angle) * rx, 2.0 + float(tier) * 2.1, cos(angle) * rz)
        var basis := Basis(Vector3.UP, -angle).scaled(Vector3.ONE * randf_range(0.75, 1.15))
        crowd.set_instance_transform(i, Transform3D(basis, p))
        crowd.set_instance_color(i, [Color(0.8,0.12,0.12), Color(0.12,0.3,0.8), Color(0.9,0.78,0.2), Color(0.9,0.9,0.88), Color(0.1,0.55,0.3)][randi_range(0,4)])
    var crowd_node := MultiMeshInstance3D.new()
    crowd_node.multimesh = crowd
    var crowd_mat := StandardMaterial3D.new()
    crowd_mat.vertex_color_use_as_albedo = true
    crowd_mat.roughness = 1.0
    crowd_node.material_override = crowd_mat
    add_child(crowd_node)
    # Four floodlight towers with bright, shadow-casting lamps.
    for x in [-1.0, 1.0]:
        for z in [-1.0, 1.0]:
            var tower_pos := Vector3(x * 31.0, 12.0, z * 26.0)
            _box("Floodlight tower", tower_pos, Vector3(0.35, 24.0, 0.35), Color(0.32,0.35,0.38))
            var lamp := OmniLight3D.new()
            lamp.position = tower_pos + Vector3(0, 10, 0)
            lamp.light_color = Color(0.78, 0.86, 1.0)
            lamp.light_energy = 2.0
            lamp.omni_range = 48.0
            add_child(lamp)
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

func _capsule_part(label: String, pos: Vector3, radius: float, height: float, color: Color) -> MeshInstance3D:
    var part := MeshInstance3D.new()
    part.name = label
    var shape := CapsuleMesh.new()
    shape.radius = radius
    shape.height = height
    part.mesh = shape
    var material := StandardMaterial3D.new()
    material.albedo_color = color
    material.roughness = 0.78
    part.material_override = material
    part.position = pos
    add_child(part)
    return part

func _player(pos: Vector3, shirt: Color, bat_player: bool) -> void:
    # Layered anatomical silhouette rather than the old rectangular mannequin.
    var skin := Color(0.63, 0.39, 0.27)
    var trousers := Color(0.88, 0.88, 0.84)
    _capsule_part("Cricketer torso", pos + Vector3(0, 1.22, 0), 0.31, 0.95, shirt)
    _capsule_part("Cricketer head", pos + Vector3(0, 2.02, 0), 0.19, 0.43, skin)
    _capsule_part("Left upper arm", pos + Vector3(-0.38, 1.35, 0), 0.105, 0.57, shirt)
    _capsule_part("Right upper arm", pos + Vector3(0.38, 1.35, 0), 0.105, 0.57, shirt)
    _capsule_part("Left leg", pos + Vector3(-0.16, 0.48, 0), 0.13, 0.85, trousers)
    _capsule_part("Right leg", pos + Vector3(0.16, 0.48, 0), 0.13, 0.85, trousers)
    if bat_player:
        var bat_mesh := _box("Willow cricket bat", pos + Vector3(0.55, 0.83, -0.18), Vector3(0.13, 1.25, 0.25), Color(0.72, 0.52, 0.27))
        bat_mesh.rotation.z = -0.24
        _capsule_part("Bat grip", pos + Vector3(0.55, 1.47, -0.18), 0.055, 0.3, Color(0.12,0.12,0.12))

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
