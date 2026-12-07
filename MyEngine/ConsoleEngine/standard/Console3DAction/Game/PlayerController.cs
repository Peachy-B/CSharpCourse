using System;
using Console3DAction.Engine;

namespace Console3DAction.Game
{
    public enum PlayerActionState
    {
        Idle,
        Walk,
        Run,
        KneeBendJumpPrep,
        Jump,
        DashJump,
        Fall,
        KneeBendLand,
        LightAttack,
        HeavyAttack,
        JumpLightAttack,
        JumpHeavyAttack,
        Aim,
        SpecialAttack,
        Guard,
        GuardSuccess,
        CounterAttack,
        Hit
    }

    public class Player : Entity
    {
        public PlayerActionState State { get; private set; } = PlayerActionState.Idle;
        public SpriteAnimator Animator { get; }
        public SpriteColliderComponent Collider { get; }
        public SpriteColliderComponent AttackHitbox { get; }

        public float Hp { get; set; } = 100f;
        public float MaxHp { get; set; } = 100f;
        public float GuardGauge { get; set; } = 100f;
        public float MaxGuardGauge { get; set; } = 100f;
        public float AttackPower { get; set; } = 18f;

        private float _velY;
        private float _stateTimer;
        private bool _isDashJump;
        private int _facing = 1;
        public bool HasDealtDamageThisAction { get; set; }

        public Player()
        {
            Name = "Player";
            SetPosition(15f, 0f, 5f);
            Color = "\x1b[36m";

            Animator = AddComponent(new SpriteAnimator());
            Collider = AddComponent(new SpriteColliderComponent());
            AttackHitbox = new SpriteColliderComponent { IsTrigger = true, Depth = 2.2f, Owner = new Entity() };

            InitAnimations();
            Collider.SyncWithSprite(Animator.GetCurrentSprite());
        }

        private void InitAnimations()
        {
            Animator.AddAnimation("Idle", new[]
            {
                new[] { " O ", "/|\\", "/ \\" },
                new[] { " o ", "/|\\", "/ \\" }
            });
            Animator.AddAnimation("Walk", new[]
            {
                new[] { " O ", "/|\\", "/ >" },
                new[] { " O ", "/|\\", "< \\" }
            });
            Animator.AddAnimation("Run", new[]
            {
                new[] { "  O", "//>", "/ >" },
                new[] { "  O", "//>", "< /" }
            });
            Animator.AddAnimation("KneeBendJumpPrep", new[]
            {
                new[] { "   ", " O ", "<|>" }
            });
            Animator.AddAnimation("Jump", new[]
            {
                new[] { "\\O/", " | ", "/ \\" }
            });
            Animator.AddAnimation("DashJump", new[]
            {
                new[] { "=>O", " /|", "/ >" }
            });
            Animator.AddAnimation("Fall", new[]
            {
                new[] { " O ", "/|\\", " | " }
            });
            Animator.AddAnimation("KneeBendLand", new[]
            {
                new[] { "   ", "_O_", "/ \\" }
            });
            Animator.AddAnimation("LightAttack", new[]
            {
                new[] { " O ", "/|==-", "/ \\" }
            });
            Animator.AddAnimation("HeavyAttack", new[]
            {
                new[] { " O /", "/|==>", "/ \\" }
            });
            Animator.AddAnimation("JumpLightAttack", new[]
            {
                new[] { "\\O ", " |==-", "/ \\" }
            });
            Animator.AddAnimation("JumpHeavyAttack", new[]
            {
                new[] { "\\O/", " |==>", "/ \\" }
            });
            Animator.AddAnimation("Aim", new[]
            {
                new[] { " O+", "/|>", "/ \\" }
            });
            Animator.AddAnimation("SpecialAttack", new[]
            {
                new[] { "\\O/", "[*]===>", "/ \\" }
            });
            Animator.AddAnimation("Guard", new[]
            {
                new[] { " O|", "/||", "/ \\" }
            });
            Animator.AddAnimation("GuardSuccess", new[]
            {
                new[] { " O#", "/|#", "/ \\" }
            });
            Animator.AddAnimation("CounterAttack", new[]
            {
                new[] { " O!", "/|==>>>", "/ \\" }
            });
            Animator.AddAnimation("Hit", new[]
            {
                new[] { " x ", "\\|/", "/ \\" }
            });
        }

        private void ChangeState(PlayerActionState newState, float duration = 0f)
        {
            State = newState;
            _stateTimer = duration;
            HasDealtDamageThisAction = false;
            Animator.Play(newState.ToString(), true);
        }

