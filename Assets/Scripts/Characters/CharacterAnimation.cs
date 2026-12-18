using System.Collections;
using UnityEngine;

public class CharacterAnimation : MonoBehaviour
{
    public Animator Animator_ { get; private set; }

    public string currentAnimation = "";

    private void Awake()
    {
        Animator_ = this.GetComponent<Animator>();
    }

    public void SetMovement(Vector3 localVelocity, float maxSpeed)
    {
        Vector2 movement = new Vector2(
            localVelocity.x,
            localVelocity.z
        ) / maxSpeed;

        float xSpeed = Mathf.Sqrt(Mathf.Abs(movement.x));
        float zSpeed = Mathf.Sqrt(Mathf.Abs(movement.y));

        Animator_.SetFloat("XSpeed", xSpeed);
        Animator_.SetFloat("ZSpeed", zSpeed);
        Animator_.SetFloat("XSpeed2", xSpeed * 2);
        Animator_.SetFloat("ZSpeed2", zSpeed * 2);

        if (currentAnimation == "jump" || currentAnimation == "push" || currentAnimation == "fall down" || currentAnimation == "kick up")
            return;

        if (movement.magnitude < 0.01f)
        {
            Play("idle", 0.1f);
            return;
        }

        if (zSpeed >= xSpeed)
        {
            Play(zSpeed > 0.8f ? "running" : "walking");
        }
        else if (movement.x > 0)
        {
            Play(xSpeed > 0.8f
                ? "right strafe"
                : "right strafe walking");
        }
        else
        {
            Play(xSpeed > 0.8f
                ? "left strafe"
                : "left strafe walking");
        }
    }

    public void Play(string animationName, float fade = 0.15f, float time = 0)
    {
        if (currentAnimation == animationName) return;
        if (time > 0) StartCoroutine(Wait());
        else Change();

        IEnumerator Wait()
        {
            yield return new WaitForSeconds(time - fade);
            Change();
        }

        void Change()
        {
            if (currentAnimation == animationName) return;
            currentAnimation = animationName;

            Animator_.CrossFadeInFixedTime(
                animationName,
                fade,
                0,
                0f
            );
        }
    }


    public void ResetAnimation()
    {
        currentAnimation = "";
    }
}