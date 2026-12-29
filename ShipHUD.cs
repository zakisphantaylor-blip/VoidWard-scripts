using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

[DefaultExecutionOrder(1000)]
public class ShipHUD : MonoBehaviour
{
    [Header("HUD")]
    [SerializeField] private Vector2 panelSize = new Vector2(560f, 100f);
    [SerializeField] private float bottomOffset = 10f;
    [SerializeField] private float horizontalOffset = 50f;

    [Header("Screen Brackets")]
    [SerializeField] private float bracketSpacing = 96f;
    [SerializeField] private float bracketWidth = 28f;
    [SerializeField] private float bracketHeight = 58.8f;
    [SerializeField] private float bracketScreenRadius = 150f;
    [SerializeField] private float bracketSmoothTime = 0.2f;
    [SerializeField] private float bracketReturnSpeed = 1.2f;
    [SerializeField] private float mouseMovementSensitivity = 0.5f;
    [SerializeField] private float altBracketMaxOffset = 350f;
    [SerializeField] private float altBracketSensitivity = 1f;

    [Header("Mouse Follow")]
    [SerializeField] private float mouseFollowSmoothTime = 0.08f;

    [Header("Space Center Return")]
    [SerializeField] private float spaceCenterReturnSpeed = 18f;

    [Header("Alt Reticle")]
    [SerializeField] private float altMaxAngle = 80f;
    [SerializeField] private float altMinScale = 0.35f;
    [SerializeField] private float altScaleSmoothTime = 0.15f;

    [Header("Alt Visibility")]
    [SerializeField] private float altHorizontalHideAngle = 75f;
    [SerializeField] private float altVerticalHideAngle = 45f;

    [Header("Alt Smooth Visibility")]
    [SerializeField] private float altFadeSpeed = 3f;
    [SerializeField] private float altScreenFadeDistance = 140f;

    [Header("Blaster Heat Indicator")]
    [SerializeField] private BlasterSystem blasterSystem;

    [SerializeField] private Color heatGreen =
        new Color(0.1f, 1f, 0.15f, 1f);

    [SerializeField] private Color heatYellow =
        new Color(1f, 0.9f, 0.05f, 1f);

    [SerializeField] private Color heatOrange =
        new Color(1f, 0.38f, 0.02f, 1f);

    [SerializeField] private Color heatRed =
        new Color(1f, 0.04f, 0.02f, 1f);

    [SerializeField] private Color heatBackground =
        new Color(0.25f, 0.26f, 0.29f, 1f);

    [SerializeField] private float heatColorSmoothSpeed = 5f;

    [Header("Warp Status HUD")]
    [SerializeField] private bool showWarpStatus = true;

    [SerializeField] private Vector2 warpStatusPosition =
        new Vector2(45f, 65f);

    [SerializeField] private float warpStatusWidth = 220f;
    [SerializeField] private float warpTitleHeight = 28f;
    [SerializeField] private float warpSubtitleHeight = 22f;
    [SerializeField] private int warpTitleFontSize = 19;
    [SerializeField] private int warpSubtitleFontSize = 11;
    [SerializeField] private float warpTitleToSubtitleSpacing = 19f;

    [SerializeField] private FontStyle warpTitleFontStyle =
        FontStyle.Bold;

    [SerializeField] private FontStyle warpSubtitleFontStyle =
        FontStyle.Normal;

    [SerializeField] private Color warpTitleColor = Color.white;
    [SerializeField] private Color warpSubtitleColor = Color.white;
    [SerializeField] private bool showWarpStatusShadow = false;

    [SerializeField] private Color warpShadowColor =
        new Color(0f, 0f, 0f, 0.8f);

    [SerializeField] private Vector2 warpShadowDistance =
        new Vector2(1f, -1f);

    [Header("Warp Status Text")]
    [SerializeField] private string aligningText = "ALIGNING";
    [SerializeField] private string jumpingText = "JUMPING";
    [SerializeField] private string cruisingText = "CRUISING";
    [SerializeField] private string cancelWarpText = "PRESS X TO STOP";
    [SerializeField] private string targetTimeText = "TO TARGET";

    [Header("Jumping Text Fill")]
    [SerializeField] private bool enableJumpingFill = true;

    [SerializeField] private float jumpingFillDuration = 3f;

    [SerializeField] private Color jumpingUnfilledColor =
        new Color(0.35f, 0.35f, 0.35f, 1f);

    [SerializeField] private Color jumpingFilledColor = Color.white;

    private ShipCombatStats shipStats;
    private ShipMovement shipMovement;
    private ShipThirdPersonCamera thirdPersonCamera;
    private ShipWarpSystem shipWarpSystem;

    private Transform flightDirection;
    private Transform reticleObject;

    private Canvas canvas;
    private GameObject panel;

    private Image shieldFill;
    private Image hullFill;

    private RectTransform speedMarker;
    private RectTransform speedArrow;
    private RectTransform speedTrail;

    private Text speedValueText;
    private Text percentageText;

    private Text warpTitleText;
    private Text warpSubtitleText;

    private JumpingTextFillEffect jumpingTextFillEffect;

    private float jumpingFillProgress;
    private WarpPhase previousWarpPhase = WarpPhase.None;

    private GameObject reticleRoot;
    private RectTransform reticleArrow;
    private CanvasGroup reticleArrowCanvasGroup;

    private RectTransform screenCircle;
    private RectTransform leftBracket;
    private RectTransform rightBracket;
    private RectTransform centerDiamond;

    private CanvasGroup leftBracketCanvasGroup;
    private CanvasGroup rightBracketCanvasGroup;
    private CanvasGroup diamondCanvasGroup;

    private HUDBracketGraphic leftBracketGraphic;
    private HUDBracketGraphic rightBracketGraphic;

    private Vector2 leftBracketBasePosition;
    private Vector2 rightBracketBasePosition;

    private Vector2 currentBracketOffset;
    private Vector2 bracketTargetOffset;
    private Vector2 bracketOffsetVelocity;

    private Vector2 mouseDirection;

    private float arrowIdleTimer;
    private float arrowAlpha;

    private float arrowCurrentAngle;
    private float arrowTargetAngle;
    private float arrowAngleVelocity;

    private bool initialized;
    private bool wasAltPressed;
    private bool altAimReady;

    private Quaternion altStartCameraLocalRotation;
    private Camera altCamera;

    private float altHorizontalDirection;
    private Color currentHeatColor;

    private const float IndicatorScale = 0.45f;

    private const float SpeedTrackLeft = -337f;
    private const float SpeedTrackRight = -117f;
    private const float SpeedTrackY = 30f;
    private const float SpeedTrailHeight = 45f;

    private const float DisplayMaxForwardSpeed = 274f;
    private const float DisplayMaxBackwardSpeed = 54f;

    private const float ReticleRadius = 16f;

    private const float ArrowFadeDelay = 0.04f;
    private const float ArrowFadeDuration = 0.18f;
    private const float ArrowFadeInDuration = 0.08f;

    private const float MouseMovementThreshold = 5f;

    private const float ArrowWidth = 5.04f;
    private const float ArrowHeight = 8.4f;

    private const float ArrowRotationSmoothTime = 0.045f;

    private bool IsSpacePressed()
    {
        return Keyboard.current != null &&
               Keyboard.current.spaceKey.isPressed;
    }

    // ==================================================
    // INITIALIZATION
    // ==================================================

    public void Initialize(ShipCombatStats stats)
    {
        shipStats = stats;

        FindShipComponents();
        CreateHUD();

        initialized = true;

        UpdateHUD();
        UpdateVisibility();
        UpdateThirdPersonReticle();
    }

    public void Initialize(
        ShipCombatStats stats,
        float energyCapacity,
        float energyRegeneration,
        ShipMovement movement)
    {
        shipStats = stats;
        shipMovement = movement;

        FindShipComponents();

        if (movement != null)
            shipMovement = movement;

        CreateHUD();

        initialized = true;

        UpdateHUD();
        UpdateVisibility();
        UpdateThirdPersonReticle();
    }

    private void FindShipComponents()
    {
        if (shipMovement == null)
            shipMovement = GetComponentInChildren<ShipMovement>(true);

        if (thirdPersonCamera == null)
        {
            thirdPersonCamera =
                GetComponentInChildren<ShipThirdPersonCamera>(true);
        }

        if (blasterSystem == null)
        {
            blasterSystem =
                GetComponentInChildren<BlasterSystem>(true);
        }

        if (shipWarpSystem == null)
        {
            shipWarpSystem =
                GetComponentInChildren<ShipWarpSystem>(true);
        }

        Transform searchRoot = shipMovement != null
            ? shipMovement.transform.root
            : transform.root;

        flightDirection = null;
        reticleObject = null;

        Transform[] children =
            searchRoot.GetComponentsInChildren<Transform>(true);

        foreach (Transform child in children)
        {
            if (flightDirection == null && child.name == "FlightDirection")
                flightDirection = child;

            if (reticleObject == null && child.name == "Reticle Object")
                reticleObject = child;

            if (flightDirection != null && reticleObject != null)
                break;
        }

        if (flightDirection == null)
        {
            Debug.LogWarning(
                "ShipHUD: FlightDirection not found. " +
                "Using ship transform as direction reference."
            );
        }

        if (shipMovement == null)
            Debug.LogWarning("ShipHUD: ShipMovement not found.");

        if (thirdPersonCamera == null)
            Debug.LogWarning("ShipHUD: ShipThirdPersonCamera not found.");

        if (blasterSystem == null)
            Debug.LogWarning("ShipHUD: BlasterSystem not found.");

        if (shipWarpSystem == null)
            Debug.LogWarning("ShipHUD: ShipWarpSystem not found.");
    }

