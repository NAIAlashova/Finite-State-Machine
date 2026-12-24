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
    private float TiredWaitTime = 10f;
    [Export]
    private Marker3D[] Markers;
    private Marker3D currentMarker;
    [Export]
    private float Speed = 2.5f;

    public override void _Ready()
    {
        parentNode = NodeExtensions.GetParentOfType<CharacterBody3D>(this);
        controller = GetParent<StateController>();
    }
    public void Enter()
    {
        // Запуск таймера условия перехода в другое состояние.
        timer = new Timer();
        timer.OneShot = true;
        timer.WaitTime = TiredWaitTime;
        AddChild(timer);
        timer.Start();

        currentMarker = GetMarker();
    }

    public void Process()
    {
        // Вычисление направления движения.
        Vector3 pos = parentNode.GlobalPosition;
        if (currentMarker == null || ((pos - currentMarker.GlobalPosition).Length() < 1f))
        {
            currentMarker = GetMarker();
        }
        Vector3 velocity = (currentMarker.GlobalPosition - pos).Normalized() * Speed;
        velocity.Y = 0f;
        parentNode.Velocity = velocity;
        parentNode.MoveAndSlide();

        // Проверка на соблюдение условий выхода из данного состояния
        if (timer != null && timer.IsStopped())
        {
            nextState = "TiredState";
            Exit();
        }
    }

    // Вызов данного метода является одним из условий перехода из данного состояния в другое (см. README).
    public void LeaveSaveZone()
    {
        nextState = "ScaredState";
        Exit();
    }

    // Выбор случайного нового маркера из списка предложенных.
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
        parentNode.LookAt(currentMarker.GlobalPosition);
        return currentMarker;
    }

    public void Exit()
    {
        controller.ChangeState(nextState);
        timer.QueueFree();
    }
}
