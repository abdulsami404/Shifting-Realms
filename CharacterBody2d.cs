using Godot;
using System;
// using System.Numerics;
public partial class CharacterBody2d : CharacterBody2D
{
	public const float Speed = 300.0f;
	private Vector2 velocity;
	public int health = 100;
	public bool isDead = false;
	private bool isjumping = false;
	private bool isDashing = false;
	private float dashTimer = 1f;
	private float dashSpeed = 600f;
	private bool shouldDash = true;
	private float dashdir;
	public  float JumpVelocity = -400.0f;
	private bool shouldMorph = true;
	private bool isWolf = false;
	private bool isPlayer = true;
	private bool isMorphable = true;
	private bool isTakingDamage = false;
	public float DamageDir = 0f;
	public bool isAttacking = false;
	public float morphingTimer = 25f;
	private AnimatedSprite2D wolf_anim;
	public Camera2D playerCam;
	private AnimatedSprite2D player_anim;
	private CollisionShape2D wolfCollision;
	private CollisionShape2D playerCollision;
	private CpuParticles2D morphingParticles;
	private CpuParticles2D damageParticles;
	private Vector2 direction = Vector2.Zero;

	public override void _PhysicsProcess(double delta)
	{
		
		if (!isTakingDamage) { movement(delta); }
		morphing(delta);
		Animations(delta);
		FloorSnapLength = 4f;
		if (isTakingDamage)
		{
			velocity.X = Mathf.Lerp(velocity.X, 1000 * DamageDir, 2f);
			isTakingDamage = false;
			damageParticles = GetNode<CpuParticles2D>("damageParticle");
		damageParticles.Emitting = true;

		}

		// Add the gravity.

		Velocity = velocity;
		MoveAndSlide();
		// MoveAndSlide(new Vector2(0, 4));
	}
	private void morphing(double delta)
	{
		wolf_anim = GetNode<AnimatedSprite2D>("wolf_anim");
		player_anim = GetNode<AnimatedSprite2D>("player_anim");
		wolfCollision = GetNode<CollisionShape2D>("wolf_collision");
		playerCollision = GetNode<CollisionShape2D>("player_collision");
		morphingParticles = GetNode<CpuParticles2D>("CPUParticles2D");
		if (Input.IsActionPressed("morphing") && isMorphable)
		{
			morphingParticles.Emitting = true;

			wolf_anim.Visible = true;
			player_anim.Visible = false;

			wolfCollision.Disabled = false;
			playerCollision.Disabled = true;
			isMorphable = false;
			isPlayer = false;
			isWolf = true;
		}
		if (!isMorphable)
		{

			// Morphing timer logic
			if (shouldMorph) { morphingTimer -= (float)delta; }
			if (morphingTimer <= 0)
			{
				morphingTimer = 0;
				morphingParticles.Emitting = true;

				wolf_anim.Visible = false;
				player_anim.Visible = true;

				wolfCollision.Disabled = true;
				playerCollision.Disabled = false;
				shouldMorph = false;
				isWolf = false;
				isPlayer = true;
			}
			if (!shouldMorph)
			{
				morphingTimer += (float)delta;
				if (morphingTimer >= 24f)
				{
					morphingTimer = 25f;
					isMorphable = true;
					shouldMorph = true;
				}
			}
		}


	}
	private void Animations(double delta)
	{
		wolf_anim = GetNode<AnimatedSprite2D>("wolf_anim");
		player_anim = GetNode<AnimatedSprite2D>("player_anim");
		if (isWolf)
		{
			if (isjumping && !isDashing) { wolf_anim.Play("wolf_jump"); }
			if (isDashing) { wolf_anim.Play("wolf_attack"); }
			else if (!isjumping && !isDashing) { wolf_anim.Play("wolf_idle"); }
		}
		if (isPlayer)
		{
			if (isjumping) { player_anim.Play("player_jump"); }
			else { player_anim.Play("player_idle"); }
		}
	}
	private void movement(double delta)
	{
		

		wolf_anim = GetNode<AnimatedSprite2D>("wolf_anim");
		player_anim = GetNode<AnimatedSprite2D>("player_anim");
		velocity = Velocity;
		if (!IsOnFloor())
		{
			velocity += GetGravity() * (float)delta;
			
		}
		if (IsOnFloor()) { isjumping = false; }

		// Handle Jump.
		if (Input.IsActionJustPressed("ui_accept") && IsOnFloor())
		{
			velocity.Y = JumpVelocity;
			isjumping = true;
		}

		// Get the input direction and handle the movement/deceleration.
		// As good practice, you should replace UI actions with custom gameplay actions.
		 direction = Input.GetVector("ui_left", "ui_right", "ui_up", "ui_down");



		if (Input.IsActionPressed("ui_right"))
		{
			wolf_anim.FlipH = true;
			player_anim.FlipH = false;
			dashdir = 1f;

		}
		else if (Input.IsActionPressed("ui_left"))
		{
			wolf_anim.FlipH = false;
			player_anim.FlipH = true;
			dashdir = -1f;
		}

		if (!isWolf)
		{
			shouldDash = false;
			isDashing = false;
		}
		if (Input.IsActionJustPressed("attack") && isWolf && shouldDash)
		{
			isDashing = true;
			isAttacking = true;
		}
		if (!isDashing)
		{
			dashTimer += (float)delta;
			if (dashTimer >= 1f)
			{
				dashTimer = 1f;
				shouldDash = true;
			}
		}
		if (dashTimer <= 0f)
		{
			dashTimer = 0f;
			isDashing = false;
			shouldDash = true;
			isAttacking = false;
		}
		

		if (isDashing)
		{
			velocity.X = dashSpeed * dashdir;
			dashTimer -= (float)delta;
		}
		else if (direction != Vector2.Zero && !isDashing)
		{
			velocity.X = direction.X * Speed;
		}
		else
		{
			velocity.X = Mathf.MoveToward(Velocity.X, 0, Speed);
		}
	}
	public void takeDamage(int Damage)
	{
		health -= Damage;
		isTakingDamage = true;
		
		if (health <= 0)
		{
			isDead = true;
			QueueFree();
		}
	}
}
