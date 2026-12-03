
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class CameraFollow : MonoBehaviour
{
    public Transform target;

    public Vector3 offset = new Vector3(0f, 6f, -9f);
    public float smoothSpeed = 5f;

    void Awake()
    {
        // Browser WebGL implementations can reject the HDR/depth samplers used by
        // post-processing. Keep the ordinary URP scene visible on those devices.
        if (Application.platform != RuntimePlatform.WebGLPlayer) return;
        Camera camera = GetComponent<Camera>();
        if (camera != null) camera.allowHDR = false;
        UniversalAdditionalCameraData urp = GetComponent<UniversalAdditionalCameraData>();
        if (urp != null) urp.renderPostProcessing = false;
    }

    void LateUpdate()
    {
        if (target == null)
        {
            return;
        }

        Vector3 desiredPosition = target.position + offset;

        transform.position = Vector3.Lerp(
            transform.position,
            desiredPosition,
            smoothSpeed * Time.deltaTime
        );

        transform.LookAt(target.position + Vector3.up);
    }
}
