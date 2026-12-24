using Godot;
using System;
using System.ComponentModel.DataAnnotations;

[GlobalClass]
public partial class WalkState : Node, PeacefulState
{
    public CharacterBody3D parentNode {get; set;}
    private StateController controller;
    private string nextState;
    private Timer timer;
    [Export]
    private Marker3D[] Markers;
    private Marker3D currentMarker;
    [Export]
    private float Speed = 2.5f;
    [Export]
    private float TiredWaitTime = 60f;

    public override void _Ready()
    {
        parentNode = NodeExtensions.GetParentOfType<CharacterBody3D>(this);
        controller = GetParent<StateController>();
    }
    public void Enter()
    {
        timer = new Timer();
        timer.OneShot = true;
        timer.WaitTime = TiredWaitTime;
        AddChild(timer);
        timer.Start();

        currentMarker = GetMarker();
    }

    public void Process()
    {
        Vector3 pos = parentNode.GlobalPosition;
        if (currentMarker == null || ((pos - currentMarker.GlobalPosition).Length() < 1f))
        {
            currentMarker = GetMarker();
        }
        Vector3 velocity = (currentMarker.GlobalPosition - pos).Normalized() * Speed;
        velocity.Y = 0f;
        parentNode.Velocity = velocity;
        parentNode.MoveAndSlide();

        if (timer != null && timer.IsStopped())
        {
            nextState = "TiredState";
            Exit();
        }
    }

    public void LeaveSaveZone()
    {
        nextState = "ScaredState";
        Exit();
    }

    private Marker3D GetMarker()
    {
        int index = GD.RandRange(0, Markers.Length - 1);
        currentMarker = Markers[index];
        Vector3 direction = currentMarker.GlobalPosition - parentNode.GlobalPosition;
        direction.Y = 0f;
        if (direction.LengthSquared() < 1f)
        {
            if (index == Markers.Length - 1)
            {
                index = 0;
            }
            else
            {
                index++;
            }
            currentMarker = Markers[index];
        }
        return currentMarker;
    }

    public void Exit()
    {
        controller.ChangeState(nextState);
    }
}
