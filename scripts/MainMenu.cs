using Godot;

public partial class MainMenu : Control
{
    private Control _about, _confirm;
    private SettingsPanel _settings;

    public override void _Ready()
    {
        _about = GetNode<Control>("AboutPanel");
        _confirm = GetNode<Control>("ConfirmPanel");
        _settings = GetNode<SettingsPanel>("%SettingsPanel");

        GetNode<BaseButton>("%StartButton").Pressed += () => GetTree().ChangeSceneToFile("res://scenes/Game.tscn");
        GetNode<BaseButton>("%SettingsButton").Pressed += () => _settings.Open();
        GetNode<BaseButton>("%AboutButton").Pressed += () => _about.Show();
        GetNode<BaseButton>("%ExitButton").Pressed += () => _confirm.Show();

        GetNode<BaseButton>("%AboutBackButton").Pressed += () => _about.Hide();
        GetNode<BaseButton>("%ConfirmYesButton").Pressed += () => GetTree().Quit();
        GetNode<BaseButton>("%ConfirmNoButton").Pressed += () => _confirm.Hide();
    }
}