    private Transform GetDirectionTransform()
    {
        if (flightDirection != null)
            return flightDirection;

        if (shipMovement != null)
            return shipMovement.transform;

        return transform.root;
    }

    // ==================================================
    // UPDATE
    // ==================================================

    private void Update()
    {
        if (!initialized)
            return;

        UpdateVisibility();
        UpdateHUD();
    }

    private void OnEnable()
    {
        Canvas.willRenderCanvases += UpdateReticleBeforeCanvasRender;
    }

    private void OnDisable()
    {
        Canvas.willRenderCanvases -= UpdateReticleBeforeCanvasRender;
    }

    private void UpdateReticleBeforeCanvasRender()
    {
        if (!initialized || reticleRoot == null || !reticleRoot.activeInHierarchy)
            return;

        if (thirdPersonCamera != null && thirdPersonCamera.IsThirdPerson())
            return;

        if (!ShipCockpit.PlayerIsInShip)
            return;

        UpdateFirstPersonReticlePosition();
    }

    private void LateUpdate()
    {
        if (!initialized)
            return;

        UpdateThirdPersonReticle();
    }

    private void UpdateVisibility()
    {
        if (canvas == null)
            return;

        bool shouldShow = ShipCockpit.PlayerIsInShip;

        if (canvas.gameObject.activeSelf != shouldShow)
            canvas.gameObject.SetActive(shouldShow);
    }

    // ==================================================
    // HUD UPDATE
    // ==================================================

    private void UpdateHUD()
    {
        if (shipStats != null)
        {
            if (shieldFill != null)
            {
                float value = shipStats.MaxShield > 0f
                    ? shipStats.CurrentShield / shipStats.MaxShield
                    : 0f;

                shieldFill.fillAmount = Mathf.Clamp01(value);
            }

            if (hullFill != null)
            {
                float value = shipStats.MaxHull > 0f
                    ? shipStats.CurrentHull / shipStats.MaxHull
                    : 0f;

                hullFill.fillAmount = Mathf.Clamp01(value);
            }
        }

        UpdateSpeedIndicator();
        UpdateSpeedText();
        UpdateHeatBrackets();
        UpdateWarpStatus();
    }

    // ==================================================
    // WARP STATUS
    // ==================================================

    private void UpdateWarpStatus()
    {
        if (!showWarpStatus)
        {
            SetWarpStatusVisible(false);
            return;
        }

        if (warpTitleText == null || warpSubtitleText == null)
            return;

        if (shipWarpSystem == null)
            shipWarpSystem =
                GetComponentInChildren<ShipWarpSystem>(true);

        if (shipWarpSystem == null || !shipWarpSystem.IsWarping)
        {
            SetWarpStatusVisible(false);

            previousWarpPhase = WarpPhase.None;
            jumpingFillProgress = 0f;

            return;
        }

        WarpPhase currentPhase = shipWarpSystem.CurrentPhase;

        if (currentPhase != previousWarpPhase)
        {
            if (currentPhase == WarpPhase.Jumping)
                jumpingFillProgress = 0f;

            previousWarpPhase = currentPhase;
        }

        string title = "";
        string subtitle = "";

        switch (currentPhase)
        {
            case WarpPhase.Aligning:
                title = aligningText;
                subtitle = cancelWarpText;
                break;

            case WarpPhase.Jumping:
                title = jumpingText;
                subtitle = cancelWarpText;
                break;

            case WarpPhase.Cruising:
                title = cruisingText;

                float remaining = Mathf.Max(
                    0f,
                    shipWarpSystem.RemainingTime
                );

                int totalSeconds = Mathf.CeilToInt(remaining);
                int minutes = totalSeconds / 60;
                int seconds = totalSeconds % 60;

                subtitle =
                    minutes.ToString("0") + ":" +
                    seconds.ToString("00") + " " +
                    targetTimeText;
                break;
        }

        bool visible = !string.IsNullOrEmpty(title);

        SetWarpStatusVisible(visible);

        if (!visible)
            return;

        warpTitleText.text = title;
        warpSubtitleText.text = subtitle;

        warpSubtitleText.color = warpSubtitleColor;

        UpdateJumpingFill();
    }

    private void UpdateJumpingFill()
    {
        if (warpTitleText == null)
            return;

        bool isJumping =
            shipWarpSystem != null &&
            shipWarpSystem.IsWarping &&
            shipWarpSystem.CurrentPhase == WarpPhase.Jumping;

        if (!enableJumpingFill || !isJumping)
        {
            warpTitleText.color = warpTitleColor;

            if (jumpingTextFillEffect != null)
            {
                jumpingTextFillEffect.SetColors(
                    Color.white,
                    Color.white
                );

                jumpingTextFillEffect.SetProgress(1f);
            }

            return;
        }

        jumpingFillProgress = Mathf.MoveTowards(
            jumpingFillProgress,
            1f,
            Time.unscaledDeltaTime /
            Mathf.Max(0.01f, jumpingFillDuration)
        );

        warpTitleText.color = Color.white;

        if (jumpingTextFillEffect != null)
        {
            jumpingTextFillEffect.SetColors(
                jumpingUnfilledColor,
                jumpingFilledColor
            );

            jumpingTextFillEffect.SetProgress(
                jumpingFillProgress
            );
        }
    }

    private void SetWarpStatusVisible(bool visible)
    {
        if (warpTitleText != null &&
            warpTitleText.gameObject.activeSelf != visible)
        {
            warpTitleText.gameObject.SetActive(visible);
        }

        if (warpSubtitleText != null &&
            warpSubtitleText.gameObject.activeSelf != visible)
        {
            warpSubtitleText.gameObject.SetActive(visible);
        }
    }

    private void CreateWarpStatus(Transform parent)
    {
        warpTitleText = CreateWarpText(
            parent,
            "WarpTitle",
            warpStatusPosition,
            new Vector2(warpStatusWidth, warpTitleHeight),
            warpTitleFontSize,
            warpTitleFontStyle,
            warpTitleColor
        );

        Vector2 subtitlePosition = warpStatusPosition -
            new Vector2(0f, warpTitleToSubtitleSpacing);

        warpSubtitleText = CreateWarpText(
            parent,
            "WarpSubtitle",
            subtitlePosition,
            new Vector2(warpStatusWidth, warpSubtitleHeight),
            warpSubtitleFontSize,
            warpSubtitleFontStyle,
            warpSubtitleColor
        );

        warpTitleText.text = "";
        warpSubtitleText.text = "";

        warpTitleText.supportRichText = false;

        jumpingTextFillEffect =
            warpTitleText.gameObject.AddComponent<JumpingTextFillEffect>();

        jumpingTextFillEffect.SetColors(
            jumpingUnfilledColor,
            jumpingFilledColor
        );

        jumpingTextFillEffect.SetProgress(0f);

        SetWarpStatusVisible(false);
    }

    private Text CreateWarpText(
        Transform parent,
        string objectName,
        Vector2 position,
        Vector2 size,
        int fontSize,
        FontStyle fontStyle,
        Color color)
    {
        GameObject obj = new GameObject(
            objectName,
            typeof(RectTransform),
            typeof(CanvasRenderer),
            typeof(Text)
        );

        obj.transform.SetParent(parent, false);

        RectTransform rect = obj.GetComponent<RectTransform>();

        rect.anchorMin = new Vector2(0f, 0.5f);
        rect.anchorMax = new Vector2(0f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);

        rect.anchoredPosition = position;
        rect.sizeDelta = size;

        Text text = obj.GetComponent<Text>();

        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        text.fontSize = fontSize;
        text.fontStyle = fontStyle;
        text.alignment = TextAnchor.MiddleCenter;
        text.resizeTextForBestFit = false;
        text.horizontalOverflow = HorizontalWrapMode.Overflow;
        text.verticalOverflow = VerticalWrapMode.Overflow;
        text.color = color;
        text.raycastTarget = false;
        text.supportRichText = false;

        if (showWarpStatusShadow)
        {
            Shadow shadow = obj.AddComponent<Shadow>();
            shadow.effectColor = warpShadowColor;
            shadow.effectDistance = warpShadowDistance;
        }

        return text;
    }

    // ==================================================
    // HEAT
    // ==================================================

    private Color GetHeatColor(float heat)
    {
        if (heat < 0.2f)
            return Color.Lerp(heatGreen, heatYellow, heat / 0.2f);

        if (heat < 0.4f)
        {
            return Color.Lerp(
                heatYellow,
                heatOrange,
                (heat - 0.2f) / 0.2f
            );
        }

        if (heat < 0.85f)
        {
            return Color.Lerp(
                heatOrange,
                heatRed,
                (heat - 0.4f) / 0.45f
            );
        }

        return heatRed;
    }

    private void UpdateHeatBrackets()
    {
        if (blasterSystem == null)
            return;

        float heat = Mathf.Clamp01(blasterSystem.Heat01);
        Color targetColor = GetHeatColor(heat);

        currentHeatColor = Color.Lerp(
            currentHeatColor,
            targetColor,
            Time.unscaledDeltaTime * heatColorSmoothSpeed
        );

        if (leftBracketGraphic != null)
        {
            leftBracketGraphic.fillAmount = heat;
            leftBracketGraphic.fillColor = currentHeatColor;
            leftBracketGraphic.backgroundColor = heatBackground;
            leftBracketGraphic.SetVerticesDirty();
        }

        if (rightBracketGraphic != null)
        {
            rightBracketGraphic.fillAmount = heat;
            rightBracketGraphic.fillColor = currentHeatColor;
            rightBracketGraphic.backgroundColor = heatBackground;
            rightBracketGraphic.SetVerticesDirty();
        }
    }

    // ==================================================
    // SPEED
    // ==================================================

