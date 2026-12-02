using System.Collections;
using UnityEngine;

public class JuiceManager : MonoBehaviour
{
    public static JuiceManager Instance { get; private set; }

    [Header("Global Toggle (для записи Before/After!)")]
    public bool juiceEnabled = true;

    [Header("5+ Particle Prefabs")]
    public ParticleSystem hitParticles;      // 1. Искры при попадании
    public ParticleSystem pickupParticles;   // 2. Вспышка при сборе монеты/сердца
    public ParticleSystem deathParticles;    // 3. Взрыв при смерти врага/игрока
    public ParticleSystem landDustParticles; // 4. Пыль при приземлении / прыжке
    public ParticleSystem winParticles;      // 5. Конфетти / салют у ворот победы

    [Header("Screen Shake & Hit Stop")]
    [SerializeField] private float defaultShakeDuration = 0.15f;
    [SerializeField] private float defaultShakeMagnitude = 0.2f;
    [SerializeField] private float hitStopDuration = 0.05f;

    private Coroutine shakeCoroutine;
    private Coroutine hitStopCoroutine;
    private bool isHitStopped = false;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        Application.targetFrameRate = 60;
    }

    private void OnDisable()
    {
        // Гарантия из критериев: время всегда возвращается в норму при выключении/перезагрузке
        if (isHitStopped)
        {
            Time.timeScale = 1f;
            isHitStopped = false;
        }
    }

    // Спавн коротких частиц (выбирать из 5 событий)
    public void SpawnParticles(ParticleSystem prefab, Vector3 position)
    {
        if (!juiceEnabled || prefab == null) return;
        ParticleSystem ps = Instantiate(prefab, position, Quaternion.identity);
        ps.Play();
        Destroy(ps.gameObject, ps.main.duration + ps.main.startLifetime.constantMax + 0.1f);
    }

    public void PlayHitJuice(Vector3 pos, bool strongHit = true)
    {
        if (!juiceEnabled) return;
        SpawnParticles(hitParticles, pos);
        if (strongHit)
        {
            ShakeCamera(defaultShakeDuration, defaultShakeMagnitude);
            TriggerHitStop(hitStopDuration);
        }
    }

    public void PlayPickupJuice(Vector3 pos) => SpawnParticles(pickupParticles, pos);
    public void PlayDeathJuice(Vector3 pos)
    {
        if (!juiceEnabled) return;
        SpawnParticles(deathParticles, pos);
        ShakeCamera(0.25f, 0.3f);
    }
    public void PlayLandJuice(Vector3 pos) => SpawnParticles(landDustParticles, pos);
    public void PlayWinJuice(Vector3 pos) => SpawnParticles(winParticles, pos);

    // Тряска камеры (работает даже поверх скрипта слежения камеры через localPosition или смещение)
    public void ShakeCamera(float duration, float magnitude)
    {
        if (!juiceEnabled || Camera.main == null) return;
        if (shakeCoroutine != null) StopCoroutine(shakeCoroutine);
        shakeCoroutine = StartCoroutine(ShakeRoutine(duration, magnitude));
    }

    private IEnumerator ShakeRoutine(float duration, float magnitude)
    {
        Transform cam = Camera.main.transform;
        Vector3 lastOffset = Vector3.zero;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            cam.position -= lastOffset; // Откатываем прошлое смещение, не ломая скрипт камеры
            float damping = 1f - (elapsed / duration);
            lastOffset = (Vector3)(Random.insideUnitCircle * magnitude * damping);
            cam.position += lastOffset;

            elapsed += Time.unscaledDeltaTime;
            yield return null;
        }

        cam.position -= lastOffset;
    }

    // Hit Stop (~0.05 сек) с защитой от паузы
    public void TriggerHitStop(float duration)
    {
        if (!juiceEnabled || isHitStopped || Time.timeScale == 0f) return;
        if (hitStopCoroutine != null) StopCoroutine(hitStopCoroutine);
        hitStopCoroutine = StartCoroutine(HitStopRoutine(duration));
    }

    private IEnumerator HitStopRoutine(float duration)
    {
        isHitStopped = true;
        Time.timeScale = 0.05f;
        yield return new WaitForSecondsRealtime(duration);

        // Возвращаем 1f только если игрок за эти 0.05с не открыл меню паузы!
        if (Time.timeScale > 0f)
            Time.timeScale = 1f;

        isHitStopped = false;
    }
}