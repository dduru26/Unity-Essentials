using UnityEngine;

/// <summary>
/// Attach this script to a Directional Light to simulate a day/night cycle.
/// The light rotates around the X-axis to mimic the sun moving across the sky.
/// </summary>
public class DayNightCycle : MonoBehaviour
{
    [Header("Day Settings")]
    [Tooltip("How many real-world seconds make up one full in-game day.")]
    public float secondsPerDay = 120f;

    [Tooltip("The time of day to start at (0 = midnight, 0.25 = sunrise, 0.5 = noon, 0.75 = sunset).")]
    [Range(0f, 1f)]
    public float startTimeOfDay = 0.25f;

    [Header("Debug")]
    [Tooltip("Current time of day (read-only). 0 = midnight, 0.5 = noon, 1 = next midnight.")]
    [Range(0f, 1f)]
    public float currentTimeOfDay = 0f;

    // Tracks cumulative time internally
    private float _elapsedTime;

    private void Start()
    {
        // Initialise elapsed time to match the chosen start time
        _elapsedTime = startTimeOfDay * secondsPerDay;
        currentTimeOfDay = startTimeOfDay;
        ApplyRotation();
    }

    private void Update()
    {
        if (secondsPerDay <= 0f) return;

        _elapsedTime += Time.deltaTime;

        // Wrap elapsed time to one day cycle
        if (_elapsedTime >= secondsPerDay)
            _elapsedTime -= secondsPerDay;

        currentTimeOfDay = _elapsedTime / secondsPerDay;
        ApplyRotation();
    }

    /// <summary>
    /// Rotates the light so that:
    ///   currentTimeOfDay == 0.00  →  -90° (midnight, light pointing straight down from below)
    ///   currentTimeOfDay == 0.25  →    0° (sunrise, light on the horizon)
    ///   currentTimeOfDay == 0.50  →   90° (noon, light straight overhead)
    ///   currentTimeOfDay == 0.75  →  180° (sunset, light on the opposite horizon)
    /// </summary>
    private void ApplyRotation()
    {
        float sunAngle = (currentTimeOfDay * 360f) - 90f;
        transform.rotation = Quaternion.Euler(sunAngle, transform.eulerAngles.y, 0f);
    }
}