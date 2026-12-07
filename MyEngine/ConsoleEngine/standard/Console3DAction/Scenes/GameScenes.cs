using System;
using System.Collections.Generic;
using System.Threading;
using Console3DAction.Engine;
using Console3DAction.Game;

namespace Console3DAction.Scenes
{
    public enum SceneType
    {
        Title,
        Game,
        Result,
        Shop
    }

    public class GameLoopManager
    {
        private readonly ConsoleRenderer _renderer;
        private SceneType _currentScene = SceneType.Title;
        private Player _player = new();
        private readonly List<Enemy> _enemies = new();
        private int _stage = 1;
        private int _gold = 0;
        private bool _isVictory;

        public GameLoopManager()
        {
            _renderer = new ConsoleRenderer(84, 26);
        }

        public void Run()
        {
            while (true)
            {
                Time.Update();
                InputManager.Update();

                if (InputManager.GetKeyDown(ConsoleKey.Escape))
                {
                    break;
                }

                _renderer.Clear();

                switch (_currentScene)
                {
                    case SceneType.Title:
                        UpdateTitleScene();
                        break;
                    case SceneType.Game:
                        UpdateGameplayScene();
                        break;
                    case SceneType.Result:
                        UpdateResultScene();
                        break;
                    case SceneType.Shop:
                        UpdateShopScene();
                        break;
                }

                _renderer.Render();
                Thread.Sleep(16);
            }
        }

        private void StartStage()
        {
            _player.SetPosition(14f, 0f, 5f);
            _enemies.Clear();
            for (int i = 0; i < _stage; i++)
            {
                float ex = Math.Min(74f, 52f + i * 6f);
                float ez = 2f + ((i * 3) % 8);
                _enemies.Add(new Enemy(ex, ez, 60f + _stage * 20f));
            }
            _currentScene = SceneType.Game;
        }

        private void UpdateTitleScene()
        {
            _renderer.DrawText(24, 5, "====================================", "\x1b[33m");
            _renderer.DrawText(26, 6, "3D CONSOLE ACTION RPG (.NET 9.0)", "\x1b[36m");
            _renderer.DrawText(24, 7, "====================================", "\x1b[33m");

            _renderer.DrawText(20, 10, "이동: 방향키 (두번 연속 입력: 달리기)");
            _renderer.DrawText(20, 11, "점프: V (달리기 중 V: 대쉬 점프)");
            _renderer.DrawText(20, 12, "약공격: C | 강공격: X (공중 사용 가능)");
            _renderer.DrawText(20, 13, "막기: X + C 동시 유지 (막기 성공 후 공격: 반격)");
            _renderer.DrawText(20, 14, "조준: Z 유지 | 필살기: Z 유지 상태에서 X + C");

            _renderer.DrawText(26, 18, "[ ENTER 키를 눌러 게임 시작 ]", "\x1b[32m");
            _renderer.DrawText(30, 20, "[ ESC 키: 종료 ]", "\x1b[90m");

            if (InputManager.GetKeyDown(ConsoleKey.Enter))
            {
                _stage = 1;
                _gold = 0;
                _player = new Player();
                StartStage();
            }
        }

