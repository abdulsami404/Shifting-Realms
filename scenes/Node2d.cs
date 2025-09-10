using Godot;
using System;
// using System.Runtime.CompilerServices;

public partial class Node2d : Node2D
{
	PackedScene Player = (PackedScene)ResourceLoader.Load("res://scenes/Player.tscn");
	CharacterBody2d playerins;
	private int coinCount = 0;
	private int secCount = 0;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		spawnPlayer();
		GD.Print("good not....");
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		Label myLabel = GetNode<Label>("game_UI/UI_manager/Label");
		Label minTime = GetNode<Label>("game_UI/UI_manager/mintime");
		Label secTime = GetNode<Label>("game_UI/UI_manager/sectime");
				Label colon = GetNode<Label>("game_UI/UI_manager/colon");

		secCount = (int)playerins.morphingTimer;
		secTime.Text = secCount.ToString();
		if (secCount < 10)
		{
			secTime.AddThemeColorOverride("font_color", new Color(1, 0, 0));
			minTime.AddThemeColorOverride("font_color", new Color(1, 0, 0));
			colon.AddThemeColorOverride("font_color", new Color(1, 0, 0));
			secTime.Text = "0" + secCount.ToString();
		}
		else if (secCount >= 10)
		{
			secTime.AddThemeColorOverride("font_color", new Color(1, 1, 1));	
           minTime.AddThemeColorOverride("font_color", new Color(1, 1, 1));
			colon.AddThemeColorOverride("font_color", new Color(1,1, 1));
		}
		minTime.Text = "00";
		
		myLabel.Text = coinCount.ToString();
		// GD.Print(playerins.Position);
		if (playerins.isDead)
		{
			GetTree().ReloadCurrentScene();
			spawnPlayer();
			playerins.health = 100;
			playerins.isDead = false;

		}
	}
	private void spawnPlayer()
	{

		playerins = (CharacterBody2d)Player.Instantiate();
		AddChild(playerins);

	}
	private void _on_area_2d_body_entered(Node body)
	{
		if (body is CharacterBody2d characterBody2d)
		{
			characterBody2d.takeDamage(100);
		}
	}
	private void _on_cameralimiter_body_entered(Node body)
	{
		if (body is CharacterBody2d characterBody2d)
		{
			characterBody2d.playerCam = characterBody2d.GetNode<Camera2D>("Camera2D");
			characterBody2d.playerCam.LimitLeft = -50;
		}
	}
	public void addPoint()
	{
		coinCount += 10;
	}
	

}
