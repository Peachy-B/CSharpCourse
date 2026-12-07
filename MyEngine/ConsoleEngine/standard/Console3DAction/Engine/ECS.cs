using System;
using System.Collections.Generic;

namespace Console3DAction.Engine
{
    public struct Vector3
    {
        public float X;
        public float Y;
        public float Z;

        public Vector3(float x, float y, float z)
        {
            X = x;
            Y = y;
            Z = z;
        }
    }

    public abstract class Component
    {
        public Entity Owner { get; set; } = null!;
        public virtual void Update() { }
    }

    public class SpriteAnimator : Component
    {
        private readonly Dictionary<string, string[][]> _animations = new();
        public string CurrentState { get; private set; } = "Idle";
        private int _frameIndex;
        private float _timer;
        public float FrameDuration { get; set; } = 0.14f;

        public void AddAnimation(string state, string[][] frames) => _animations[state] = frames;

        public void Play(string state, bool reset = false)
        {
            if (CurrentState == state && !reset) return;
            if (_animations.ContainsKey(state))
            {
                CurrentState = state;
                _frameIndex = 0;
                _timer = 0f;
            }
        }

        public override void Update()
        {
            if (!_animations.TryGetValue(CurrentState, out var frames) || frames.Length <= 1) return;
            _timer += Time.DeltaTime;
            if (_timer >= FrameDuration)
            {
                _timer = 0f;
                _frameIndex = (_frameIndex + 1) % frames.Length;
            }
        }

        public string[] GetCurrentSprite()
        {
            if (_animations.TryGetValue(CurrentState, out var frames) && frames.Length > 0)
            {
                return frames[_frameIndex];
            }
            return new[] { "?" };
        }
    }

    public class SpriteColliderComponent : Component
    {
        public float Width { get; private set; }
        public float Height { get; private set; }
        public float Depth { get; set; } = 1.6f;
        public bool IsTrigger { get; set; }

        public void SyncWithSprite(string[] sprite)
        {
            Height = sprite.Length;
            Width = 0;
            foreach (var line in sprite)
            {
                if (line.Length > Width) Width = line.Length;
            }
        }

        public bool Intersects(SpriteColliderComponent other)
        {
            var a = Owner.Position;
            var b = other.Owner.Position;

            bool xOverlap = Math.Abs(a.X - b.X) * 2f < (Width + other.Width);
            bool yOverlap = Math.Abs(a.Y - b.Y) * 2f < (Height + other.Height);
            bool zOverlap = Math.Abs(a.Z - b.Z) * 2f < (Depth + other.Depth);

            return xOverlap && yOverlap && zOverlap;
        }
    }

    public class Entity
    {
        public string Name { get; set; } = "Entity";
        private Vector3 _position;
        public Vector3 Position
        {
            get => _position;
            set => _position = value;
        }

        public string Color { get; set; } = "\x1b[37m";
        private readonly List<Component> _components = new();

        public void SetPosition(float x, float y, float z) => _position = new Vector3(x, y, z);
        public void SetX(float x) => _position = new Vector3(x, _position.Y, _position.Z);
        public void SetY(float y) => _position = new Vector3(_position.X, y, _position.Z);
        public void SetZ(float z) => _position = new Vector3(_position.X, _position.Y, z);
        public void Translate(float dx, float dy, float dz) => _position = new Vector3(_position.X + dx, _position.Y + dy, _position.Z + dz);

        public T AddComponent<T>(T comp) where T : Component
        {
            comp.Owner = this;
            _components.Add(comp);
            return comp;
        }

        public T? GetComponent<T>() where T : Component
        {
            foreach (var c in _components)
            {
                if (c is T t) return t;
            }
            return null;
        }

        public virtual void Update()
        {
            foreach (var c in _components) c.Update();

            var anim = GetComponent<SpriteAnimator>();
            var col = GetComponent<SpriteColliderComponent>();
            if (anim != null && col != null)
            {
                col.SyncWithSprite(anim.GetCurrentSprite());
            }
        }
    }
}
