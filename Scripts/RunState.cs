using Godot;
using System;

[GlobalClass]
public partial class RunState : Node, State
{
    public CharacterBody3D parentNode {get; set;}
    private StateController controller;
    private string nextState = "WaitState";
    [Export]
    private Vector3 SavePosition = Vector3.Zero;
    [Export]
    private float Speed = 5f;

    public override void _Ready()
    {
        parentNode = NodeExtensions.GetParentOfType<CharacterBody3D>(this);
        controller = GetParent<StateController>();
    }
    public void Enter()
    {
        // Поворот в сторону безопасной точки.
        parentNode.LookAt(SavePosition);
    }

    public void Process()
    {
        // Движение к безопасной позиции
        Vector3 pos = parentNode.GlobalPosition;
        Vector3 velocity = (SavePosition - pos).Normalized() * Speed;
        velocity.Y = 0f;
        parentNode.Velocity = velocity;
        parentNode.MoveAndSlide();
        // Проверка условия для перехода в следующее состояние
        float direction = (SavePosition - parentNode.GlobalPosition).Length();
        if (direction <= 0.5f)
        {
            Exit();
        }
    }

    public void Exit()
    {
        controller.ChangeState(nextState);
    }
}