    private void UpdateSpeedText()
    {
        if (speedValueText == null || shipMovement == null)
            return;

        speedValueText.text =
            Mathf.RoundToInt(shipMovement.CurrentForwardSpeed).ToString();
    }

    private void UpdateSpeedIndicator()
    {
        if (shipMovement == null ||
            speedMarker == null ||
            speedArrow == null ||
            speedTrail == null)
            return;

        float currentSpeed = shipMovement.CurrentForwardSpeed;
        float normalizedSpeed;

        if (currentSpeed < 0f)
        {
            normalizedSpeed = Mathf.Clamp01(
                Mathf.Abs(currentSpeed) / DisplayMaxBackwardSpeed
            ) * 0.375f;
        }
        else
        {
            normalizedSpeed = Mathf.Clamp01(
                currentSpeed / DisplayMaxForwardSpeed
            );
        }

        float markerX = Mathf.Lerp(
            SpeedTrackLeft,
            SpeedTrackRight,
            normalizedSpeed
        );

        speedMarker.anchoredPosition = new Vector2(
            markerX * IndicatorScale,
            SpeedTrackY * IndicatorScale
        );

        speedArrow.anchoredPosition = new Vector2(
            markerX * IndicatorScale,
            61f * IndicatorScale
        );

        float trailWidth = Mathf.Max(0f, markerX - SpeedTrackLeft);
        float trailCenter = SpeedTrackLeft + trailWidth * 0.5f;

        speedTrail.anchoredPosition = new Vector2(
            trailCenter * IndicatorScale,
            SpeedTrackY * IndicatorScale
        );

        speedTrail.sizeDelta = new Vector2(
            trailWidth * IndicatorScale,
            SpeedTrailHeight * IndicatorScale
        );

        speedTrail.gameObject.SetActive(trailWidth > 0.1f);
    }

    // ==================================================
    // CREATE HUD
    // ==================================================

    private void CreateHUD()
    {
        if (canvas != null)
            Destroy(canvas.gameObject);

        currentHeatColor = heatGreen;

        GameObject canvasObject = new GameObject("ShipHUDCanvas");
        canvasObject.transform.SetParent(transform, false);

        canvas = canvasObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 201;

        CanvasScaler scaler =
            canvasObject.AddComponent<CanvasScaler>();

        scaler.uiScaleMode = CanvasScaler.ScaleMode.ConstantPixelSize;
        scaler.scaleFactor = 1f;

        canvasObject.AddComponent<GraphicRaycaster>();

        panel = new GameObject("ShipStatusPanel");
        panel.transform.SetParent(canvas.transform, false);

        RectTransform panelRect =
            panel.AddComponent<RectTransform>();

        panelRect.anchorMin = new Vector2(0.5f, 0f);
        panelRect.anchorMax = new Vector2(0.5f, 0f);
        panelRect.pivot = new Vector2(0.5f, 0f);

        panelRect.anchoredPosition =
            new Vector2(horizontalOffset, bottomOffset);

        panelRect.sizeDelta = panelSize;

        CreateLeftIndicators(panel.transform);
        CreateHexagon(panel.transform);
        CreateWarpStatus(panel.transform);
        CreateStatusBars(panel.transform);
        CreateRightSquare(panel.transform);
        CreateThirdPersonReticle();
    }

    // ==================================================
    // LEFT INDICATORS
    // ==================================================

    private void CreateLeftIndicators(Transform parent)
    {
        int firstIndicator = parent.childCount;

        CreateSmallBlock(
            parent, "UpperTrack",
            new Vector2(-223.5f, 30f),
            new Vector2(227f, 6f),
            new Color(0.35f, 0.38f, 0.42f)
        );

        float[] tickPositions = { -270f, -215f, -160f };

        for (int i = 0; i < tickPositions.Length; i++)
        {
            CreateSmallBlock(
                parent,
                "UpperGrayBar_" + (i + 2),
                new Vector2(tickPositions[i], 30f),
                new Vector2(5f, 35f),
                new Color(0.55f, 0.58f, 0.62f)
            );
        }

        Image trailImage = CreateSmallBlock(
            parent,
            "SpeedBlueTrail",
            new Vector2(SpeedTrackLeft, SpeedTrackY),
            new Vector2(0f, SpeedTrailHeight),
            new Color(0.10f, 0.48f, 0.95f, 0.45f)
        );

        speedTrail = trailImage.rectTransform;

        CreateSmallBlock(
            parent,
            "UpperGrayBar_1",
            new Vector2(-337f, 30f),
            new Vector2(7f, 57f),
            new Color(0.48f, 0.51f, 0.55f)
        );

        Image marker = CreateSmallBlock(
            parent,
            "UpperBlueMarker",
            new Vector2(-337f, 30f),
            new Vector2(7f, 57f),
            new Color(0.20f, 0.55f, 0.95f)
        );

        speedMarker = marker.rectTransform;

        speedArrow = CreateTriangle(
            parent,
            "UpperWhiteTriangle",
            new Vector2(-337f, 61f),
            new Vector2(29f, 19f),
            Color.white
        );

        CreateSmallBlock(
            parent,
            "UpperGrayBar_5",
            new Vector2(-110f, 30f),
            new Vector2(7f, 57f),
            new Color(0.48f, 0.51f, 0.55f)
        );

        CreateSmallBlock(
            parent,
            "UpperValueBackground",
            new Vector2(-52f, 30f),
            new Vector2(105f, 57f),
            new Color(0.09f, 0.08f, 0.20f)
        );

        float startX = -342f;
        float segmentWidth = 18f;
        float segmentGap = 5.5f;

        for (int i = 0; i < 10; i++)
        {
            float x = startX + i * (segmentWidth + segmentGap);

            CreateSmallBlock(
                parent,
                "YellowSegment_" + i,
                new Vector2(x + segmentWidth / 2f, -30f),
                new Vector2(segmentWidth, 56f),
                new Color(0.76f, 0.78f, 0.015f)
            );
        }

        CreateSmallBlock(
            parent,
            "LowerValueBackground",
            new Vector2(-52f, -30f),
            new Vector2(105f, 56f),
            new Color(0.19f, 0.20f, 0.08f)
        );

        for (int i = firstIndicator; i < parent.childCount; i++)
        {
            RectTransform rect =
                parent.GetChild(i).GetComponent<RectTransform>();

            if (rect == null)
                continue;

            rect.anchoredPosition *= IndicatorScale;
            rect.sizeDelta *= IndicatorScale;
        }

        speedValueText = CreateValueText(
            parent, "SpeedValueText",
            new Vector2(-52f, 30f),
            new Vector2(105f, 57f),
            Color.white, "0"
        );

        percentageText = CreateValueText(
            parent, "PercentageText",
            new Vector2(-52f, -30f),
            new Vector2(105f, 56f),
            new Color(0.15f, 1f, 0.25f, 1f),
            "100%"
        );
    }

    private Text CreateValueText(
        Transform parent,
        string objectName,
        Vector2 position,
        Vector2 size,
        Color color,
        string initialText)
    {
        GameObject obj = new GameObject(
            objectName,
            typeof(RectTransform),
            typeof(CanvasRenderer),
            typeof(Text)
        );

        obj.transform.SetParent(parent, false);

        RectTransform rect = obj.GetComponent<RectTransform>();

        rect.anchorMin = new Vector2(0f, 0.5f);
        rect.anchorMax = new Vector2(0f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);

        rect.anchoredPosition = position * IndicatorScale;
        rect.sizeDelta = size * IndicatorScale;

        Text text = obj.GetComponent<Text>();

        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        text.fontSize = objectName == "PercentageText" ? 16 : 20;
        text.fontStyle = FontStyle.Normal;
        text.alignment = TextAnchor.MiddleCenter;
        text.resizeTextForBestFit = true;
        text.resizeTextMinSize = 10;
        text.resizeTextMaxSize =
            objectName == "PercentageText" ? 16 : 20;

        text.horizontalOverflow = HorizontalWrapMode.Overflow;
        text.verticalOverflow = VerticalWrapMode.Overflow;
        text.color = color;
        text.text = initialText;
        text.raycastTarget = false;

        return text;
    }

    private Image CreateSmallBlock(
        Transform parent,
        string objectName,
        Vector2 position,
        Vector2 size,
        Color color)
    {
        GameObject obj = new GameObject(
            objectName,
            typeof(RectTransform),
            typeof(CanvasRenderer),
            typeof(Image)
        );

        obj.transform.SetParent(parent, false);

        RectTransform rect = obj.GetComponent<RectTransform>();

        rect.anchorMin = new Vector2(0f, 0.5f);
        rect.anchorMax = new Vector2(0f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);

        rect.anchoredPosition = position;
        rect.sizeDelta = size;

        Image image = obj.GetComponent<Image>();
        image.color = color;
        image.raycastTarget = false;

        return image;
    }

    private RectTransform CreateTriangle(
        Transform parent,
        string objectName,
        Vector2 position,
        Vector2 size,
        Color color)
    {
        GameObject obj = new GameObject(
            objectName,
            typeof(RectTransform),
            typeof(CanvasRenderer)
        );

        obj.transform.SetParent(parent, false);

        RectTransform rect = obj.GetComponent<RectTransform>();

        rect.anchorMin = new Vector2(0f, 0.5f);
        rect.anchorMax = new Vector2(0f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);

        rect.anchoredPosition = position;
        rect.sizeDelta = size;

        HUDTriangleGraphic graphic =
            obj.AddComponent<HUDTriangleGraphic>();

        graphic.color = color;

        return rect;
    }

    // ==================================================
    // HEXAGON
    // ==================================================