        private void UpdateGameplayScene()
        {
            for (int z = 1; z <= 10; z += 3)
            {
                int floorY = 23 - z;
                _renderer.DrawText(2, floorY, new string('.', 80), "\x1b[90m");
            }

            _player.Update();

            for (int i = _enemies.Count - 1; i >= 0; i--)
            {
                var enemy = _enemies[i];
                enemy.UpdateAI(_player);

                if (_player.IsAttacking() && !_player.HasDealtDamageThisAction)
                {
                    if (_player.AttackHitbox.Intersects(enemy.Collider))
                    {
                        enemy.OnHit(_player.GetAttackDamage());
                        _player.HasDealtDamageThisAction = true;
                    }
                }

                if (enemy.IsAttackingFrame && enemy.Collider.Intersects(_player.Collider))
                {
                    _player.TakeDamage(15f);
                }

                if (enemy.Hp <= 0f)
                {
                    _gold += 50;
                    _enemies.RemoveAt(i);
                }
            }

            var renderList = new List<Entity> { _player };
            renderList.AddRange(_enemies);
            renderList.Sort((a, b) => b.Position.Z.CompareTo(a.Position.Z));

            foreach (var entity in renderList)
            {
                var anim = entity.GetComponent<SpriteAnimator>();
                if (anim == null) continue;

                string[] sprite = anim.GetCurrentSprite();
                int screenX = (int)Math.Round(entity.Position.X);
                int groundY = (int)Math.Round(22 - entity.Position.Z);
                int screenY = (int)Math.Round(groundY - entity.Position.Y - sprite.Length);

                _renderer.DrawText(screenX, groundY, "___", "\x1b[90m");
                _renderer.DrawSprite(screenX, screenY, sprite, entity.Color);

                if (entity is Enemy e)
                {
                    _renderer.DrawText(screenX, screenY - 1, $"HP:{e.Hp:F0}", "\x1b[31m");
                }
            }

            _renderer.DrawText(2, 1, $"STAGE: {_stage} | HP: {_player.Hp:F0}/{_player.MaxHp:F0} | GUARD: {_player.GuardGauge:F0}% | GOLD: {_gold} G", "\x1b[33m");
            _renderer.DrawText(2, 2, $"STATE: {_player.State} | POS(X:{_player.Position.X:F1}, Y:{_player.Position.Y:F1}, Z:{_player.Position.Z:F1})", "\x1b[36m");

            if (_player.Hp <= 0f)
            {
                _isVictory = false;
                _currentScene = SceneType.Result;
            }
            else if (_enemies.Count == 0)
            {
                _isVictory = true;
                _currentScene = SceneType.Result;
            }
        }

        private void UpdateResultScene()
        {
            if (_isVictory)
            {
                _renderer.DrawText(30, 8, $"=== STAGE {_stage} CLEAR! ===", "\x1b[32m");
                _renderer.DrawText(31, 11, $"현재 보유 골드: {_gold} G", "\x1b[33m");
                _renderer.DrawText(26, 15, "[ ENTER 키를 눌러 상점으로 이동 ]", "\x1b[36m");

                if (InputManager.GetKeyDown(ConsoleKey.Enter))
                {
                    _currentScene = SceneType.Shop;
                }
            }
            else
            {
                _renderer.DrawText(33, 8, "=== GAME OVER ===", "\x1b[31m");
                _renderer.DrawText(29, 11, $"도달 스테이지: STAGE {_stage}");
                _renderer.DrawText(25, 15, "[ ENTER 키를 눌러 타이틀로 복귀 ]", "\x1b[33m");

                if (InputManager.GetKeyDown(ConsoleKey.Enter))
                {
                    _currentScene = SceneType.Title;
                }
            }
        }

        private void UpdateShopScene()
        {
            _renderer.DrawText(33, 5, "=== 상 점 (SHOP) ===", "\x1b[33m");
            _renderer.DrawText(31, 7, $"보유 골드: {_gold} G", "\x1b[32m");

            _renderer.DrawText(20, 10, "[1] 체력 회복 (+50 HP)            - 50 G");
            _renderer.DrawText(20, 11, "[2] 공격력 강화 (+6 ATK)           - 80 G");
            _renderer.DrawText(20, 12, "[3] 최대 가드 게이지 증가 (+25)    - 70 G");

            _renderer.DrawText(20, 15, $"현재 능력치: HP {_player.Hp:F0}/{_player.MaxHp:F0} | ATK {_player.AttackPower:F0} | GUARD MAX {_player.MaxGuardGauge:F0}", "\x1b[36m");
            _renderer.DrawText(25, 18, "[ ENTER 키를 눌러 다음 스테이지 시작 ]", "\x1b[32m");

            if (InputManager.GetKeyDown(ConsoleKey.D1) && _gold >= 50)
            {
                _gold -= 50;
                _player.Hp = Math.Min(_player.MaxHp, _player.Hp + 50f);
            }
            if (InputManager.GetKeyDown(ConsoleKey.D2) && _gold >= 80)
            {
                _gold -= 80;
                _player.AttackPower += 6f;
            }
            if (InputManager.GetKeyDown(ConsoleKey.D3) && _gold >= 70)
            {
                _gold -= 70;
                _player.MaxGuardGauge += 25f;
                _player.GuardGauge = _player.MaxGuardGauge;
            }

            if (InputManager.GetKeyDown(ConsoleKey.Enter))
            {
                _stage++;
                StartStage();
            }
        }
    }
}
