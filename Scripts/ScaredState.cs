using Godot;
using System;

[GlobalClass]
public partial class ScaredState : Node, State
{
    public CharacterBody3D parentNode {get; set;}
    private StateController controller;
    private string nextState = "WalkState";
    private Timer timer;
    [Export]
    private Vector3 SavePosition = Vector3.Zero;
    private Vector3 startPosition;
    [Export]
    private float Speed = 5f;
    [Export]
    private float ScaredTime = 2f;
    [Export] 
    private float _amplitude = 0.1f;

    public override void _Ready()
    {
        parentNode = NodeExtensions.GetParentOfType<CharacterBody3D>(this);
        controller = GetParent<StateController>();
    }
    public void Enter()
    {
        // Запускается таймер, в рамках которого сущность отражает переход в новое состояние
        timer = new Timer();
        timer.OneShot = true;
        timer.WaitTime = ScaredTime;
        AddChild(timer);
        timer.Start();
        startPosition = parentNode.GlobalPosition;
    }

    public void Process()
    {
        if (timer != null && timer.IsStopped())
        {
            // Движение к безопасной позиции
            Vector3 pos = parentNode.GlobalPosition;
            Vector3 velocity = (SavePosition - pos).Normalized() * Speed;
            velocity.Y = 0f;
            parentNode.Velocity = velocity;
            parentNode.MoveAndSlide();
        }
        else
        {
            // Анимация страха
            float offsetX = (float)GD.RandRange(-_amplitude, _amplitude);
            float offsetZ = (float)GD.RandRange(-_amplitude, _amplitude);
            Vector3 pos = startPosition + new Vector3(offsetX, 0f, offsetZ);
            parentNode.Position = pos;
        }
        // Проверка условия для перехода в следующее состояние
        float direction = (SavePosition - parentNode.GlobalPosition).Length();
        if (direction <= 1.5f)
        {
            Exit();
        }
    }

    public void Exit()
    {
        controller.ChangeState(nextState);
        timer.QueueFree();
    }
}
