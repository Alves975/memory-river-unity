using UnityEngine;
using UnityEngine.UI;

[ExecuteAlways]
[RequireComponent(typeof(RectTransform))]
public class FullscreenBackgroundFitter : MonoBehaviour
{
    public enum FitMode
    {
        Cover,
        Contain
    }

    [SerializeField] private FitMode fitMode = FitMode.Cover;

    private RectTransform _rectTransform;
    private Image _image;

    private void OnEnable()
    {
        Apply();
    }

    private void OnValidate()
    {
        Apply();
    }

    private void OnRectTransformDimensionsChange()
    {
        Apply();
    }

    private void LateUpdate()
    {
        if (!Application.isPlaying)
            Apply();
    }

    private void Apply()
    {
        if (_rectTransform == null)
            _rectTransform = GetComponent<RectTransform>();

        RectTransform parentRect = _rectTransform.parent as RectTransform;
        if (parentRect == null)
            return;

        if (_image == null)
            _image = GetComponent<Image>();

        if (_image != null)
            _image.raycastTarget = false;

        float parentWidth = parentRect.rect.width;
        float parentHeight = parentRect.rect.height;
        if (parentWidth <= 0f || parentHeight <= 0f)
            return;

        float aspect = 16f / 9f;
        if (_image != null && _image.sprite != null && _image.sprite.rect.height > 0f)
            aspect = _image.sprite.rect.width / _image.sprite.rect.height;

        float widthFromParent = parentWidth;
        float heightFromParent = parentWidth / aspect;
        float widthFromHeight = parentHeight * aspect;
        float heightFromHeight = parentHeight;

        float targetWidth;
        float targetHeight;

        if (fitMode == FitMode.Cover)
        {
            targetWidth = widthFromParent;
            targetHeight = heightFromParent;

            if (targetHeight < parentHeight)
            {
                targetHeight = heightFromHeight;
                targetWidth = widthFromHeight;
            }
        }
        else
        {
            targetWidth = widthFromParent;
            targetHeight = heightFromParent;

            if (targetHeight > parentHeight)
            {
                targetHeight = heightFromHeight;
                targetWidth = widthFromHeight;
            }
        }

        _rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
        _rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
        _rectTransform.pivot = new Vector2(0.5f, 0.5f);
        _rectTransform.anchoredPosition = Vector2.zero;
        _rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, targetWidth);
        _rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, targetHeight);
    }
}