        public override void Update()
        {
            float dt = Time.DeltaTime;
            _stateTimer -= dt;

            if (State != PlayerActionState.Guard && GuardGauge < MaxGuardGauge)
            {
                GuardGauge = Math.Min(MaxGuardGauge, GuardGauge + 14f * dt);
            }

            bool isGrounded = Position.Y <= 0f;
            bool pressZ = InputManager.GetKey(ConsoleKey.Z);
            bool downX = InputManager.GetKeyDown(ConsoleKey.X);
            bool downC = InputManager.GetKeyDown(ConsoleKey.C);
            bool holdXC = InputManager.GetKey(ConsoleKey.X) && InputManager.GetKey(ConsoleKey.C);
            bool downV = InputManager.GetKeyDown(ConsoleKey.V);

            if (State is PlayerActionState.Hit or PlayerActionState.KneeBendLand or
                PlayerActionState.LightAttack or PlayerActionState.HeavyAttack or
                PlayerActionState.SpecialAttack or PlayerActionState.CounterAttack)
            {
                if (_stateTimer <= 0f) ChangeState(PlayerActionState.Idle);
                ApplyPhysics(dt);
                UpdateAttackHitbox();
                base.Update();
                return;
            }

            if (State == PlayerActionState.GuardSuccess)
            {
                if (downX || downC)
                {
                    ChangeState(PlayerActionState.CounterAttack, 0.35f);
                    UpdateAttackHitbox();
                    base.Update();
                    return;
                }
                if (_stateTimer <= 0f) ChangeState(PlayerActionState.Idle);
            }

            if (State == PlayerActionState.KneeBendJumpPrep)
            {
                if (_stateTimer <= 0f)
                {
                    _velY = _isDashJump ? 18f : 15f;
                    SetY(0.1f);
                    ChangeState(_isDashJump ? PlayerActionState.DashJump : PlayerActionState.Jump);
                }
                base.Update();
                return;
            }

            if (isGrounded && pressZ)
            {
                if (holdXC)
                {
                    ChangeState(PlayerActionState.SpecialAttack, 0.5f);
                    UpdateAttackHitbox();
                    base.Update();
                    return;
                }
                ChangeState(PlayerActionState.Aim);
                HandleMovement(dt, 4.5f);
                base.Update();
                return;
            }

            if (isGrounded && holdXC && GuardGauge > 0f)
            {
                ChangeState(PlayerActionState.Guard);
                GuardGauge = Math.Max(0f, GuardGauge - 10f * dt);
                base.Update();
                return;
            }

            if (isGrounded)
            {
                if (downV)
                {
                    _isDashJump = (State == PlayerActionState.Run);
                    ChangeState(PlayerActionState.KneeBendJumpPrep, 0.12f);
                }
                else if (downX)
                {
                    ChangeState(PlayerActionState.HeavyAttack, 0.4f);
                }
                else if (downC)
                {
                    ChangeState(PlayerActionState.LightAttack, 0.25f);
                }
                else
                {
                    HandleGroundMove(dt);
                }
            }
            else
            {
                if (downX && State != PlayerActionState.JumpHeavyAttack)
                {
                    ChangeState(PlayerActionState.JumpHeavyAttack, 0.35f);
                }
                else if (downC && State != PlayerActionState.JumpLightAttack)
                {
                    ChangeState(PlayerActionState.JumpLightAttack, 0.25f);
                }
                else if (_velY < 0f && State != PlayerActionState.JumpLightAttack && State != PlayerActionState.JumpHeavyAttack)
                {
                    ChangeState(PlayerActionState.Fall);
                }

                HandleMovement(dt, _isDashJump ? 18f : 11f);
            }

            ApplyPhysics(dt);
            UpdateAttackHitbox();
            base.Update();
        }

        private void HandleGroundMove(float dt)
        {
            bool doubleTap = InputManager.GetDoubleTap(ConsoleKey.LeftArrow) ||
                             InputManager.GetDoubleTap(ConsoleKey.RightArrow) ||
                             InputManager.GetDoubleTap(ConsoleKey.UpArrow) ||
                             InputManager.GetDoubleTap(ConsoleKey.DownArrow);

            bool moving = InputManager.GetKey(ConsoleKey.LeftArrow) ||
                          InputManager.GetKey(ConsoleKey.RightArrow) ||
                          InputManager.GetKey(ConsoleKey.UpArrow) ||
                          InputManager.GetKey(ConsoleKey.DownArrow);

            if (!moving)
            {
                ChangeState(PlayerActionState.Idle);
                return;
            }

            if (doubleTap || State == PlayerActionState.Run)
            {
                ChangeState(PlayerActionState.Run);
                HandleMovement(dt, 18f);
            }
            else
            {
                ChangeState(PlayerActionState.Walk);
                HandleMovement(dt, 9f);
            }
        }

