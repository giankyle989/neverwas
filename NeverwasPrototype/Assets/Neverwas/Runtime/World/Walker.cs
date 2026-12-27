using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Neverwas
{
    public sealed class Walker : IDisposable
    {
        public const float WalkSpeed = 3.2f, RunSpeed = 5.6f;
        readonly InputAction move = new InputAction("Walk", InputActionType.Value);
        readonly InputAction look = new InputAction("Look", InputActionType.PassThrough, "<Mouse>/delta");
        readonly InputAction run = new InputAction("Run", InputActionType.Button, "<Keyboard>/shift");
        readonly CharacterController body;
        readonly Transform eye;
        float pitch, yaw, fall;
        public Vector3 Position => body.transform.position;

        public Walker(Camera camera)
        {
            body = new GameObject("Kit").AddComponent<CharacterController>();
            body.height = 1.8f;
            body.radius = .33f;
            body.center = Vector3.up * .9f;
            body.stepOffset = .28f;
            body.skinWidth = .035f;
            body.minMoveDistance = 0;
            eye = camera.transform;
            eye.SetParent(body.transform);
            eye.localPosition = Vector3.up * 1.61f;
            camera.nearClipPlane = .045f;
            camera.farClipPlane = 260;
            camera.fieldOfView = 65;
            move.AddCompositeBinding("2DVector").With("Up","<Keyboard>/w").With("Down","<Keyboard>/s")
                .With("Left","<Keyboard>/a").With("Right","<Keyboard>/d");
            move.Enable();
            look.Enable();
            run.Enable();
        }

        public void Place(Vector3 position, float facing, float angle = 0)
        {
            body.enabled = false;
            body.transform.position = position + Vector3.up * .04f;
            body.enabled = true;
            fall = 0;
            yaw = facing;
            pitch = angle;
            Rotate();
        }

        void Rotate()
        {
            body.transform.rotation = Quaternion.Euler(0, yaw, 0);
            eye.localRotation = Quaternion.Euler(pitch, 0, 0);
        }

        public void Step(float dt, float sensitivity)
        {
            Vector2 delta = look.ReadValue<Vector2>() * (.085f * sensitivity);
            var k = Keyboard.current;
            if (k != null)
            {
                if (k.leftArrowKey.isPressed) delta.x -= 90*dt;
                if (k.rightArrowKey.isPressed) delta.x += 90*dt;
                if (k.upArrowKey.isPressed) delta.y += 65*dt;
                if (k.downArrowKey.isPressed) delta.y -= 65*dt;
            }
            yaw += delta.x;
            pitch = Mathf.Clamp(pitch - delta.y, -78, 78);
            Rotate();
            Move(move.ReadValue<Vector2>(), run.IsPressed(), dt);
        }

        public void Move(Vector2 direction, bool running, float dt)
        {
            var axes = Vector2.ClampMagnitude(direction, 1);
            var velocity = body.transform.TransformDirection(new Vector3(axes.x, 0, axes.y)) * (running ? RunSpeed : WalkSpeed);
            fall = body.isGrounded && fall < 0 ? -2 : Mathf.Max(-35, fall - 22*dt);
            body.Move((velocity + Vector3.up * fall) * dt);
        }

        internal void Face(Vector3 direction)
        {
            yaw = Mathf.Atan2(direction.x,direction.z)*Mathf.Rad2Deg;
            pitch = -Mathf.Asin(direction.normalized.y)*Mathf.Rad2Deg;
            Rotate();
        }

        public Target Focus() => Pick(eye.position, eye.forward);
        public static Target Pick(Vector3 origin, Vector3 direction)
        {
            if (Physics.Raycast(origin, direction, out RaycastHit hit, 3f, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
            {
                var point = hit.collider.GetComponentInParent<FocusPoint>();
                if (point) return point.Id;
            }
            return Target.None;
        }

        public void Dispose() { move.Dispose(); look.Dispose(); run.Dispose(); }
    }
}
