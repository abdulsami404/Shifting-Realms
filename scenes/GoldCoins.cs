using Godot;
using System;

public partial class GoldCoins : Area2D
{
	private CpuParticles2D coinsParticles;
	private float emmitTimer = 0.35f;
	private bool shouldEmmit = false;
	private bool shouldVaanish = false;
	private Node2d coin;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		if (shouldEmmit)
		{
			
			emmitTimer -= (float)delta;
			if (emmitTimer <= 0)
			{
				
				shouldVaanish = true;
			}
			if (shouldVaanish)
			{
				
				QueueFree();
			}
		}
	}
	private void _on_coins_1_body_entered(Node body)
	{
		coin = GetParent<Node>().GetParent<Node2d>();
		if (body is CharacterBody2d player)
		{
			coinsParticles = GetNode<CpuParticles2D>("CPUParticles2D");
			coinsParticles.Emitting = true;
			coin.addPoint();
			shouldEmmit = true;

		}
	}
}
