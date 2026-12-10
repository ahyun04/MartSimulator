
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;
using System.Collections;

public class CustomerRouletteUI : MonoBehaviour
{
    [Header("룰렛 설정")]
    public float rouletteHeight = 2.2f;
    public float rouletteSize = 200f;
    public float spinDuration = 2f;
    public int extraRotations = 5;

    [Header("한글 폰트")]
    public TMP_FontAsset koreanFont;

    private Canvas canvas;
    private RectTransform wheel;
    private TextMeshProUGUI resultText;
    private Camera mainCamera;

    private Sprite rouletteSprite;

    void Awake()
    {
        mainCamera = Camera.main;
        CreateRoulette();
    }

    void LateUpdate()
    {
        if (canvas == null || !canvas.gameObject.activeSelf)
            return;

        if (mainCamera == null)
            mainCamera = Camera.main;

        if (mainCamera != null)
        {
            // 항상 플레이어 카메라 방향을 바라보게 설정
            canvas.transform.rotation =
                Quaternion.LookRotation(
                    canvas.transform.position - mainCamera.transform.position
                );
        }
    }

    void CreateRoulette()
    {
        // 한글 폰트 확인
        if (koreanFont == null)
            koreanFont = TMP_Settings.defaultFontAsset;

        // 코드로 룰렛 그림 생성
        rouletteSprite = CreateRouletteSprite();

        // 캔버스 생성
        GameObject canvasObj = new GameObject("RouletteCanvas");
        canvasObj.transform.SetParent(transform, false);

        canvasObj.transform.localPosition =
            Vector3.up * rouletteHeight;

        canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.WorldSpace;

        RectTransform canvasRect =
            canvas.GetComponent<RectTransform>();

        canvasRect.sizeDelta =
            new Vector2(rouletteSize, rouletteSize * 1.3f);

        canvasRect.localScale = Vector3.one * 0.005f;

        // 룰렛 이미지
        GameObject wheelObj = new GameObject("Wheel");
        wheelObj.transform.SetParent(canvas.transform, false);

        wheel = wheelObj.AddComponent<RectTransform>();
        wheel.sizeDelta =
            new Vector2(rouletteSize, rouletteSize);

        Image wheelImage = wheelObj.AddComponent<Image>();
        wheelImage.sprite = rouletteSprite;
        wheelImage.preserveAspect = true;

        // 구매 글자
        CreateLabel(
            wheel,
            "구매",
            new Vector2(-45f, 0f),
            24
        );

        // 구매 안 함 글자
        CreateLabel(
            wheel,
            "안 삼",
            new Vector2(45f, 0f),
            24
        );

        // 중앙 원
        GameObject center = new GameObject("Center");
        center.transform.SetParent(wheel, false);

        RectTransform centerRect =
            center.AddComponent<RectTransform>();

        centerRect.sizeDelta = new Vector2(22f, 22f);

        Image centerImage = center.AddComponent<Image>();
        centerImage.color = Color.black;

        // 화살표
        CreateLabel(
            canvas.transform,
            "▼",
            new Vector2(rouletteSize * 0.52f, 0f),
            32
        );

        // 결과 글자
        resultText = CreateLabel(
            canvas.transform,
            "",
            new Vector2(0f, -rouletteSize * 0.6f),
            26
        );

        canvas.gameObject.SetActive(false);
    }

    Sprite CreateRouletteSprite()
    {
        int resolution = 256;

        Texture2D texture = new Texture2D(
            resolution,
            resolution,
            TextureFormat.RGBA32,
            false
        );

        texture.filterMode = FilterMode.Bilinear;

        Color green = new Color(0.1f, 0.8f, 0.3f);
        Color red = new Color(0.9f, 0.15f, 0.15f);

        float center = resolution / 2f;
        float radius = resolution / 2f - 2f;

        for (int y = 0; y < resolution; y++)
        {
            for (int x = 0; x < resolution; x++)
            {
                float dx = x - center;
                float dy = y - center;

                float distance = Mathf.Sqrt(dx * dx + dy * dy);

                Color pixel = Color.clear;

                if (distance <= radius)
                {
                    // 왼쪽 초록색 / 오른쪽 빨간색
                    pixel = x < center ? green : red;

                    // 바깥 검은색 테두리
                    if (distance > radius - 6f)
                        pixel = Color.black;

                    // 가운데 검은색 구분선
                    if (Mathf.Abs(dx) < 3f)
                        pixel = Color.black;
                }

                texture.SetPixel(x, y, pixel);
            }
        }

        texture.Apply();

        return Sprite.Create(
            texture,
            new Rect(0, 0, resolution, resolution),
            new Vector2(0.5f, 0.5f),
            100
        );
    }

    TextMeshProUGUI CreateLabel(
        Transform parent,
        string message,
        Vector2 position,
        float fontSize
    )
    {
        GameObject obj = new GameObject("Label");
        obj.transform.SetParent(parent, false);

        RectTransform rect = obj.AddComponent<RectTransform>();

        rect.sizeDelta = new Vector2(100f, 40f);
        rect.anchoredPosition = position;

        TextMeshProUGUI text =
            obj.AddComponent<TextMeshProUGUI>();

        text.font = koreanFont;
        text.text = message;
        text.fontSize = fontSize;
        text.fontStyle = FontStyles.Bold;
        text.alignment = TextAlignmentOptions.Center;
        text.color = Color.black;

        return text;
    }

    public IEnumerator Spin(
        float buyChance,
        Action<bool> onComplete
    )
    {
        if (canvas == null || wheel == null)
        {
            onComplete?.Invoke(false);
            yield break;
        }

        canvas.gameObject.SetActive(true);

        bool willBuy =
            UnityEngine.Random.value < Mathf.Clamp01(buyChance);

        resultText.text = "";

        // 매번 같은 시작 위치에서 회전
        wheel.localRotation = Quaternion.identity;

        float elapsed = 0f;

        // 구매는 왼쪽 초록색, 안 삼은 오른쪽 빨간색
        float finalAngle = willBuy ? 180f : 0f;

        float targetRotation =
            (360f * extraRotations) + finalAngle;

        while (elapsed < spinDuration)
        {
            elapsed += Time.deltaTime;

            float t = Mathf.Clamp01(elapsed / spinDuration);

            // 처음 빠르고 마지막에 천천히 멈춤
            float smoothT = 1f - Mathf.Pow(1f - t, 4f);

            float angle = Mathf.Lerp(
                0f,
                targetRotation,
                smoothT
            );

            wheel.localRotation =
                Quaternion.Euler(0f, 0f, angle);

            yield return null;
        }

        wheel.localRotation =
            Quaternion.Euler(0f, 0f, targetRotation);

        resultText.text = willBuy ? "구매!" : "구매 안 함";

        yield return new WaitForSeconds(0.8f);

        canvas.gameObject.SetActive(false);

        onComplete?.Invoke(willBuy);
    }
}
