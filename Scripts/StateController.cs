using Godot;
using System;
using System.Runtime.Serialization;

[GlobalClass]
public partial class StateController : Node
{
    private String[] StatesID = ["WalkState", "TiredState", "ScaredState"];
    private String currentStateID = "WalkState";
    [Export]
    private Node[] States;
    private State currentState;
    private CharacterBody3D parentNode;

    public override void _Ready()
    {
        int index = Array.IndexOf(StatesID, currentStateID);
        currentState = States[index] as State;
        currentState.Enter();
        GD.Print($"Start {currentStateID}");
    }

    public override void _Process(double delta)
    {
        if (currentState != null)
        {
            currentState.Process();
        }
    }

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