    private void CreateHexagon(Transform parent)
    {
        CreateHexagonLayer(
            parent, "HexagonGrayBorder",
            new Vector2(69f, 81.74f),
            new Color(0.30f, 0.32f, 0.36f, 1f)
        );

        CreateHexagonLayer(
            parent, "HexagonDarkBackground",
            new Vector2(62.1f, 73.57f),
            new Color(0.12f, 0.13f, 0.15f, 1f)
        );
    }

    private void CreateHexagonLayer(
        Transform parent,
        string objectName,
        Vector2 size,
        Color color)
    {
        GameObject hexagon = new GameObject(
            objectName,
            typeof(RectTransform),
            typeof(CanvasRenderer)
        );

        hexagon.transform.SetParent(parent, false);

        RectTransform rect = hexagon.GetComponent<RectTransform>();

        rect.anchorMin = new Vector2(0f, 0.5f);
        rect.anchorMax = new Vector2(0f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = new Vector2(45f, 0f);
        rect.sizeDelta = size;

        HUDPolygonGraphic graphic =
            hexagon.AddComponent<HUDPolygonGraphic>();

        graphic.color = color;
    }

    // ==================================================
    // STATUS BARS
    // ==================================================

    private void CreateStatusBars(Transform parent)
    {
        CreateBar(
            parent, "ShieldBar",
            new Vector2(88f, 15f),
            new Vector2(340f, 24f),
            new Color(0.10f, 0.14f, 0.20f, 1f),
            new Color(0.02f, 0.62f, 1f, 1f),
            out shieldFill
        );

        CreateBar(
            parent, "HullBar",
            new Vector2(88f, -15f),
            new Vector2(340f, 24f),
            new Color(0.17f, 0.11f, 0.13f, 1f),
            new Color(0.95f, 0.12f, 0.20f, 1f),
            out hullFill
        );
    }

    private void CreateBar(
        Transform parent,
        string objectName,
        Vector2 position,
        Vector2 size,
        Color backgroundColor,
        Color fillColor,
        out Image fillImage)
    {
        GameObject background = new GameObject(objectName);
        background.transform.SetParent(parent, false);

        RectTransform backgroundRect =
            background.AddComponent<RectTransform>();

        backgroundRect.anchorMin = new Vector2(0f, 0.5f);
        backgroundRect.anchorMax = new Vector2(0f, 0.5f);
        backgroundRect.pivot = new Vector2(0f, 0.5f);

        backgroundRect.anchoredPosition = position;
        backgroundRect.sizeDelta = size;

        Image backgroundImage = background.AddComponent<Image>();
        backgroundImage.color = backgroundColor;

        Outline outline = background.AddComponent<Outline>();
        outline.effectColor = Color.black;
        outline.effectDistance = new Vector2(1f, -1f);

        GameObject fill = new GameObject("Fill");
        fill.transform.SetParent(background.transform, false);

        RectTransform fillRect = fill.AddComponent<RectTransform>();

        fillRect.anchorMin = Vector2.zero;
        fillRect.anchorMax = Vector2.one;
        fillRect.offsetMin = new Vector2(3f, 1.5f);
        fillRect.offsetMax = new Vector2(-3f, -1.5f);

        fillImage = fill.AddComponent<Image>();
        fillImage.color = fillColor;
        fillImage.type = Image.Type.Filled;
        fillImage.fillMethod = Image.FillMethod.Horizontal;
        fillImage.fillOrigin = (int)Image.OriginHorizontal.Left;
        fillImage.fillAmount = 1f;
    }

    // ==================================================
    // RIGHT SQUARE
    // ==================================================

    private void CreateRightSquare(Transform parent)
    {
        GameObject square = new GameObject(
            "RightSquare",
            typeof(RectTransform)
        );

        square.transform.SetParent(parent, false);

        RectTransform rect = square.GetComponent<RectTransform>();

        rect.anchorMin = new Vector2(0f, 0.5f);
        rect.anchorMax = new Vector2(0f, 0.5f);
        rect.pivot = new Vector2(0f, 0.5f);
        rect.anchoredPosition = new Vector2(438f, 0f);
        rect.sizeDelta = new Vector2(52f, 52f);

        Image image = square.AddComponent<Image>();
        image.color = new Color(0.12f, 0.13f, 0.15f, 1f);

        Outline outline = square.AddComponent<Outline>();
        outline.effectColor = Color.black;
        outline.effectDistance = new Vector2(1f, -1f);
    }

    // ==================================================
    // THIRD PERSON RETICLE
    // ==================================================

    private void CreateThirdPersonReticle()
    {
        reticleRoot = new GameObject(
            "ThirdPersonReticle",
            typeof(RectTransform),
            typeof(Canvas)
        );

        reticleRoot.transform.SetParent(canvas.transform, false);

        Canvas reticleCanvas = reticleRoot.GetComponent<Canvas>();
        reticleCanvas.overrideSorting = true;
        reticleCanvas.sortingOrder = 200;

        RectTransform rootRect =
            reticleRoot.GetComponent<RectTransform>();

        rootRect.anchorMin = Vector2.zero;
        rootRect.anchorMax = Vector2.one;
        rootRect.offsetMin = Vector2.zero;
        rootRect.offsetMax = Vector2.zero;
        rootRect.pivot = new Vector2(0.5f, 0.5f);

        GameObject circle = new GameObject(
            "ReticleCenter",
            typeof(RectTransform),
            typeof(CanvasRenderer)
        );

        circle.transform.SetParent(reticleRoot.transform, false);

        screenCircle = circle.GetComponent<RectTransform>();
        screenCircle.anchorMin = new Vector2(0.5f, 0.5f);
        screenCircle.anchorMax = new Vector2(0.5f, 0.5f);
        screenCircle.pivot = new Vector2(0.5f, 0.5f);
        screenCircle.sizeDelta = new Vector2(8f, 8f);

        HUDCircleGraphic circleGraphic =
            circle.AddComponent<HUDCircleGraphic>();

        circleGraphic.color = Color.white;

        leftBracket = CreateScreenBracket(
            reticleRoot.transform,
            "LeftScreenBracket",
            false
        );

        rightBracket = CreateScreenBracket(
            reticleRoot.transform,
            "RightScreenBracket",
            true
        );

        leftBracketBasePosition =
            new Vector2(-bracketSpacing * 0.5f, 0f);

        rightBracketBasePosition =
            new Vector2(bracketSpacing * 0.5f, 0f);

        leftBracket.anchoredPosition = leftBracketBasePosition;
        rightBracket.anchoredPosition = rightBracketBasePosition;

        leftBracketCanvasGroup =
            leftBracket.gameObject.AddComponent<CanvasGroup>();

        rightBracketCanvasGroup =
            rightBracket.gameObject.AddComponent<CanvasGroup>();

        leftBracketCanvasGroup.alpha = 1f;
        rightBracketCanvasGroup.alpha = 1f;

        GameObject diamond = new GameObject(
            "WorldCenterDiamond",
            typeof(RectTransform),
            typeof(CanvasRenderer)
        );

        diamond.transform.SetParent(reticleRoot.transform, false);

        centerDiamond = diamond.GetComponent<RectTransform>();
        centerDiamond.anchorMin = new Vector2(0.5f, 0.5f);
        centerDiamond.anchorMax = new Vector2(0.5f, 0.5f);
        centerDiamond.pivot = new Vector2(0.5f, 0.5f);
        centerDiamond.anchoredPosition = Vector2.zero;
        centerDiamond.sizeDelta = new Vector2(14f, 14f);

        HUDDiamondGraphic diamondGraphic =
            diamond.AddComponent<HUDDiamondGraphic>();

        diamondGraphic.color =
            new Color(0.25f, 0.26f, 0.29f, 1f);

        diamondCanvasGroup =
            diamond.gameObject.AddComponent<CanvasGroup>();

        diamondCanvasGroup.alpha = 1f;

        GameObject arrow = new GameObject(
            "ReticleArrow",
            typeof(RectTransform),
            typeof(CanvasRenderer)
        );

        arrow.transform.SetParent(reticleRoot.transform, false);

        reticleArrow = arrow.GetComponent<RectTransform>();
        reticleArrow.anchorMin = new Vector2(0.5f, 0.5f);
        reticleArrow.anchorMax = new Vector2(0.5f, 0.5f);
        reticleArrow.pivot = new Vector2(0.5f, 0.5f);
        reticleArrow.sizeDelta = new Vector2(ArrowWidth, ArrowHeight);

        reticleArrowCanvasGroup = arrow.AddComponent<CanvasGroup>();
        reticleArrowCanvasGroup.alpha = 0f;

        HUDChevronGraphic arrowGraphic =
            arrow.AddComponent<HUDChevronGraphic>();

        arrowGraphic.color = Color.white;

        arrowAlpha = 0f;
        arrowIdleTimer = 0f;
        mouseDirection = Vector2.zero;

        arrowCurrentAngle = 0f;
        arrowTargetAngle = 0f;
        arrowAngleVelocity = 0f;

        reticleRoot.SetActive(false);
    }

    private RectTransform CreateScreenBracket(
        Transform parent,
        string objectName,
        bool rightSide)
    {
        GameObject bracket = new GameObject(
            objectName,
            typeof(RectTransform),
            typeof(CanvasRenderer)
        );

        bracket.transform.SetParent(parent, false);

        RectTransform rect = bracket.GetComponent<RectTransform>();

        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = new Vector2(bracketWidth, bracketHeight);

        HUDBracketGraphic graphic =
            bracket.AddComponent<HUDBracketGraphic>();

        graphic.rightSide = rightSide;
        graphic.fillAmount = 0f;
        graphic.backgroundColor = heatBackground;
        graphic.fillColor = heatGreen;
        graphic.color = heatBackground;

        if (rightSide)
            rightBracketGraphic = graphic;
        else
            leftBracketGraphic = graphic;

        return rect;
    }

    // ==================================================
    // INPUT
    // ==================================================

    private bool IsAltPressed()
    {
        return Keyboard.current != null &&
            (
                Keyboard.current.leftAltKey.isPressed ||
                Keyboard.current.rightAltKey.isPressed
            );
    }

    private Camera GetActiveCamera()
    {
        if (thirdPersonCamera == null)
            return Camera.main;

        Camera activeCamera = thirdPersonCamera.GetActiveCamera();

        return activeCamera != null ? activeCamera : Camera.main;
    }

    private Quaternion GetCameraRotationRelativeToShip(Camera activeCamera)
    {
        if (activeCamera == null)
            return Quaternion.identity;

        Transform reference = GetDirectionTransform();

        return Quaternion.Inverse(reference.rotation) *
               activeCamera.transform.rotation;
    }

    // ==================================================
    // BLASTER AIM FROM DIAMOND
    // ==================================================

    public bool TryGetAltAimRay(out Ray aimRay)
    {
        aimRay = default;

        if (!IsAltPressed() || !altAimReady)
            return false;

        if (thirdPersonCamera == null ||
            !thirdPersonCamera.IsThirdPerson() ||
            reticleRoot == null ||
            !reticleRoot.activeInHierarchy ||
            centerDiamond == null ||
            !centerDiamond.gameObject.activeInHierarchy ||
            diamondCanvasGroup == null)
            return false;

        if (diamondCanvasGroup.alpha <= 0.05f)
            return false;

        Camera activeCamera = thirdPersonCamera.GetActiveCamera();

        if (activeCamera == null)
            return false;

        Vector2 screenPosition = new Vector2(
            Screen.width * 0.5f + centerDiamond.anchoredPosition.x,
            Screen.height * 0.5f + centerDiamond.anchoredPosition.y
        );

        aimRay = activeCamera.ScreenPointToRay(screenPosition);
        return true;
    }

    public bool TryGetFirstPersonAimRay(out Ray aimRay)
    {
        aimRay = default;

        if (!ShipCockpit.PlayerIsInShip)
            return false;

        if (thirdPersonCamera == null ||
            thirdPersonCamera.IsThirdPerson())
            return false;

        Camera activeCamera = GetActiveCamera();

        if (activeCamera == null)
            return false;

        aimRay = activeCamera.ViewportPointToRay(
            new Vector3(0.5f, 0.5f, 0f)
        );

        return true;
    }

    // ==================================================
    // CAMERA-BASED RETICLE OFFSET
    // ==================================================

    private Vector2 GetCameraRotationScreenOffset()
    {
        Camera activeCamera = GetActiveCamera();

        if (activeCamera == null)
            return Vector2.zero;

        Transform directionTransform = GetDirectionTransform();

        Vector3 worldDirection = directionTransform.forward;

        Vector3 cameraDirection =
            activeCamera.transform.InverseTransformDirection(
                worldDirection
            );

        float focalPixels =
            Screen.height /
            (2f * Mathf.Tan(
                activeCamera.fieldOfView * 0.5f * Mathf.Deg2Rad
            ));

        float x;
        float y;

        if (cameraDirection.z > 0.015f)
        {
            x = (cameraDirection.x / cameraDirection.z) * focalPixels;
            y = (cameraDirection.y / cameraDirection.z) * focalPixels;
        }
        else
        {
            Vector2 direction = new Vector2(
                -cameraDirection.x,
                -cameraDirection.y
            );

            if (direction.sqrMagnitude < 0.0001f)
                direction = Vector2.down;

            direction.Normalize();

            float outsideDistance =
                Mathf.Max(Screen.width, Screen.height) * 3f;

            x = direction.x * outsideDistance;
            y = direction.y * outsideDistance;
        }

        return new Vector2(x, y) * altBracketSensitivity;
    }

    private float GetScreenFade(
        Vector2 screenPosition,
        Vector2 elementSize)
    {
        float halfWidth = elementSize.x * 0.5f;
        float halfHeight = elementSize.y * 0.5f;

        float leftOverflow =
            Mathf.Max(0f, -(screenPosition.x - halfWidth));

        float rightOverflow =
            Mathf.Max(0f, screenPosition.x + halfWidth - Screen.width);

        float bottomOverflow =
            Mathf.Max(0f, -(screenPosition.y - halfHeight));

        float topOverflow =
            Mathf.Max(0f, screenPosition.y + halfHeight - Screen.height);

        float overflow = Mathf.Max(
            Mathf.Max(leftOverflow, rightOverflow),
            Mathf.Max(bottomOverflow, topOverflow)
        );

        return 1f - Mathf.Clamp01(
            overflow / Mathf.Max(1f, altScreenFadeDistance)
        );
    }

    private void SetIndicatorAlpha(
        CanvasGroup group,
        float targetAlpha,
        float deltaTime)
    {
        if (group == null)
            return;

        group.alpha = Mathf.MoveTowards(
            group.alpha,
            Mathf.Clamp01(targetAlpha),
            altFadeSpeed * deltaTime
        );
    }

    // ==================================================
    // FIRST PERSON RETICLE
    // ==================================================

    private void UpdateFirstPersonReticle()
    {
        if (screenCircle != null)
            screenCircle.gameObject.SetActive(false);

        if (leftBracket != null)
            leftBracket.gameObject.SetActive(false);

        if (rightBracket != null)
            rightBracket.gameObject.SetActive(false);

        if (reticleArrow != null)
            reticleArrow.gameObject.SetActive(false);

        if (centerDiamond != null)
        {
            centerDiamond.gameObject.SetActive(true);
            centerDiamond.localScale = Vector3.one;
            UpdateFirstPersonReticlePosition();
        }

        if (reticleArrowCanvasGroup != null)
            reticleArrowCanvasGroup.alpha = 0f;

        wasAltPressed = false;
        altAimReady = false;
        altCamera = null;
        altHorizontalDirection = 0f;

        currentBracketOffset = Vector2.zero;
        bracketTargetOffset = Vector2.zero;
        bracketOffsetVelocity = Vector2.zero;

        mouseDirection = Vector2.zero;
        arrowAlpha = 0f;
        arrowIdleTimer = 0f;
    }

    private void UpdateFirstPersonReticlePosition()
    {
        if (centerDiamond == null || reticleRoot == null)
            return;

        Camera activeCamera = GetActiveCamera();
        bool positionedOnReticle = false;

        if (reticleObject != null && activeCamera != null)
        {
            Vector3 screenPosition =
                activeCamera.WorldToScreenPoint(reticleObject.position);

            if (screenPosition.z > 0f)
            {
                RectTransform reticleRootRect =
                    reticleRoot.GetComponent<RectTransform>();

                if (reticleRootRect != null &&
                    RectTransformUtility.ScreenPointToLocalPointInRectangle(
                        reticleRootRect,
                        new Vector2(screenPosition.x, screenPosition.y),
                        null,
                        out Vector2 localPosition))
                {
                    centerDiamond.anchoredPosition = localPosition;
                    positionedOnReticle = true;
                }
            }
        }

        if (!positionedOnReticle &&
            (reticleObject == null || activeCamera == null))
        {
            centerDiamond.anchoredPosition = Vector2.zero;
        }

        if (diamondCanvasGroup != null)
        {
            diamondCanvasGroup.alpha =
                positionedOnReticle ||
                reticleObject == null ||
                activeCamera == null
                    ? 1f
                    : 0f;
        }
    }

    private void EnableThirdPersonReticleElements()
    {
        if (screenCircle != null)
            screenCircle.gameObject.SetActive(true);

        if (leftBracket != null)
            leftBracket.gameObject.SetActive(true);

        if (rightBracket != null)
            rightBracket.gameObject.SetActive(true);

        if (centerDiamond != null)
            centerDiamond.gameObject.SetActive(true);

        if (reticleArrow != null)
            reticleArrow.gameObject.SetActive(true);
    }

    // ==================================================
    // MOUSE FOLLOW
    // ==================================================

    private void UpdateMouseFollow(bool altPressed)
    {
        float dt = Time.unscaledDeltaTime;

        if (IsSpacePressed())
        {
            bracketTargetOffset = Vector2.zero;

            currentBracketOffset = Vector2.Lerp(
                currentBracketOffset,
                Vector2.zero,
                1f - Mathf.Exp(-spaceCenterReturnSpeed * dt)
            );

            if (currentBracketOffset.sqrMagnitude < 0.01f)
                currentBracketOffset = Vector2.zero;

            bracketOffsetVelocity = Vector2.zero;

            if (leftBracket != null)
            {
                leftBracket.gameObject.SetActive(true);
                leftBracket.localScale = Vector3.one;
                leftBracket.anchoredPosition =
                    leftBracketBasePosition + currentBracketOffset;

                SetIndicatorAlpha(leftBracketCanvasGroup, 1f, dt);
            }

            if (rightBracket != null)
            {
                rightBracket.gameObject.SetActive(true);
                rightBracket.localScale = Vector3.one;
                rightBracket.anchoredPosition =
                    rightBracketBasePosition + currentBracketOffset;

                SetIndicatorAlpha(rightBracketCanvasGroup, 1f, dt);
            }

            if (centerDiamond != null)
            {
                centerDiamond.gameObject.SetActive(true);
                centerDiamond.localScale = Vector3.one;
                centerDiamond.anchoredPosition = currentBracketOffset;

                SetIndicatorAlpha(diamondCanvasGroup, 1f, dt);
            }

            if (screenCircle != null)
                screenCircle.anchoredPosition = Vector2.zero;

            if (reticleArrow != null)
            {
                reticleArrow.anchoredPosition = Vector2.zero;
                reticleArrow.localRotation = Quaternion.identity;
            }

            if (reticleArrowCanvasGroup != null)
                reticleArrowCanvasGroup.alpha = 0f;

            return;
        }

        if (altPressed)
        {
            Camera activeCamera = GetActiveCamera();

            if (activeCamera == null)
                return;

            bracketTargetOffset = Vector2.zero;
            bracketOffsetVelocity = Vector2.zero;

            Vector2 offset = GetCameraRotationScreenOffset();

            currentBracketOffset = offset;

            Vector2 screenCenter = new Vector2(
                Screen.width * 0.5f,
                Screen.height * 0.5f
            );

            if (leftBracket != null)
            {
                leftBracket.localScale = Vector3.one;
                leftBracket.anchoredPosition =
                    leftBracketBasePosition + offset;

                float alpha = GetScreenFade(
                    screenCenter + leftBracket.anchoredPosition,
                    leftBracket.sizeDelta
                );

                SetIndicatorAlpha(leftBracketCanvasGroup, alpha, dt);
            }

            if (rightBracket != null)
            {
                rightBracket.localScale = Vector3.one;
                rightBracket.anchoredPosition =
                    rightBracketBasePosition + offset;

                float alpha = GetScreenFade(
                    screenCenter + rightBracket.anchoredPosition,
                    rightBracket.sizeDelta
                );

                SetIndicatorAlpha(rightBracketCanvasGroup, alpha, dt);
            }

            if (centerDiamond != null)
            {
                centerDiamond.localScale = Vector3.one;
                centerDiamond.anchoredPosition = offset;

                float alpha = GetScreenFade(
                    screenCenter + centerDiamond.anchoredPosition,
                    centerDiamond.sizeDelta
                );

                SetIndicatorAlpha(diamondCanvasGroup, alpha, dt);
            }

            if (screenCircle != null)
                screenCircle.anchoredPosition = Vector2.zero;

            return;
        }

        Vector2 movement = Vector2.zero;

        if (Mouse.current != null)
        {
            Vector2 mouseDelta = Mouse.current.delta.ReadValue();

            if (mouseDelta.sqrMagnitude > 0.001f)
            {
                movement = mouseDelta * mouseMovementSensitivity;
                bracketTargetOffset += movement;
            }
        }

        bracketTargetOffset = Vector2.ClampMagnitude(
            bracketTargetOffset,
            bracketScreenRadius
        );

        if (movement.sqrMagnitude < 0.001f)
        {
            bracketTargetOffset = Vector2.MoveTowards(
                bracketTargetOffset,
                Vector2.zero,
                bracketReturnSpeed * 100f * dt
            );
        }

        currentBracketOffset = Vector2.SmoothDamp(
            currentBracketOffset,
            bracketTargetOffset,
            ref bracketOffsetVelocity,
            Mathf.Max(0.001f, bracketSmoothTime),
            Mathf.Infinity,
            dt
        );

        if (leftBracket != null)
        {
            leftBracket.gameObject.SetActive(true);
            leftBracket.localScale = Vector3.one;
            leftBracket.anchoredPosition =
                leftBracketBasePosition + currentBracketOffset;

            SetIndicatorAlpha(leftBracketCanvasGroup, 1f, dt);
        }

        if (rightBracket != null)
        {
            rightBracket.gameObject.SetActive(true);
            rightBracket.localScale = Vector3.one;
            rightBracket.anchoredPosition =
                rightBracketBasePosition + currentBracketOffset;

            SetIndicatorAlpha(rightBracketCanvasGroup, 1f, dt);
        }

        if (centerDiamond != null)
        {
            centerDiamond.gameObject.SetActive(true);
            centerDiamond.localScale = Vector3.one;
            centerDiamond.anchoredPosition = Vector2.zero;

            SetIndicatorAlpha(diamondCanvasGroup, 1f, dt);
        }

        if (screenCircle != null)
            screenCircle.anchoredPosition = currentBracketOffset;
    }

    // ==================================================
    // WARP RETICLE RETURN
    // ==================================================

    private void UpdateWarpReticleReturn()
    {
        float dt = Time.unscaledDeltaTime;

        bracketTargetOffset = Vector2.zero;

        currentBracketOffset = Vector2.Lerp(
            currentBracketOffset,
            Vector2.zero,
            1f - Mathf.Exp(-spaceCenterReturnSpeed * dt)
        );

        if (currentBracketOffset.sqrMagnitude < 0.01f)
            currentBracketOffset = Vector2.zero;

        bracketOffsetVelocity = Vector2.zero;

        if (leftBracket != null)
        {
            leftBracket.gameObject.SetActive(true);
            leftBracket.localScale = Vector3.one;

            leftBracket.anchoredPosition =
                leftBracketBasePosition + currentBracketOffset;

            SetIndicatorAlpha(leftBracketCanvasGroup, 1f, dt);
        }

        if (rightBracket != null)
        {
            rightBracket.gameObject.SetActive(true);
            rightBracket.localScale = Vector3.one;

            rightBracket.anchoredPosition =
                rightBracketBasePosition + currentBracketOffset;

            SetIndicatorAlpha(rightBracketCanvasGroup, 1f, dt);
        }

        if (centerDiamond != null)
        {
            centerDiamond.gameObject.SetActive(true);
            centerDiamond.localScale = Vector3.one;
            centerDiamond.anchoredPosition = currentBracketOffset;

            SetIndicatorAlpha(diamondCanvasGroup, 1f, dt);
        }

        if (screenCircle != null)
            screenCircle.anchoredPosition = Vector2.zero;

        if (reticleArrow != null)
        {
            reticleArrow.anchoredPosition = Vector2.zero;
            reticleArrow.localRotation = Quaternion.identity;
        }

        if (reticleArrowCanvasGroup != null)
            reticleArrowCanvasGroup.alpha = 0f;

        arrowAlpha = 0f;
        arrowIdleTimer = 0f;
        mouseDirection = Vector2.zero;
        altAimReady = false;
    }

    // ==================================================
    // THIRD PERSON RETICLE UPDATE
    // ==================================================

    private void UpdateThirdPersonReticle()
    {
        if (reticleRoot == null)
            return;

        bool playerInShip = ShipCockpit.PlayerIsInShip;

        bool isThirdPerson =
            thirdPersonCamera != null &&
            thirdPersonCamera.IsThirdPerson();

        bool showReticle = playerInShip;

        if (reticleRoot.activeSelf != showReticle)
            reticleRoot.SetActive(showReticle);

        if (!showReticle)
        {
            ResetReticle();
            return;
        }

        if (!isThirdPerson)
        {
            UpdateFirstPersonReticle();
            return;
        }

        EnableThirdPersonReticleElements();

        bool altPressed = IsAltPressed();
        bool spacePressed = IsSpacePressed();

        if (altPressed && !wasAltPressed)
        {
            altAimReady = false;

            altCamera = GetActiveCamera();

            if (altCamera != null)
            {
                altStartCameraLocalRotation =
                    GetCameraRotationRelativeToShip(altCamera);
            }

            bracketTargetOffset = Vector2.zero;
            currentBracketOffset = Vector2.zero;
            bracketOffsetVelocity = Vector2.zero;
            altHorizontalDirection = 0f;

            if (centerDiamond != null)
            {
                centerDiamond.anchoredPosition = Vector2.zero;
                centerDiamond.localScale = Vector3.one;
            }

            if (screenCircle != null)
                screenCircle.anchoredPosition = Vector2.zero;

            if (leftBracket != null)
            {
                leftBracket.anchoredPosition = leftBracketBasePosition;
                leftBracket.localScale = Vector3.one;
            }

            if (rightBracket != null)
            {
                rightBracket.anchoredPosition = rightBracketBasePosition;
                rightBracket.localScale = Vector3.one;
            }

            if (leftBracketCanvasGroup != null)
                leftBracketCanvasGroup.alpha = 1f;

            if (rightBracketCanvasGroup != null)
                rightBracketCanvasGroup.alpha = 1f;

            if (diamondCanvasGroup != null)
                diamondCanvasGroup.alpha = 1f;

            mouseDirection = Vector2.zero;
            arrowAlpha = 0f;
            arrowIdleTimer = 0f;
            arrowAngleVelocity = 0f;

            if (reticleArrowCanvasGroup != null)
                reticleArrowCanvasGroup.alpha = 0f;
        }

        if (spacePressed && altPressed)
        {
            Camera activeCamera = GetActiveCamera();

            if (activeCamera != null)
            {
                altStartCameraLocalRotation =
                    GetCameraRotationRelativeToShip(activeCamera);
            }
        }

        if (!altPressed && wasAltPressed)
        {
            altAimReady = false;
            altCamera = null;
            altHorizontalDirection = 0f;

            if (leftBracket != null)
            {
                leftBracket.gameObject.SetActive(true);
                leftBracket.localScale = Vector3.one;
            }

            if (rightBracket != null)
            {
                rightBracket.gameObject.SetActive(true);
                rightBracket.localScale = Vector3.one;
            }

            if (centerDiamond != null)
            {
                centerDiamond.gameObject.SetActive(true);
                centerDiamond.localScale = Vector3.one;
            }
        }

        wasAltPressed = altPressed;

        bool isWarping =
            shipWarpSystem != null &&
            shipWarpSystem.IsWarping;

        // Во время варпа без Alt возвращаем HUD в центр.
        // Движение мыши не влияет на положение интерфейса.
        if (isWarping && !altPressed)
        {
            UpdateWarpReticleReturn();
            return;
        }

        // При зажатом Alt обновляем HUD по повороту камеры,
        // в том числе во время варпа.
        UpdateMouseFollow(altPressed);

        // Во время варпа скрываем стрелку мыши,
        // но оставляем работу Alt-прицела.
        if (isWarping)
        {
            altAimReady = altPressed && !spacePressed;

            arrowAlpha = 0f;
            arrowIdleTimer = 0f;
            mouseDirection = Vector2.zero;
            arrowAngleVelocity = 0f;

            if (reticleArrowCanvasGroup != null)
                reticleArrowCanvasGroup.alpha = 0f;

            return;
        }

        if (altPressed && !spacePressed)
            altAimReady = true;

        if (spacePressed)
        {
            altAimReady = false;
            arrowAlpha = 0f;
            arrowIdleTimer = 0f;
            mouseDirection = Vector2.zero;
            arrowAngleVelocity = 0f;

            if (reticleArrowCanvasGroup != null)
                reticleArrowCanvasGroup.alpha = 0f;

            return;
        }

        if (altPressed)
        {
            arrowAlpha = 0f;
            arrowIdleTimer = 0f;
            mouseDirection = Vector2.zero;
            arrowAngleVelocity = 0f;

            if (reticleArrowCanvasGroup != null)
                reticleArrowCanvasGroup.alpha = 0f;

            return;
        }

        float deltaTime = Time.unscaledDeltaTime;
        bool mouseMoved = false;

        if (Mouse.current != null)
        {
            Vector2 mouseDelta = Mouse.current.delta.ReadValue();

            if (mouseDelta.sqrMagnitude >
                MouseMovementThreshold * MouseMovementThreshold)
            {
                mouseMoved = true;
                mouseDirection = mouseDelta.normalized;

                arrowTargetAngle = Mathf.Atan2(
                    mouseDirection.y,
                    mouseDirection.x
                ) * Mathf.Rad2Deg + 180f;

                arrowIdleTimer = 0f;
            }
        }

        if (mouseMoved)
        {
            arrowAlpha = Mathf.MoveTowards(
                arrowAlpha,
                1f,
                deltaTime / ArrowFadeInDuration
            );
        }
        else
        {
            arrowIdleTimer += deltaTime;

            if (arrowIdleTimer >= ArrowFadeDelay)
            {
                arrowAlpha = Mathf.MoveTowards(
                    arrowAlpha,
                    0f,
                    deltaTime / ArrowFadeDuration
                );
            }
        }

        if (reticleArrowCanvasGroup != null)
            reticleArrowCanvasGroup.alpha = arrowAlpha;

        if (mouseDirection.sqrMagnitude > 0.001f)
        {
            arrowCurrentAngle = Mathf.SmoothDampAngle(
                arrowCurrentAngle,
                arrowTargetAngle,
                ref arrowAngleVelocity,
                ArrowRotationSmoothTime,
                Mathf.Infinity,
                deltaTime
            );

            Vector2 smoothDirection = new Vector2(
                Mathf.Cos((arrowCurrentAngle - 180f) * Mathf.Deg2Rad),
                Mathf.Sin((arrowCurrentAngle - 180f) * Mathf.Deg2Rad)
            );

            reticleArrow.anchoredPosition =
                (screenCircle != null
                    ? screenCircle.anchoredPosition
                    : Vector2.zero)
                + smoothDirection * ReticleRadius;

            reticleArrow.localRotation =
                Quaternion.Euler(0f, 0f, arrowCurrentAngle);
        }
    }

    // ==================================================
    // RESET RETICLE
    // ==================================================

    private void ResetReticle()
    {
        mouseDirection = Vector2.zero;
        arrowIdleTimer = 0f;
        arrowAlpha = 0f;

        arrowCurrentAngle = 0f;
        arrowTargetAngle = 0f;
        arrowAngleVelocity = 0f;

        currentBracketOffset = Vector2.zero;
        bracketTargetOffset = Vector2.zero;
        bracketOffsetVelocity = Vector2.zero;

        altCamera = null;
        wasAltPressed = false;
        altAimReady = false;
        altHorizontalDirection = 0f;

        if (leftBracket != null)
        {
            leftBracket.anchoredPosition = leftBracketBasePosition;
            leftBracket.localScale = Vector3.one;
            leftBracket.gameObject.SetActive(true);
        }

        if (rightBracket != null)
        {
            rightBracket.anchoredPosition = rightBracketBasePosition;
            rightBracket.localScale = Vector3.one;
            rightBracket.gameObject.SetActive(true);
        }

        if (screenCircle != null)
        {
            screenCircle.anchoredPosition = Vector2.zero;
            screenCircle.gameObject.SetActive(true);
        }

        if (centerDiamond != null)
        {
            centerDiamond.anchoredPosition = Vector2.zero;
            centerDiamond.localScale = Vector3.one;
            centerDiamond.gameObject.SetActive(true);
        }

        if (leftBracketCanvasGroup != null)
            leftBracketCanvasGroup.alpha = 1f;

        if (rightBracketCanvasGroup != null)
            rightBracketCanvasGroup.alpha = 1f;

        if (diamondCanvasGroup != null)
            diamondCanvasGroup.alpha = 1f;

        if (reticleArrow != null)
        {
            reticleArrow.anchoredPosition = Vector2.zero;
            reticleArrow.localRotation = Quaternion.identity;
            reticleArrow.gameObject.SetActive(true);
        }

        if (reticleArrowCanvasGroup != null)
            reticleArrowCanvasGroup.alpha = 0f;
    }
}

// ==================================================
// JUMPING TEXT FILL EFFECT
// ==================================================

[RequireComponent(typeof(Text))]
public class JumpingTextFillEffect : BaseMeshEffect
{
    [Range(0f, 1f)]
    [SerializeField] private float progress;

