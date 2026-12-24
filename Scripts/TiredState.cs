using Godot;
using System;

[GlobalClass]
public partial class TiredState : Node, PeacefulState
{
    public CharacterBody3D parentNode {get; set;}
    private StateController controller;
    private string nextState = "ScaredState";
    private Marker3D currentMarker;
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

    private Vector3 GetRotation()
    {
        float angle = GD.Randf() * Mathf.Tau;
        Vector3 newRotation = Vector3.Forward.Rotated(Vector3.Up, angle);;
        return newRotation;
    }

    public void Process()
    {
        parentNode.MoveAndSlide();
    }

    public void LeaveSaveZone()
    {
        Exit();
    }
    
    public void Exit()
    {
        controller.ChangeState(nextState);
    }
}
