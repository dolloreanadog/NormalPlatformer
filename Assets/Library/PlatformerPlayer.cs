using UnityEngine;

namespace Player.Platformer
{
    public interface IPlatformerPlayerController
    {
        void PlayerInput(float deltaTime);

        float HorizontalMovement(float horizontalInput, Vector2 velocity, float deltaTime);
        Vector2 Jump(Vector2 velocity, float deltaTime);
        void ApplyGravity(Vector2 velocity, float deltaTime);
    }
}