    [SerializeField] private Color unfilledColor =
        new Color(0.35f, 0.35f, 0.35f, 1f);

    [SerializeField] private Color filledColor = Color.white;

    private readonly List<UIVertex> source =
        new List<UIVertex>();

    private readonly List<UIVertex> output =
        new List<UIVertex>();

    private readonly List<UIVertex> polygon =
        new List<UIVertex>(4);

    private readonly List<UIVertex> clipped =
        new List<UIVertex>(6);

    public void SetProgress(float value)
    {
        progress = Mathf.Clamp01(value);

        if (graphic != null)
            graphic.SetVerticesDirty();
    }

    public void SetColors(Color unfilled, Color filled)
    {
        unfilledColor = unfilled;
        filledColor = filled;

        if (graphic != null)
            graphic.SetVerticesDirty();
    }

    public override void ModifyMesh(VertexHelper vh)
    {
        if (!IsActive() || graphic == null || vh.currentVertCount == 0)
            return;

        source.Clear();
        vh.GetUIVertexStream(source);

        if (source.Count < 3)
            return;

        // Определяем реальные границы геометрии букв.
        float minX = float.MaxValue;
        float maxX = float.MinValue;

        for (int i = 0; i < source.Count; i++)
        {
            float x = source[i].position.x;

            minX = Mathf.Min(minX, x);
            maxX = Mathf.Max(maxX, x);
        }

        if (maxX - minX < 0.001f)
            return;

        // Граница идёт по реальной ширине текста.
        float boundary = Mathf.Lerp(minX, maxX, progress);

        output.Clear();

        for (int i = 0; i + 2 < source.Count; i += 3)
        {
            polygon.Clear();

            polygon.Add(source[i]);
            polygon.Add(source[i + 1]);
            polygon.Add(source[i + 2]);

            // Левая заполненная часть.
            Clip(polygon, clipped, boundary, true);
            AddPolygon(clipped, filledColor);

            // Правая незаполненная часть.
            Clip(polygon, clipped, boundary, false);
            AddPolygon(clipped, unfilledColor);
        }

        vh.Clear();
        vh.AddUIVertexTriangleStream(output);
    }

