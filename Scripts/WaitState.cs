using Godot;
using System;

[GlobalClass]
public partial class WaitState : Node, PeacefulState
{
    public CharacterBody3D parentNode {get; set;}
    private StateController controller;
    private string nextState = "WalkState";
    private Timer timer;
    [Export]
    private float WaitTime = 2f;
    [Export]
    private float OneRotate = 1f;
    private float rotate = 0f;

    public override void _Ready()
    {
        parentNode = NodeExtensions.GetParentOfType<CharacterBody3D>(this);
        controller = GetParent<StateController>();
    }
    public void Enter()
    {
        // Запуск таймера. "Передышка"
        timer = new Timer();
        timer.OneShot = true;
        timer.WaitTime = WaitTime;
        AddChild(timer);
        timer.Start();
        // Обновление счёта градусов оборота
        rotate = 0f;
    }

    public void Process()
    {
        if (timer != null && timer.IsStopped())
        {
            parentNode.RotateY(Mathf.DegToRad(OneRotate));
            rotate += OneRotate;
            // Проверка количества оборотов, совершённых сущностью
            if (rotate > 360f)
            {
                nextState = "WalkState";
                Exit();
            }
        }
    }

    public void LeaveSaveZone()
    {
        nextState = "ScaredState";
        Exit();
    }

    public void Exit()
    {
        controller.ChangeState(nextState);
        timer.QueueFree();
    }
}
