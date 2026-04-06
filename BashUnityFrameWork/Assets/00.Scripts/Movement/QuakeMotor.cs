using UnityEngine;
using BashUnityFrameWork.Pawn;
using BashUnityFrameWork.ScriptableObjects;

namespace BashUnityFrameWork.Movement
{
    [AddComponentMenu("Framework/Movement/QuakeMotor")]
    [RequireComponent(typeof(CharacterController))]
    public class QuakeMotor : MonoBehaviour, IQuakeMotor
    {
        public MovementSettings Settings;

        private CharacterController cc;
        private Vector3 velocity;
        [Header("Physics")]
        public float Gravity = -20f;

        void Awake()
        {
            cc = GetComponent<CharacterController>();
            if (Settings == null)
            {
                Debug.LogWarning("QuakeMotor: MovementSettings not assigned.");
            }
        }

        public void ExecuteMovement(Vector3 move, bool jump)
        {
            if (Settings == null) return;

            float dt = Time.deltaTime;

            Vector3 wishdir = transform.TransformDirection(new Vector3(move.x, 0f, move.z));
            float inputMag = new Vector2(move.x, move.z).magnitude;
            float wishspeed = Mathf.Clamp01(inputMag) * Settings.MaxSpeed;

            if (cc.isGrounded)
            {
                ApplyFriction(dt);
                Accelerate(wishdir, wishspeed, Settings.Acceleration, dt);

                if (jump)
                {
                    velocity.y = Settings.JumpForce;
                }
                else
                {
                    // ensure we stay grounded
                    if (velocity.y < 0f) velocity.y = -2f;
                }
            }
            else
            {
                AirMove(wishdir, wishspeed, Settings.AirAcceleration, dt);
                velocity.y += Gravity * dt;
            }

            cc.Move(velocity * dt);
        }

        private void ApplyFriction(float dt)
        {
            Vector3 vel = velocity;
            vel.y = 0f;
            float speed = vel.magnitude;
            if (speed <= 0f) return;

            float drop = speed * Settings.Friction * dt;
            float newSpeed = Mathf.Max(0f, speed - drop);
            if (newSpeed != speed)
            {
                newSpeed /= speed;
                velocity.x *= newSpeed;
                velocity.z *= newSpeed;
            }
        }

        private void Accelerate(Vector3 wishdir, float wishspeed, float accel, float dt)
        {
            Vector3 vel = velocity;
            vel.y = 0f;
            float currentSpeed = Vector3.Dot(vel, wishdir);
            float addSpeed = wishspeed - currentSpeed;
            if (addSpeed <= 0f) return;

            float accelSpeed = accel * dt * wishspeed;
            if (accelSpeed > addSpeed) accelSpeed = addSpeed;

            velocity += wishdir * accelSpeed;

            // clamp horizontal speed
            Vector3 horiz = new Vector3(velocity.x, 0f, velocity.z);
            float hSpeed = horiz.magnitude;
            if (hSpeed > Settings.MaxSpeed)
            {
                horiz = horiz.normalized * Settings.MaxSpeed;
                velocity.x = horiz.x;
                velocity.z = horiz.z;
            }
        }

        private void AirMove(Vector3 wishdir, float wishspeed, float accel, float dt)
        {
            // Similar to accelerate but with limited control
            Vector3 vel = velocity;
            vel.y = 0f;
            float currentSpeed = Vector3.Dot(vel, wishdir);
            float addSpeed = wishspeed - currentSpeed;
            if (addSpeed <= 0f) return;

            float accelSpeed = accel * dt * wishspeed;
            if (accelSpeed > addSpeed) accelSpeed = addSpeed;

            velocity += wishdir * accelSpeed;

            // No friction in air; clamp to air max (reuse MaxSpeed)
            Vector3 horiz = new Vector3(velocity.x, 0f, velocity.z);
            float hSpeed = horiz.magnitude;
            if (hSpeed > Settings.MaxSpeed)
            {
                horiz = horiz.normalized * Settings.MaxSpeed;
                velocity.x = horiz.x;
                velocity.z = horiz.z;
            }
        }
    }
}
