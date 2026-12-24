using Godot;
using System;
using System.Runtime.Serialization;

[GlobalClass]
public partial class StateController : Node
{
    private String[] StatesID = ["WalkState", "TiredState", "ScaredState", "RunState","WaitState"];
    private String currentStateID = "WalkState";
    [Export]
    private Node[] States;
    private State currentState;
    private CharacterBody3D parentNode;
    [Export]
    private Area3D SaveZone;
    public override void _Ready()
    {
        parentNode = GetParent<CharacterBody3D>();
        SaveZone.BodyExited += OnBodyExited;

        // Запуск работы первого состояния
        int index = Array.IndexOf(StatesID, currentStateID);
        currentState = States[index] as State;
        currentState.Enter();
        GD.Print($"Start {currentStateID}");
    }

    // Обработка выхода тела из безопасной зоны.
    private void OnBodyExited(Node3D body)
    {
        if (body == parentNode)
        {
            if (currentState is PeacefulState ps)
            {
                ps.LeaveSaveZone();
            }
        }
    }

    // Запуск обновления текущего состояния каждый фрейм
    public override void _Process(double delta)
    {
        if (currentState != null)
        {
            currentState.Process();
        }
    }

    // Метод, который вызывают состояния, если соблюдены все условия и необходим переход в новое состояние.
    public void ChangeState(string newState)
    {
        GD.Print($"{currentStateID} finished");
        currentStateID = newState;
        int index = Array.IndexOf(StatesID, currentStateID);
        currentState = States[index] as State;
        currentState.Enter();
        GD.Print($"{currentStateID} start");
    }
}
