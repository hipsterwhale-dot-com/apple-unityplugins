namespace Apple.GameController.Controller
{
    public enum GCHapticsLocality : int
    {
        /// <summary> The default location of a haptics actuator on a game controller. </summary>
        Default = 0,
        /// <summary> All locations of haptics actuators on a game controller. </summary>
        All = 1,
        
        /// <summary> All handles on a game controller. </summary>
        Handles = 2,
        /// <summary> The left handle on a game controller. </summary>
        LeftHandle = 3,
        /// <summary> The right handle on a game controller. </summary>
        RightHandle = 4,
        
        /// <summary> All triggers on a game controller. </summary>
        Triggers = 5,
        /// <summary> The left trigger on a game controller. </summary>
        LeftTrigger = 6,
        /// <summary> The right trigger on a game controller. </summary>
        RightTrigger = 7,
    }
}
