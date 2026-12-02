using System.Collections;
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class HitFlash : MonoBehaviour
{
    [SerializeField] private Color flashColor = new Color(1f, 1f, 1f, 0.85f); // Белая вспышка (Alpha = 0.85)
    [SerializeField] private float flashDuration = 0.1f;

    private SpriteRenderer sr;
    private MaterialPropertyBlock propBlock;
    private Coroutine flashRoutine;

    private static readonly int FlashColorID = Shader.PropertyToID("_FlashColor");
    private static readonly Color ClearFlash = new Color(1f, 1f, 1f, 0f);

    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        propBlock = new MaterialPropertyBlock();
    }

    private void OnDisable()
    {
        // Сбрасываем вспышку, если объект выключили или перезагрузили сцену
        if (sr != null && propBlock != null)
        {
            sr.GetPropertyBlock(propBlock);
            propBlock.SetColor(FlashColorID, ClearFlash);
            sr.SetPropertyBlock(propBlock);
        }
    }

    public void Flash()
    {
        if (JuiceManager.Instance != null && !JuiceManager.Instance.juiceEnabled) return;
        if (sr == null) return;

        if (flashRoutine != null) StopCoroutine(flashRoutine);
        flashRoutine = StartCoroutine(FlashRoutine());
    }

    private IEnumerator FlashRoutine()
    {
        sr.GetPropertyBlock(propBlock);
        propBlock.SetColor(FlashColorID, flashColor);
        sr.SetPropertyBlock(propBlock);

        yield return new WaitForSecondsRealtime(flashDuration);

        sr.GetPropertyBlock(propBlock);
        propBlock.SetColor(FlashColorID, ClearFlash);
        sr.SetPropertyBlock(propBlock);
        flashRoutine = null;
    }
}