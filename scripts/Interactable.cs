using Godot;

public partial class Interactable : Area2D
{
    [Signal] public delegate void ClickedEventHandler(string objectId);

    [Export] public string ObjectId { get; set; } = "";

    private CanvasItem _highlight;

    public override void _Ready()
    {
        // Подсветка при наведении: если внутри есть узел Highlight, показываем его,
        // иначе просто делаем предмет светлее.
        _highlight = GetNodeOrNull<CanvasItem>("Highlight");
        if (_highlight != null) _highlight.Visible = false;

        MouseEntered += () => { if (_highlight != null) _highlight.Visible = true; else Modulate = new Color(1.25f, 1.25f, 1.25f); };
        MouseExited += () => { if (_highlight != null) _highlight.Visible = false; else Modulate = Colors.White; };
    }

    public override void _InputEvent(Viewport viewport, InputEvent @event, int shapeIdx)
    {
        if (@event is InputEventMouseButton mb && mb.Pressed && mb.ButtonIndex == MouseButton.Left)
        {
            EmitSignal(SignalName.Clicked, ObjectId);
        }
    }
}
