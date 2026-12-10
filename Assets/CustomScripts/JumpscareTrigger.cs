using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Video;

// Put this on the Jumpscare object. Its collider must be a trigger
// (Box Collider with "Is Trigger" ticked works best).
// When the Player falls into it: the player is frozen, the video plays
// full screen over the camera, then the main menu loads.
public class JumpscareTrigger : MonoBehaviour
{
    [SerializeField] VideoClip jumpscareVideo;          // drag your imported MP4 here
    [SerializeField] string mainMenuScene = "MainMenu"; // must be in File > Build Profiles scene list
    [SerializeField, Range(0f, 1f)] float volume = 1f;
    [SerializeField] float extraWaitAfterVideo = 0.25f; // short pause on the last frame
    [SerializeField] Camera targetCamera;               // optional: leave empty to use the Main Camera

    bool _triggered;

    private void OnTriggerEnter(Collider other)
    {
        if (_triggered || !other.CompareTag("Player")) return;
        _triggered = true;

        FreezePlayer(other);
        StartCoroutine(PlayThenLoadMenu());
    }

    private void FreezePlayer(Collider other)
    {
        Rigidbody rb = other.attachedRigidbody;
        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.isKinematic = true;
        }

        PlayerMovement movement = other.GetComponentInParent<PlayerMovement>();
        if (movement != null)
            movement.enabled = false;
    }

    private IEnumerator PlayThenLoadMenu()
    {
        Camera cam = targetCamera != null ? targetCamera : Camera.main;
        if (cam == null)
            cam = FindFirstObjectByType<Camera>();

        if (jumpscareVideo != null && cam != null)
        {
            VideoPlayer vp = cam.gameObject.AddComponent<VideoPlayer>();
            vp.playOnAwake = false;
            vp.clip = jumpscareVideo;
            vp.isLooping = false;
            vp.renderMode = VideoRenderMode.CameraNearPlane; // covers the whole screen
            vp.targetCamera = cam;
            vp.aspectRatio = VideoAspectRatio.FitOutside;
            vp.audioOutputMode = VideoAudioOutputMode.Direct;
            vp.SetDirectAudioVolume(0, volume);

            vp.Prepare();
            while (!vp.isPrepared)
                yield return null;

            vp.Play();

            // Unscaled wait so a paused game (timeScale 0) can't stall it,
            // with a safety cap in case the video never reports finishing.
            float length = (float)jumpscareVideo.length;
            float elapsed = 0f;
            while (vp.isPlaying && elapsed < length + 1f)
            {
                elapsed += Time.unscaledDeltaTime;
                yield return null;
            }

            yield return new WaitForSecondsRealtime(extraWaitAfterVideo);
        }
        else
        {
            Debug.LogWarning("JumpscareTrigger: no video clip assigned or no Main Camera found. Going straight to the menu.", this);
        }

        Time.timeScale = 1f;
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
        SceneManager.LoadScene(mainMenuScene);
    }
}
