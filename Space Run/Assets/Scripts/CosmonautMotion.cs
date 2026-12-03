using UnityEngine;

/// <summary>
/// Moves only the art, never the CharacterController: the visible suit turns toward
/// travel and walks in place without changing the existing jumping or collisions.
/// </summary>
public class CosmonautMotion : MonoBehaviour
{
    Transform leftArm;
    Transform rightArm;
    Transform leftLeg;
    Transform rightLeg;
    CharacterController controller;
    Vector3 restingPosition;
    Vector3 lastPlayerPosition;
    float stride;

    void Awake()
    {
        leftArm = transform.Find("LeftArm");
        rightArm = transform.Find("RightArm");
        leftLeg = transform.Find("LeftLeg");
        rightLeg = transform.Find("RightLeg");
        controller = GetComponentInParent<CharacterController>();
        restingPosition = transform.localPosition;
        if (controller != null) lastPlayerPosition = controller.transform.position;
    }

    void LateUpdate()
    {
        if (controller == null) return;

        // PlayerMovement calls CharacterController.Move twice each frame; its velocity
        // can describe only the gravity move, so measure the full position change here.
        Vector3 playerPosition = controller.transform.position;
        Vector3 movement = Time.deltaTime > 0f
            ? (playerPosition - lastPlayerPosition) / Time.deltaTime : Vector3.zero;
        lastPlayerPosition = playerPosition;
        movement.y = 0f;
        float speed = Mathf.Clamp01(movement.magnitude / 6f);
        if (movement.sqrMagnitude > 0.01f)
            transform.rotation = Quaternion.Slerp(transform.rotation,
                Quaternion.LookRotation(movement.normalized), Time.deltaTime * 12f);

        if (speed > 0.02f && controller.isGrounded) stride += Time.deltaTime * 11f;
        float swing = controller.isGrounded ? Mathf.Sin(stride) * speed * 24f : -12f;
        if (leftArm != null) leftArm.localRotation = Quaternion.Euler(swing, 0, -15);
        if (rightArm != null) rightArm.localRotation = Quaternion.Euler(-swing, 0, 15);
        if (leftLeg != null) leftLeg.localRotation = Quaternion.Euler(-swing, 0, 0);
        if (rightLeg != null) rightLeg.localRotation = Quaternion.Euler(swing, 0, 0);
        transform.localPosition = Vector3.Lerp(transform.localPosition,
            restingPosition + Vector3.up * (controller.isGrounded ?
                Mathf.Abs(Mathf.Sin(stride)) * speed * 0.045f : 0.055f), Time.deltaTime * 10f);
    }
}
