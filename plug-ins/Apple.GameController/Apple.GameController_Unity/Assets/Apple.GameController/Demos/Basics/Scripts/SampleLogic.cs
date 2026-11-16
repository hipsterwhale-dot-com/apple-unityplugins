using System;
using UnityEngine;
using Apple.CoreHaptics;
using Apple.GameController.Controller;

public class SampleLogic : MonoBehaviour
{
    // Constants
    public const string kNoController = "No controller connected.";

    public static readonly Color kWhite      = new Color(1,1,1);
    public static readonly Color kGray       = new Color(197/255f,197/255f,197/255f);
    public static readonly Color kDarkGray   = new Color(113/255f,113/255f,116/255f);
    public static readonly Color kAlphaScale = new Color(1,1,1,.25f);

    public static readonly Color kRed        = new Color(255/255f,69/255f,58/255f);
    public static readonly Color kGreen      = new Color(50/255f,215/255f,75/255f);
    public static readonly Color kBlue       = new Color(10/255f,132/255f,254/255f);
    public static readonly Color kYellow     = new Color(255/255f,214/255f,15/255f);

    // UI Elements
    public UIText titleText;
    public UIText batteryText;
    public UIText motionText;

    public UISlider leftTrigger;
    public UISlider rightTrigger;
    
    public UIButtonImage leftBumperImage;
    public UIButtonImage rightBumperImage;

    public UIButtonImage buttonAImage;
    public UIButtonImage buttonBImage;
    public UIButtonImage buttonXImage;
    public UIButtonImage buttonYImage;
    
    public UIButton      homeButton;
    public UIButtonImage homeButtonImage;
    public UIButtonImage optionsButtonImage;
    public UIButtonImage menuButtonImage;

    // Position changes based upon connected controller
    public UIButton      leftThumbstickButton;
    public UIIndicator2D leftThumbstickIndicator;
    
    public UIIndicator2D rightThumbstickIndicator;

    // Position changes based upon connected controller
    public UIButton      DPadButton;
    public UIIndicator2D DPadIndicator;

    public GameObject touchpadUI;
    public UITouchpadIndicator touchpadIndicator;
    public UIButtonImage touchpadButtonImage;
    
    [Header("Haptics")]
    public TextAsset ahap0;
    public TextAsset ahap1;
    public TextAsset ahap2;
    public TextAsset ahap3;
    
    [Space]
    public UIText hasHapticsText;
    public GameObject localityTextGroup;
    public UIText localityText_Default;
    public UIText localityText_All;
    public UIText localityText_Handles;
    public UIText localityText_LeftHandle;
    public UIText localityText_RightHandle;
    public UIText localityText_Triggers;
    public UIText localityText_LeftTrigger;
    public UIText localityText_RightTrigger;
    
    // Current controller instance
    GCController _controller;
    GCControllerType _controllerType;

    System.Random _rand;

    private CHHapticEngine _hapticEngine;

    private CHHapticPatternPlayer _hapticPlayer0;
    private CHHapticPatternPlayer _hapticPlayer1;
    private CHHapticPatternPlayer _hapticPlayer2;
    private CHHapticPatternPlayer _hapticPlayer3;

    // Start is called before the first frame update
    void Start()
    {
        _controller = null;
        titleText.SetText(kNoController);
        batteryText.SetText("");
        _rand = new System.Random();

        GCControllerService.Initialize();

        // Grab the first controller found
        var controllers = GCControllerService.GetConnectedControllers();
        foreach (GCController controller in controllers)
        {
            Debug.Log("Found controller: " + controller.Handle.ProductCategory);
            _setController(controller);
            break;
        }

        GCControllerService.ControllerConnected    += _onControllerConnected;
        GCControllerService.ControllerDisconnected += _onControllerDisconnected;
    }

    public void OnApplicationPause(bool pause)
    {
        if (_hapticEngine == null)
            return;

        if (pause)
        {
            _hapticEngine.Stop();
        }
        else
        {
            _hapticEngine.Start();
        }
    }

