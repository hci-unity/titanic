using Unity.XR.CoreUtils;
using UnityEngine;
using UnityEngine.XR.Management;

// Feature flag: test the scene in plain PC first-person (WASD + mouse) without a headset.
// Toggle in the editor via menu "Titanic/Desktop Mode (no VR)", or "mode = pc" in settings.txt (builds).
// When on, at Play start: stops XR, disables the XR Origin, enables the old FirstPersonRig and
// drives the Jack/Rose mirror avatars from its camera.
public static class DesktopMode
{
    public const string PrefKey = "Titanic.DesktopMode";

    public static bool Enabled
    {
#if UNITY_EDITOR
        get => UnityEditor.EditorPrefs.GetBool(PrefKey, false) || GameSettings.Get("mode") == "pc";
#else
        get => GameSettings.Get("mode") == "pc";
#endif
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Apply()
    {
        if (!Enabled) return;

        var fp = Object.FindAnyObjectByType<FirstPersonController>(FindObjectsInactive.Include);
        if (fp == null) { Debug.LogWarning("DesktopMode: no FirstPersonRig in scene, staying in VR."); return; }

        var xrManager = XRGeneralSettings.Instance != null ? XRGeneralSettings.Instance.Manager : null;
        if (xrManager != null && xrManager.isInitializationComplete)
        {
            xrManager.StopSubsystems();
            xrManager.DeinitializeLoader();
        }

        // The mirror avatars live under the XR Origin; move them out so they survive it being disabled.
        var avatars = Object.FindAnyObjectByType<MirrorCharacterSwitcher>(FindObjectsInactive.Include);
        if (avatars != null) avatars.transform.SetParent(null, true);

        var xrOrigin = Object.FindAnyObjectByType<XROrigin>();
        if (xrOrigin != null) xrOrigin.gameObject.SetActive(false);

        fp.gameObject.SetActive(true);
        DriveAvatarsFromPcCamera(fp);
        Debug.Log("DesktopMode: ON — PC first-person (WASD/mouse, Shift run, Space jump).");
    }

    // Jack/Rose in the mirror on PC: the PC camera stands in for the headset (body follows it, head
    // turns with the mouse). There are no controllers, so hand IK is off and the arms just play the
    // idle/walk animation.
    static void DriveAvatarsFromPcCamera(FirstPersonController fp)
    {
        var cam = fp.GetComponentInChildren<Camera>(true);
        var source = Object.FindAnyObjectByType<ThreePointIKPoseSource>(FindObjectsInactive.Include);
        if (cam == null || source == null) return;
        source.hmd = cam.transform;

        foreach (var driver in Object.FindObjectsByType<AvatarRigDriver>(FindObjectsInactive.Include))
            driver.handWeight = driver.handRotationWeight = driver.elbowHintWeight = 0f;

        foreach (var loco in Object.FindObjectsByType<LocomotionAnimatorDriver>(FindObjectsInactive.Include))
        {
            loco.hmd = cam.transform;
            loco.glitchSpeed = 100f; // Shift-run (7 m/s) is above the VR "tracking glitch" cutoff
        }

        // Hide the rig's own robot body; Jack/Rose replace it.
        foreach (var r in fp.GetComponentsInChildren<SkinnedMeshRenderer>(true)) r.enabled = false;
    }
}
