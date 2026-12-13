using System.Collections;
using UnityEngine;

// Pasang di GameObject scene (mis. "UIManager"). Target di-set otomatis oleh TrackedImageHandler.
public class ARObjectController : MonoBehaviour
{
    [Header("Pengaturan")]
    [SerializeField] private float rotateStep = 15f;
    [SerializeField] private float scaleStep = 0.1f;   // 10% per klik
    [SerializeField] private float minScale = 0.3f;
    [SerializeField] private float maxScale = 3f;

    [Header("Feedback")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip clickClip;

    private Transform target;
    private Vector3 baseScale;
    private float scaleFactor = 1f;
    private Coroutine feedbackRoutine;

    public void SetTarget(Transform t)
    {
        target = t;
        baseScale = t.localScale;
        scaleFactor = 1f;
    }

    public void RotateLeft()  { Rotate(-rotateStep); }
    public void RotateRight() { Rotate(rotateStep); }
    public void ScaleUp()     { ChangeScale(scaleStep); }
    public void ScaleDown()   { ChangeScale(-scaleStep); }

    private void Rotate(float angle)
    {
        if (!Ready()) return;
        target.Rotate(0f, angle, 0f, Space.Self);
        Feedback();
    }

    private void ChangeScale(float delta)
    {
        if (!Ready()) return;
        scaleFactor = Mathf.Clamp(scaleFactor + delta, minScale, maxScale);
        target.localScale = baseScale * scaleFactor;
        Feedback();
    }

    private bool Ready()
    {
        if (target == null || !target.gameObject.activeInHierarchy)
        {
            Debug.LogWarning("[AR] Belum ada objek AR aktif.");
            return false;
        }
        return true;
    }

    private void Feedback()
    {
        // Audio
        if (audioSource != null && clickClip != null) audioSource.PlayOneShot(clickClip);
        // Visual: efek "pop" singkat
        if (feedbackRoutine != null) StopCoroutine(feedbackRoutine);
        feedbackRoutine = StartCoroutine(Pop());
    }

    private IEnumerator Pop()
    {
        Vector3 normal = baseScale * scaleFactor;
        target.localScale = normal * 1.1f;
        yield return new WaitForSeconds(0.1f);
        if (target != null) target.localScale = normal;
    }
}
