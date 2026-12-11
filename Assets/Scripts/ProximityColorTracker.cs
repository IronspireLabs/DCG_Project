using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ProximityColorTracker : MonoBehaviour
{
    [System.Serializable]
    public struct TargetIndicator
    {
        public Transform worldTarget; // The object/location on the map
        public Image uiCircle;        // The corresponding circle UI Image
    }

    [Header("References")]
    public Transform player;
    public RectTransform radarContainer; // The parent panel holding all the UI circles
    public List<TargetIndicator> targets = new List<TargetIndicator>();

    [Header("Rotation Settings")]
    public bool useCameraDirection = true; // True = camera look direction, False = player body direction
    public bool invertRotation = false;    // False = standard rotating minimap, True = compass needle style

    [Header("Distance Thresholds (Meters)")]
    public float minDistance = 2f;   // Distance where dot is fully Green
    public float maxDistance = 30f;  // Distance where dot is fully Red

    // Exact colors from your color picker:
    // Red:   R:186, G:66,  B:51, A:220 (#BA4233)
    // Green: R:68,  G:186, B:51, A:220 (#44BA33)
    private readonly Color farColor = new Color32(186, 66, 51, 220);
    private readonly Color closeColor = new Color32(68, 186, 51, 220);

    private float farH, farS, farV;
    private float closeH, closeS, closeV;

    void Awake()
    {
        // Pre-calculate HSV values for smooth hue shifting through orange and yellow
        Color.RGBToHSV(farColor, out farH, out farS, out farV);
        Color.RGBToHSV(closeColor, out closeH, out closeS, out closeV);
    }

    void Update()
    {
        if (player == null) return;

        // 1. Rotate the parent radar container to match player/camera facing direction
        if (radarContainer != null)
        {
            float yaw = (useCameraDirection && Camera.main != null)
                ? Camera.main.transform.eulerAngles.y
                : player.eulerAngles.y;

            radarContainer.localEulerAngles = new Vector3(0f, 0f, invertRotation ? -yaw : yaw);
        }

        // 2. Update each target dot's color based on distance to the player
        for (int i = 0; i < targets.Count; i++)
        {
            Transform target = targets[i].worldTarget;
            Image circle = targets[i].uiCircle;

            if (target == null || circle == null) continue;

            float distance = Vector3.Distance(player.position, target.position);

            // t = 0 when far (>= maxDistance), t = 1 when close (<= minDistance)
            float t = Mathf.InverseLerp(maxDistance, minDistance, distance);

            // Interpolate Hue, Saturation, and Value to pass cleanly through orange & yellow
            float h = Mathf.Lerp(farH, closeH, t);
            float s = Mathf.Lerp(farS, closeS, t);
            float v = Mathf.Lerp(farV, closeV, t);

            Color result = Color.HSVToRGB(h, s, v);
            result.a = farColor.a;

            circle.color = result;
        }
    }
}