    private void OnApplicationQuit()
    {
        GCControllerService.ControllerConnected -= _onControllerConnected;
        GCControllerService.ControllerDisconnected -= _onControllerDisconnected;
        GCControllerService.Shutdown();
        _controller = null;
    }

    // --
    private void _setController(GCController c)
    {
        _controller = c;

        _controller.SetLightColor(_rand.Next(20,256)/255f, _rand.Next(20,256)/255f, _rand.Next(20,256)/255f);
        
        titleText.SetText(_controller.Handle.ProductCategory);

        _controllerType = c.Handle.GetControllerType();

        switch (_controllerType)
        {
            case GCControllerType.DualShock:
            case GCControllerType.DualSense:
                touchpadUI.SetActive(true);
                homeButton.SetLocalPosition(0, -205);
                DPadButton.SetLocalPosition(-425, 25);
                leftThumbstickButton.SetLocalPosition(-195, -205);

                buttonAImage.SetTexture(_controller.GetSymbolForInputName(GCControllerInputName.ButtonSouth, GCControllerSymbolScale.Medium, GCControllerRenderingMode.AlwaysTemplate));
                buttonBImage.SetTexture(_controller.GetSymbolForInputName(GCControllerInputName.ButtonEast, GCControllerSymbolScale.Medium, GCControllerRenderingMode.AlwaysTemplate));
                buttonXImage.SetTexture(_controller.GetSymbolForInputName(GCControllerInputName.ButtonWest, GCControllerSymbolScale.Medium, GCControllerRenderingMode.AlwaysTemplate));
                buttonYImage.SetTexture(_controller.GetSymbolForInputName(GCControllerInputName.ButtonNorth, GCControllerSymbolScale.Medium, GCControllerRenderingMode.AlwaysTemplate));
                break;

            case GCControllerType.Unknown:
            case GCControllerType.XboxOne:
            default:
                touchpadUI.SetActive(false);
                homeButton.SetLocalPosition(0, 250);
                DPadButton.SetLocalPosition(-195, -205);
                leftThumbstickButton.SetLocalPosition(-425, 25);

                buttonAImage.SetTexture(_controller.GetSymbolForInputName(GCControllerInputName.ButtonSouth, GCControllerSymbolScale.Medium, GCControllerRenderingMode.AlwaysTemplate));
                buttonBImage.SetTexture(_controller.GetSymbolForInputName(GCControllerInputName.ButtonEast, GCControllerSymbolScale.Medium, GCControllerRenderingMode.AlwaysTemplate));
                buttonXImage.SetTexture(_controller.GetSymbolForInputName(GCControllerInputName.ButtonWest, GCControllerSymbolScale.Medium, GCControllerRenderingMode.AlwaysTemplate));
                buttonYImage.SetTexture(_controller.GetSymbolForInputName(GCControllerInputName.ButtonNorth, GCControllerSymbolScale.Medium, GCControllerRenderingMode.AlwaysTemplate));
                break;
        }

        hasHapticsText.SetText($"Has Haptics: {_controller.Handle.HasHaptics}");
        if (_controller.Handle.HasHaptics)
        {
            localityTextGroup.SetActive(true);
            localityText_Default.SetText($"Default: {_controller.Handle.SupportsHapticsLocality(GCHapticsLocality.Default)}");
            localityText_All.SetText($"All: {_controller.Handle.SupportsHapticsLocality(GCHapticsLocality.All)}");
            localityText_Handles.SetText($"Handles: {_controller.Handle.SupportsHapticsLocality(GCHapticsLocality.Handles)}");
            localityText_LeftHandle.SetText($"Left Handle: {_controller.Handle.SupportsHapticsLocality(GCHapticsLocality.LeftHandle)}");
            localityText_RightHandle.SetText($"Right Handle: {_controller.Handle.SupportsHapticsLocality(GCHapticsLocality.RightHandle)}");
            localityText_Triggers.SetText($"Triggers: {_controller.Handle.SupportsHapticsLocality(GCHapticsLocality.Triggers)}");
            localityText_LeftTrigger.SetText($"Left Trigger: {_controller.Handle.SupportsHapticsLocality(GCHapticsLocality.LeftTrigger)}");
            localityText_RightTrigger.SetText($"Right Trigger: {_controller.Handle.SupportsHapticsLocality(GCHapticsLocality.RightTrigger)}");
            
            try
            {
                _hapticEngine = _controller.CreateHapticsEngine();
                _hapticEngine.Start();

                _hapticPlayer0 = _hapticEngine.MakePlayer(new CHHapticPattern(ahap0));
                _hapticPlayer1 = _hapticEngine.MakePlayer(new CHHapticPattern(ahap1));
                _hapticPlayer2 = _hapticEngine.MakePlayer(new CHHapticPattern(ahap2));
                _hapticPlayer3 = _hapticEngine.MakePlayer(new CHHapticPattern(ahap3));
            }
            catch (Exception ex)
            {
                Debug.LogException(ex);
            }
        }
        else
        {
            localityTextGroup.SetActive(false);
        }
    }

