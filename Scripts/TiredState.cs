using Godot;
using System;

[GlobalClass]
public partial class TiredState : Node, PeacefulState
{
    public CharacterBody3D parentNode {get; set;}
    private StateController controller;
    private string nextState = "ScaredState";
    [Export]
    private float Speed = 1f;

    public override void _Ready()
    {
        parentNode = NodeExtensions.GetParentOfType<CharacterBody3D>(this);
        controller = GetParent<StateController>();
    }
    public void Enter()
    {
        Vector3 velocity = GetRotation().Normalized() * Speed;
        parentNode.Velocity = velocity;
    }

    // Генерация направления, в котором в дальнейшем будет двигаться тело
    private Vector3 GetRotation()
    {
        float angle = GD.Randf() * Mathf.Tau;
        Vector3 newRotation = Vector3.Forward.Rotated(Vector3.Up, angle);
        return newRotation;
    }

    public void Process()
    {
        parentNode.MoveAndSlide();
    }

    // Вызов этого метода является единственным условием выхода.
    // Вызов данного метода через некоторое время неизбежен по логике игры (см. README). 
    public void LeaveSaveZone()
    {
        Exit();
    }
    
    public void Exit()
    {
        controller.ChangeState(nextState);
    }
}