        private void HandleMovement(float dt, float speed)
        {
            float dx = 0f;
            float dz = 0f;

            if (InputManager.GetKey(ConsoleKey.LeftArrow)) { dx -= speed * dt; _facing = -1; }
            if (InputManager.GetKey(ConsoleKey.RightArrow)) { dx += speed * dt; _facing = 1; }
            if (InputManager.GetKey(ConsoleKey.UpArrow)) dz += (speed * 0.5f) * dt;
            if (InputManager.GetKey(ConsoleKey.DownArrow)) dz -= (speed * 0.5f) * dt;

            float nx = Math.Clamp(Position.X + dx, 2f, 76f);
            float nz = Math.Clamp(Position.Z + dz, 1f, 10f);
            SetPosition(nx, Position.Y, nz);
        }

        private void ApplyPhysics(float dt)
        {
            if (Position.Y > 0f || _velY > 0f)
            {
                float ny = Position.Y + _velY * dt;
                _velY -= 38f * dt;
                if (ny <= 0f)
                {
                    SetY(0f);
                    _velY = 0f;
                    ChangeState(PlayerActionState.KneeBendLand, 0.14f);
                }
                else
                {
                    SetY(ny);
                }
            }
        }

        private void UpdateAttackHitbox()
        {
            AttackHitbox.SyncWithSprite(Animator.GetCurrentSprite());
            AttackHitbox.Owner.SetPosition(Position.X + (_facing * 3.5f), Position.Y, Position.Z);
        }

        public bool IsAttacking() =>
            State is PlayerActionState.LightAttack or PlayerActionState.HeavyAttack or
                     PlayerActionState.JumpLightAttack or PlayerActionState.JumpHeavyAttack or
                     PlayerActionState.SpecialAttack or PlayerActionState.CounterAttack;

        public float GetAttackDamage() => State switch
        {
            PlayerActionState.LightAttack or PlayerActionState.JumpLightAttack => AttackPower,
            PlayerActionState.HeavyAttack or PlayerActionState.JumpHeavyAttack => AttackPower * 1.8f,
            PlayerActionState.CounterAttack => AttackPower * 2.5f,
            PlayerActionState.SpecialAttack => AttackPower * 3.5f,
            _ => 0f
        };

        public void TakeDamage(float dmg)
        {
            if (State == PlayerActionState.Guard)
            {
                if (GuardGauge >= dmg)
                {
                    GuardGauge -= dmg;
                    ChangeState(PlayerActionState.GuardSuccess, 0.65f);
                    return;
                }
                GuardGauge = 0f;
            }

            Hp = Math.Max(0f, Hp - dmg);
            ChangeState(PlayerActionState.Hit, 0.35f);
        }
    }

    public class Enemy : Entity
    {
        public SpriteAnimator Animator { get; }
        public SpriteColliderComponent Collider { get; }
        public float Hp { get; set; }
        public float MaxHp { get; }
        private float _attackCooldown = 1.6f;
        private float _hitFlashTimer;
        public bool IsAttackingFrame { get; private set; }

        public Enemy(float x, float z, float hp)
        {
            Name = "Goblin";
            SetPosition(x, 0f, z);
            Hp = hp;
            MaxHp = hp;
            Color = "\x1b[31m";

            Animator = AddComponent(new SpriteAnimator());
            Collider = AddComponent(new SpriteColliderComponent());

            Animator.AddAnimation("Idle", new[]
            {
                new[] { " M ", "/|\\", "/ \\" },
                new[] { " m ", "/|\\", "/ \\" }
            });
            Animator.AddAnimation("Attack", new[]
            {
                new[] { "<M ", "==|", "/ \\" }
            });
            Animator.AddAnimation("Hit", new[]
            {
                new[] { " X ", "\\|/", "/ \\" }
            });

            Collider.SyncWithSprite(Animator.GetCurrentSprite());
        }

        public void OnHit(float damage)
        {
            Hp = Math.Max(0f, Hp - damage);
            _hitFlashTimer = 0.25f;
            Animator.Play("Hit", true);
        }

        public void UpdateAI(Player player)
        {
            float dt = Time.DeltaTime;
            IsAttackingFrame = false;

            if (_hitFlashTimer > 0f)
            {
                _hitFlashTimer -= dt;
                base.Update();
                return;
            }

            float dx = player.Position.X - Position.X;
            float dz = player.Position.Z - Position.Z;
            float dist = MathF.Sqrt(dx * dx + dz * dz);

            if (dist > 4.2f)
            {
                Animator.Play("Idle");
                Translate(Math.Sign(dx) * 4.5f * dt, 0f, Math.Sign(dz) * 2.2f * dt);
            }
            else
            {
                _attackCooldown -= dt;
                if (_attackCooldown <= 0f)
                {
                    Animator.Play("Attack", true);
                    IsAttackingFrame = true;
                    _attackCooldown = 1.7f;
                }
            }

            base.Update();
        }
    }
}