    // --
    private void _onControllerConnected(object sender, ControllerConnectedEventArgs args)
    {
        Debug.Log("Controller Connected: " + args.Controller.Handle.ProductCategory);

        if (_controller == null)
        {
            _setController(args.Controller);
        }
    }

    // --
    private void _onControllerDisconnected(object sender, ControllerConnectedEventArgs args)
    {
        Debug.Log("Controller Disconnected: " + args.Controller.Handle.ProductCategory);

        if (_controller == args.Controller)
        {
            _controller = null;
            titleText.SetText(kNoController);
            batteryText.SetText("");
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (_controller != null)
        {
            _controller.Poll();

            //
            var value = _controller.GetInputValue(GCControllerInputName.ShoulderLeftBack);
            leftTrigger.SetValue(value);

            //
            value = _controller.GetInputValue(GCControllerInputName.ShoulderRightBack);
            rightTrigger.SetValue(value);

            //
            if (_controller.GetButton(GCControllerInputName.ShoulderLeftFront))
            {
                leftBumperImage.SetColor(kDarkGray);
            }
            else
            {
                leftBumperImage.SetColor(new Color(0,0,0,0));
            }

            //
            if (_controller.GetButton(GCControllerInputName.ShoulderRightFront))
            {
                rightBumperImage.SetColor(kDarkGray);
            }
            else
            {
                rightBumperImage.SetColor(new Color(0,0,0,0));
            }

            //
            if (_controller.GetButton(GCControllerInputName.ButtonSouth))
            {
                buttonAImage.SetColor(kGreen);
            }
            else
            {
                buttonAImage.SetColor(kGreen * kAlphaScale);
            }

            //
            if (_controller.GetButton(GCControllerInputName.ButtonEast))
            {
                buttonBImage.SetColor(kRed);
            }
            else
            {
                buttonBImage.SetColor(kRed * kAlphaScale);
            }

            //
            if (_controller.GetButton(GCControllerInputName.ButtonWest))
            {
                buttonXImage.SetColor(kBlue);
            }
            else
            {
                buttonXImage.SetColor(kBlue * kAlphaScale);
            }

            //
            if (_controller.GetButton(GCControllerInputName.ButtonNorth))
            {
                buttonYImage.SetColor(kYellow);
            }
            else
            {
                buttonYImage.SetColor(kYellow * kAlphaScale);
            }

            //
            if (_controller.GetButton(GCControllerInputName.ButtonHome))
            {
                homeButtonImage.SetColor(kGray);
            }
            else
            {
                homeButtonImage.SetColor(kGray * kAlphaScale);
            }

            //
            if (_controller.GetButton(GCControllerInputName.ButtonOptions))
            {
                optionsButtonImage.SetColor(kWhite);
            }
            else
            {
                optionsButtonImage.SetColor(kWhite * kAlphaScale);
            }

            //
            if (_controller.GetButton(GCControllerInputName.ButtonMenu))
            {
                menuButtonImage.SetColor(kWhite);
            }
            else
            {
                menuButtonImage.SetColor(kWhite * kAlphaScale);
            }

            //
            float xValue = _controller.GetInputValue(GCControllerInputName.ThumbstickLeftHorizontal);
            float yValue = _controller.GetInputValue(GCControllerInputName.ThumbstickLeftVertical);

            leftThumbstickIndicator.SetLocalPosition(xValue, yValue);

            //
            xValue = _controller.GetInputValue(GCControllerInputName.ThumbstickRightHorizontal);
            yValue = _controller.GetInputValue(GCControllerInputName.ThumbstickRightVertical);

            rightThumbstickIndicator.SetLocalPosition(xValue, yValue);

            //
            DPadIndicator.SetLocalPosition(_controller.InputState.DpadHorizontal, _controller.InputState.DpadVertical);

            //
            if (_controllerType == GCControllerType.DualShock || _controllerType == GCControllerType.DualSense)
            {
                if (_controller.GetButton(GCControllerInputName.TouchpadButton))
                {
                    touchpadButtonImage.SetColor(kDarkGray);
                }
                else
                {
                    touchpadButtonImage.SetColor(new Color(0,0,0,0));
                }

                // input range: [-1, 1]
                float hValue = _controller.GetInputValue(GCControllerInputName.TouchpadPrimaryHorizontal);
                float vValue = _controller.GetInputValue(GCControllerInputName.TouchpadPrimaryVertical);

                touchpadIndicator.SetLocalPosition(0, hValue, vValue);

                hValue = _controller.GetInputValue(GCControllerInputName.TouchpadSecondaryHorizontal);
                vValue = _controller.GetInputValue(GCControllerInputName.TouchpadSecondaryVertical);

                touchpadIndicator.SetLocalPosition(1, hValue, vValue);
            }

            //
            if (_controller.Handle.HasBattery)
            {
                string batteryStatusString = "Battery";
                GCBatteryState batteryState = _controller.GetBatteryState();

                switch (batteryState)
                {
                    case GCBatteryState.Unknown:
                        batteryStatusString += " Unknown";
                        break;

                    case GCBatteryState.Discharging:
                        batteryStatusString += " Discharging";
                        break;

                    case GCBatteryState.Charging:
                        batteryStatusString += " Charging";
                        break;

                    case GCBatteryState.Full:
                        batteryStatusString += " Full";
                        break;

                    default: break;
                }

                uint batteryPercentage = (uint)(_controller.GetBatteryLevel() * 100f);
                batteryStatusString += ": [" + batteryPercentage + "%]";

                batteryText.SetText(batteryStatusString);
            }
            else
            {
                batteryText.SetText("");
            }

            if (_controller.Handle.HasHaptics)
            {
                if (_controller.GetButton(GCControllerInputName.ShoulderLeftFront))
                {
                    _hapticPlayer0.Start();
                }
                if (_controller.GetButton(GCControllerInputName.ShoulderRightFront))
                {
                    _hapticPlayer1.Start();
                }
                if (_controller.GetButton(GCControllerInputName.ThumbstickLeftButton))
                {
                    _hapticPlayer2.Start();
                }
                if (_controller.GetButton(GCControllerInputName.ThumbstickRightButton))
                {
                    _hapticPlayer3.Start();
                }
            }

            if (!_controller.InputState.SensorsActive)
            {
                motionText.SetText("Motion: sensors not active");
            }
            else
            {
                string feedback = "Motion: ";

                if (_controller.InputState.HasAttitude)
                    feedback += $"\nattitude: = {_controller.GetAttitude():f3}";

                if (_controller.InputState.HasRotationRate)
                    feedback += $"\nrotationRate: = {_controller.GetRotationRate():f3}";

                if (_controller.InputState.HasGravityAndUserAcceleration)
                    feedback += $"\ngravity: = {_controller.GetGravity():f3}";

                feedback += $"\nacceleration: = {_controller.GetAcceleration():f3}";

                motionText.SetText(feedback);
            }

            _controller.SetSensorsActive(_controller.GetInputValue(GCControllerInputName.ShoulderLeftBack) > 0.51f);
        }
    }
}
