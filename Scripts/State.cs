using Godot;
using System;

public interface State
{
    CharacterBody3D parentNode {get; set;}
    void Enter();
    void Process();
    void Exit();
}
