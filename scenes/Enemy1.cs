using Godot;
using System;
// using System.Numerics;
public partial class Enemy1 : CharacterBody2D
{
	public float Speed = 300.0f;
	public float JumpVelocity = -400.0f;
	public float healthMin = 25f;
	public float healthMax = 100f;
	private Vector2 dir = Vector2.Zero;
	private RayCast2D leftRay;
	private RayCast2D rightray;
	private RayCast2D leftAttack;
	private RayCast2D rightAttack;
	private RayCast2D upperRayCast;
	private AnimatedSprite2D enemyAnim;
	private bool isAttacking = false;
	private bool isDead = false;
	private float dyingTimer = .5f;
	private bool isWalking = false;
	private float attackTimer = 1f;
	private float gravity = 980f;
	public override void _PhysicsProcess(double delta)
	{

		Vector2 velocity = Velocity;
		leftRay = GetNode<RayCast2D>("raycastleft");
		rightray = GetNode<RayCast2D>("raycastright");
		leftAttack = GetNode<RayCast2D>("attackingLeft");
		rightAttack = GetNode<RayCast2D>("attackingRight");
		upperRayCast = GetNode<RayCast2D>("upperRayCast");
		enemyAnim = GetNode<AnimatedSprite2D>("AnimatedSprite2D");

		Animations();
		if (isDead)
		{
			dyingTimer -= (float)delta;
					 if (dyingTimer <= 0) { QueueFree(); }// Remove the enemy from the scene
}

		if (!IsOnFloor())
		{
			velocity.Y += gravity * (float)delta;
		}
		else { velocity.Y = 0; }
		if (!isAttacking && !isDead)
		{
			if (leftRay.IsColliding())
			{
				var collider = leftRay.GetCollider();
				if (collider is CharacterBody2d)
				{
					dir.X = -1;
					enemyAnim.FlipH = false;
					velocity.X = Speed * dir.X;
				}
			}
			else if (rightray.IsColliding())
			{
				var collider = rightray.GetCollider();
				if (collider is CharacterBody2d)
				{
					dir.X = 1;
					enemyAnim.FlipH = true;
					velocity.X = Speed * dir.X;
				}
			}
			isWalking = true;
		}
		else { velocity.X = 0; }
		if (!isDead)
		{
			
		if (leftAttack.IsColliding())
		{

			var collider = leftAttack.GetCollider();
			if (collider is CharacterBody2d player)
			{

				attackTimer -= (float)delta;
				isAttacking = true;

				if (attackTimer <= 0)
				{
					player.DamageDir = -1f;
					player.takeDamage(25);
					attackTimer = 1f;
				}
				if (player.isAttacking)
				{
					takeDamage(25);
				}

			}

		}
		else if (rightAttack.IsColliding())
		{

			var collider = rightAttack.GetCollider();
				if (collider is CharacterBody2d player)
				{

					attackTimer -= (float)delta;
					isAttacking = true;

					if (attackTimer <= 0)
					{
						player.DamageDir = 1f;
						player.takeDamage(25);
						attackTimer = 1f;
					}
				if (player.isAttacking)
				{
					takeDamage(25);
				}

			}
		}
		else { isAttacking = false; }
		if (upperRayCast.IsColliding())
		{
			var collider = upperRayCast.GetCollider();
			if (collider is CharacterBody2d player)
			{
				velocity.X = 0;
			}
		}

}
		Velocity = velocity;
		MoveAndSlide();
	}
	private void Animations()
	{
		if (!isDead)
		{

			if (isAttacking)
			{
				enemyAnim.Play("attack");
			}
			else if (isWalking)
			{
				enemyAnim.Play("walk");
			}


			else if (!isAttacking && !isWalking)
			{
				enemyAnim.Play("default");
			}
		}
		else
		{	
		enemyAnim.Play("dead");
        }
	}
	public void takeDamage(float damage)
	{
		healthMin -= damage;
		if (healthMin <= 0)
		{
			isDead = true;
		}
	}
}