    private void Clip(
        List<UIVertex> input,
        List<UIVertex> result,
        float boundary,
        bool keepLeft)
    {
        result.Clear();

        if (input.Count == 0)
            return;

        UIVertex previous = input[input.Count - 1];

        bool previousInside = IsInside(
            previous.position.x,
            boundary,
            keepLeft
        );

        for (int i = 0; i < input.Count; i++)
        {
            UIVertex current = input[i];

            bool currentInside = IsInside(
                current.position.x,
                boundary,
                keepLeft
            );

            if (currentInside)
            {
                if (!previousInside)
                {
                    result.Add(Intersection(
                        previous,
                        current,
                        boundary
                    ));
                }

                result.Add(current);
            }
            else if (previousInside)
            {
                result.Add(Intersection(
                    previous,
                    current,
                    boundary
                ));
            }

            previous = current;
            previousInside = currentInside;
        }
    }

    private bool IsInside(
        float x,
        float boundary,
        bool keepLeft)
    {
        return keepLeft
            ? x <= boundary
            : x >= boundary;
    }

    private UIVertex Intersection(
        UIVertex a,
        UIVertex b,
        float boundary)
    {
        float dx = b.position.x - a.position.x;

        float t = Mathf.Abs(dx) < 0.000001f
            ? 0f
            : Mathf.Clamp01((boundary - a.position.x) / dx);

        UIVertex v = new UIVertex();

        v.position = Vector3.Lerp(a.position, b.position, t);
        v.color = Color.Lerp(a.color, b.color, t);

        v.uv0 = Vector4.Lerp(a.uv0, b.uv0, t);
        v.uv1 = Vector4.Lerp(a.uv1, b.uv1, t);
        v.uv2 = Vector4.Lerp(a.uv2, b.uv2, t);
        v.uv3 = Vector4.Lerp(a.uv3, b.uv3, t);

        v.normal = Vector3.Lerp(a.normal, b.normal, t);
        v.tangent = Vector4.Lerp(a.tangent, b.tangent, t);

        return v;
    }

    private void AddPolygon(
        List<UIVertex> vertices,
        Color tint)
    {
        if (vertices.Count < 3)
            return;

        UIVertex first = Tint(vertices[0], tint);

        for (int i = 1; i < vertices.Count - 1; i++)
        {
            output.Add(first);
            output.Add(Tint(vertices[i], tint));
            output.Add(Tint(vertices[i + 1], tint));
        }
    }

    private UIVertex Tint(UIVertex vertex, Color tint)
    {
        vertex.color = new Color(
            vertex.color.r * tint.r,
            vertex.color.g * tint.g,
            vertex.color.b * tint.b,
            vertex.color.a * tint.a
        );

        return vertex;
    }
}

// ==================================================
// HEXAGON
// ==================================================

public class HUDPolygonGraphic : MaskableGraphic
{
    protected override void OnPopulateMesh(VertexHelper vh)
    {
        vh.Clear();

        Rect rect = GetPixelAdjustedRect();
        Vector2 center = rect.center;

        float halfHeight = rect.height * 0.5f;
        float sideHalf = halfHeight / Mathf.Sqrt(3f);

        Vector2[] points =
        {
            new Vector2(rect.xMin, center.y - sideHalf),
            new Vector2(rect.xMin, center.y + sideHalf),
            new Vector2(center.x, rect.yMax),
            new Vector2(rect.xMax, center.y + sideHalf),
            new Vector2(rect.xMax, center.y - sideHalf),
            new Vector2(center.x, rect.yMin)
        };

        vh.AddVert(center, color, Vector2.zero);

        for (int i = 0; i < points.Length; i++)
            vh.AddVert(points[i], color, Vector2.zero);

        for (int i = 0; i < points.Length; i++)
        {
            int current = i + 1;
            int next = ((i + 1) % points.Length) + 1;
            vh.AddTriangle(0, current, next);
        }
    }
}

// ==================================================
// TRIANGLE
// ==================================================

public class HUDTriangleGraphic : MaskableGraphic
{
    protected override void OnPopulateMesh(VertexHelper vh)
    {
        vh.Clear();

        Rect rect = GetPixelAdjustedRect();

        vh.AddVert(new Vector2(rect.xMin, rect.yMax), color, Vector2.zero);
        vh.AddVert(new Vector2(rect.xMax, rect.yMax), color, Vector2.zero);
        vh.AddVert(new Vector2(rect.center.x, rect.yMin), color, Vector2.zero);

        vh.AddTriangle(0, 1, 2);
    }
}

// ==================================================
// CIRCLE
// ==================================================

public class HUDCircleGraphic : MaskableGraphic
{
    protected override void OnPopulateMesh(VertexHelper vh)
    {
        vh.Clear();

        Rect rect = GetPixelAdjustedRect();
        Vector2 center = rect.center;

        float radius = Mathf.Min(rect.width, rect.height) * 0.5f;
        float thickness = 1.5f;
        int segments = 48;

        for (int i = 0; i <= segments; i++)
        {
            float angle = i * Mathf.PI * 2f / segments;

            Vector2 direction = new Vector2(
                Mathf.Cos(angle),
                Mathf.Sin(angle)
            );

            vh.AddVert(
                center + direction * radius,
                color,
                Vector2.zero
            );

            vh.AddVert(
                center + direction * (radius - thickness),
                color,
                Vector2.zero
            );
        }

        for (int i = 0; i < segments; i++)
        {
            int index = i * 2;

            vh.AddTriangle(index, index + 2, index + 1);
            vh.AddTriangle(index + 1, index + 2, index + 3);
        }
    }
}

// ==================================================
// BRACKET WITH BOTTOM-UP FILL
// ==================================================

public class HUDBracketGraphic : MaskableGraphic
{
    public bool rightSide;

    [Range(0f, 1f)]
    public float fillAmount;

    public Color backgroundColor =
        new Color(0.25f, 0.26f, 0.29f, 1f);

    public Color fillColor = Color.green;

    protected override void OnPopulateMesh(VertexHelper vh)
    {
        vh.Clear();

        Rect rect = GetPixelAdjustedRect();

        float radiusX = rect.width * 0.45f;
        float radiusY = rect.height * 0.48f;
        float thickness = 2.3f;

        float side = rightSide ? 1f : -1f;

        const int segments = 64;

        float fillLimit = Mathf.Lerp(
            rect.yMin,
            rect.yMax,
            Mathf.Clamp01(fillAmount)
        );

        Vector2 previous = Vector2.zero;

        for (int i = 0; i <= segments; i++)
        {
            float angle = Mathf.Lerp(
                -72f,
                72f,
                i / (float)segments
            ) * Mathf.Deg2Rad;

            Vector2 point = new Vector2(
                rect.center.x + side * Mathf.Cos(angle) * radiusX,
                rect.center.y + Mathf.Sin(angle) * radiusY
            );

            if (i > 0)
            {
                AddLine(
                    vh,
                    previous,
                    point,
                    thickness,
                    backgroundColor
                );

                AddFilledLine(
                    vh,
                    previous,
                    point,
                    thickness,
                    fillLimit
                );
            }

            previous = point;
        }
    }

    private void AddFilledLine(
        VertexHelper vh,
        Vector2 start,
        Vector2 end,
        float thickness,
        float fillLimit)
    {
        if (fillAmount <= 0f)
            return;

        if (start.y > fillLimit && end.y > fillLimit)
            return;

        Vector2 clippedStart = start;
        Vector2 clippedEnd = end;

        if (start.y > fillLimit)
        {
            float denominator = end.y - start.y;

            if (Mathf.Abs(denominator) < 0.0001f)
                return;

            float t = (fillLimit - start.y) / denominator;
            clippedStart = Vector2.Lerp(start, end, t);
        }

        if (end.y > fillLimit)
        {
            float denominator = end.y - start.y;

            if (Mathf.Abs(denominator) < 0.0001f)
                return;

            float t = (fillLimit - start.y) / denominator;
            clippedEnd = Vector2.Lerp(start, end, t);
        }

        AddLine(
            vh,
            clippedStart,
            clippedEnd,
            thickness,
            fillColor
        );
    }

    private void AddLine(
        VertexHelper vh,
        Vector2 start,
        Vector2 end,
        float thickness,
        Color lineColor)
    {
        Vector2 direction = (end - start).normalized;

        Vector2 perpendicular =
            new Vector2(-direction.y, direction.x) *
            thickness * 0.5f;

        int index = vh.currentVertCount;

        UIVertex vertex = UIVertex.simpleVert;
        vertex.color = lineColor;

        vertex.position = start - perpendicular;
        vh.AddVert(vertex);

        vertex.position = start + perpendicular;
        vh.AddVert(vertex);

        vertex.position = end + perpendicular;
        vh.AddVert(vertex);

        vertex.position = end - perpendicular;
        vh.AddVert(vertex);

        vh.AddTriangle(index, index + 1, index + 2);
        vh.AddTriangle(index, index + 2, index + 3);
    }
}

// ==================================================
// CHEVRON
// ==================================================

public class HUDChevronGraphic : MaskableGraphic
{
    protected override void OnPopulateMesh(VertexHelper vh)
    {
        vh.Clear();

        Rect rect = GetPixelAdjustedRect();

        Vector2 tip = new Vector2(rect.xMin, rect.center.y);
        Vector2 top = new Vector2(rect.xMax, rect.yMax);
        Vector2 bottom = new Vector2(rect.xMax, rect.yMin);

        AddLine(vh, tip, top, 1.5f);
        AddLine(vh, tip, bottom, 1.5f);
    }

    private void AddLine(
        VertexHelper vh,
        Vector2 start,
        Vector2 end,
        float thickness)
    {
        Vector2 direction = (end - start).normalized;

        Vector2 perpendicular =
            new Vector2(-direction.y, direction.x) *
            thickness * 0.5f;

        int index = vh.currentVertCount;

        UIVertex vertex = UIVertex.simpleVert;
        vertex.color = color;

        vertex.position = start - perpendicular;
        vh.AddVert(vertex);

        vertex.position = start + perpendicular;
        vh.AddVert(vertex);

        vertex.position = end + perpendicular;
        vh.AddVert(vertex);

        vertex.position = end - perpendicular;
        vh.AddVert(vertex);

        vh.AddTriangle(index, index + 1, index + 2);
        vh.AddTriangle(index, index + 2, index + 3);
    }
}

// ==================================================
// DIAMOND
// ==================================================

public class HUDDiamondGraphic : MaskableGraphic
{
    protected override void OnPopulateMesh(VertexHelper vh)
    {
        vh.Clear();

        Rect rect = GetPixelAdjustedRect();

        Vector2 center = rect.center;

        Vector2 top = new Vector2(center.x, rect.yMax);
        Vector2 right = new Vector2(rect.xMax, center.y);
        Vector2 bottom = new Vector2(center.x, rect.yMin);
        Vector2 left = new Vector2(rect.xMin, center.y);

        AddDiamondLine(vh, top, right, 1.2f);
        AddDiamondLine(vh, right, bottom, 1.2f);
        AddDiamondLine(vh, bottom, left, 1.2f);
        AddDiamondLine(vh, left, top, 1.2f);
    }

    private void AddDiamondLine(
        VertexHelper vh,
        Vector2 start,
        Vector2 end,
        float thickness)
    {
        Vector2 direction = (end - start).normalized;

        Vector2 perpendicular =
            new Vector2(-direction.y, direction.x) *
            (thickness * 0.5f);

        int index = vh.currentVertCount;

        UIVertex vertex = UIVertex.simpleVert;
        vertex.color = color;

        vertex.position = start - perpendicular;
        vh.AddVert(vertex);

        vertex.position = start + perpendicular;
        vh.AddVert(vertex);

        vertex.position = end + perpendicular;
        vh.AddVert(vertex);

        vertex.position = end - perpendicular;
        vh.AddVert(vertex);

        vh.AddTriangle(index, index + 1, index + 2);
        vh.AddTriangle(index, index + 2, index + 3);
    }
}