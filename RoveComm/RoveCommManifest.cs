namespace RoveComm;

public static class RoveCommConsts
{
    public static readonly int RoveCommVersion = 3;
    public static readonly int UDPPort = 11000;
    public static readonly int TCPPort = 12000;
    public static readonly int HeaderSize = 6;
    public static readonly int MaxDataSize = 65535 / 3;
    public static readonly int UpdateRate = 100; // milliseconds
}

public enum RoveCommDataType
{
    INT8_T = 0,
    UINT8_T = 1,
    INT16_T = 2,
    UINT16_T = 3,
    INT32_T = 4,
    UINT32_T = 5,
    FLOAT = 6,
    DOUBLE = 7,
    CHAR = 8,
}

public class RoveCommDeviceDesc
{
    public string Ip { get; init; }

    public RoveCommDeviceDesc(string ip)
    {
        Ip = ip;
    }
}

public class RoveCommBoardDesc
{
    public string IP { get; init; }
    public IReadOnlyDictionary<string, RoveCommPacketDesc> Commands { get; init; }
    public IReadOnlyDictionary<string, RoveCommPacketDesc> Telemetry { get; init; }
    public IReadOnlyDictionary<string, RoveCommPacketDesc> Error { get; init; }

    public RoveCommBoardDesc(string ip,
                             IReadOnlyDictionary<string, RoveCommPacketDesc>? commands = null,
                             IReadOnlyDictionary<string, RoveCommPacketDesc>? telemetry = null,
                             IReadOnlyDictionary<string, RoveCommPacketDesc>? error = null)
    {
        IP = ip;
        Commands = commands ?? new Dictionary<string, RoveCommPacketDesc>();
        Telemetry = telemetry ?? new Dictionary<string, RoveCommPacketDesc>();
        Error = error ?? new Dictionary<string, RoveCommPacketDesc>();
    }
}

public class RoveCommPacketDesc
{
    public int DataID { get; init; }
    public int DataCount { get; init; }
    public RoveCommDataType DataType { get; init; }

    public RoveCommPacketDesc(int dataId, int dataCount, RoveCommDataType dataType)
    {
        DataID = dataId;
        DataCount = dataCount;
        DataType = dataType;
    }
}

public static class RoveCommManifest
{
    public static class SystemPackets
    {
        public static readonly int PING = 1;
        public static readonly int PING_REPLY = 2;
        public static readonly int SUBSCRIBE = 3;
        public static readonly int UNSUBSCRIBE = 4;
        public static readonly int INVALID_VERSION = 5;
        public static readonly int NO_DATA = 6;
    }

    public static readonly IReadOnlyDictionary<string, RoveCommDeviceDesc> Devices = new Dictionary<string, RoveCommDeviceDesc>
    {
        ["BasestationSwitch"] = new RoveCommDeviceDesc("192.168.254.2"),
        ["RoverSwitch"] = new RoveCommDeviceDesc("192.168.254.1"),
        ["Rover900MHzRocket"] = new RoveCommDeviceDesc("10.0.0.3"),
        ["Basestation900MHzRocket"] = new RoveCommDeviceDesc("10.0.0.4"),
        ["Rover5GHzRocket"] = new RoveCommDeviceDesc("10.0.0.19"),
        ["Basestation5GHzRocket"] = new RoveCommDeviceDesc("10.0.0.20"),
        ["Rover2_4GHzRocket"] = new RoveCommDeviceDesc("10.0.0.11"),
        ["Basestation2_4GHzRocket"] = new RoveCommDeviceDesc("10.0.0.12")
    };

    public static readonly IReadOnlyDictionary<string, RoveCommBoardDesc> Boards = new Dictionary<string, RoveCommBoardDesc>
    {
        ["Bridge1"] = new RoveCommBoardDesc
        (
            ip: "192.168.2.111",
            commands: new Dictionary<string, RoveCommPacketDesc>
            {
                // [0: Disabled, 1: Enabled]
                ["WatchdogMode"] = new RoveCommPacketDesc
                (
                    1000,
                    1,
                    RoveCommDataType.UINT8_T
                ),
                // [0: Disabled, 1: Enabled]
                ["DiagnosticsMode"] = new RoveCommPacketDesc
                (
                    1001,
                    1,
                    RoveCommDataType.UINT8_T
                )
            },
            telemetry: new Dictionary<string, RoveCommPacketDesc>
            {
                // [Core, PMS, Drive, Arm, Science] (ping time ms)
                ["NodePing"] = new RoveCommPacketDesc
                (
                    1100,
                    5,
                    RoveCommDataType.UINT8_T
                ),
                // [Total, Core, PMS, Drive, Arm, Science]
                ["DroppedPackets"] = new RoveCommPacketDesc
                (
                    1101,
                    6,
                    RoveCommDataType.UINT16_T
                ),
                // [Bandwidth] (0 - 100) -> (0% - 100%)
                ["CANbusBandwidth"] = new RoveCommPacketDesc
                (
                    1102,
                    1,
                    RoveCommDataType.FLOAT
                ),
                // [Total, Core, PMS, Drive, Arm, Science]
                ["RXCount"] = new RoveCommPacketDesc
                (
                    1103,
                    6,
                    RoveCommDataType.UINT32_T
                ),
                // [Total, Core, PMS, Drive, Arm, Science]
                ["TXCount"] = new RoveCommPacketDesc
                (
                    1104,
                    6,
                    RoveCommDataType.UINT32_T
                )
            },
            error: new Dictionary<string, RoveCommPacketDesc>
            {
                // [ErrorCode] (bitmasked error, LSB -> MSB)
                ["CANbusError"] = new RoveCommPacketDesc
                (
                    1200,
                    1,
                    RoveCommDataType.UINT16_T
                )
            }
        ),
        ["Bridge2"] = new RoveCommBoardDesc
        (
            ip: "192.168.2.112",
            commands: new Dictionary<string, RoveCommPacketDesc>
            {
                // [0: Disabled, 1: Enabled]
                ["WatchdogMode"] = new RoveCommPacketDesc
                (
                    2000,
                    1,
                    RoveCommDataType.UINT8_T
                ),
                // [0: Disabled, 1: Enabled]
                ["DiagnosticsMode"] = new RoveCommPacketDesc
                (
                    2001,
                    1,
                    RoveCommDataType.UINT8_T
                )
            },
            telemetry: new Dictionary<string, RoveCommPacketDesc>
            {
                // [Core, PMS, Drive, Arm, Science] (ping time ms)
                ["NodePing"] = new RoveCommPacketDesc
                (
                    2100,
                    5,
                    RoveCommDataType.UINT16_T
                ),
                // [Total, Core, PMS, Drive, Arm, Science]
                ["DroppedPackets"] = new RoveCommPacketDesc
                (
                    2101,
                    6,
                    RoveCommDataType.UINT32_T
                ),
                // [Bandwidth] (0 - 100) -> (0% - 100%)
                ["CANbusBandwidth"] = new RoveCommPacketDesc
                (
                    2102,
                    1,
                    RoveCommDataType.FLOAT
                ),
                // [Total, Core, PMS, Drive, Arm, Science]
                ["RXCount"] = new RoveCommPacketDesc
                (
                    2103,
                    6,
                    RoveCommDataType.UINT32_T
                ),
                // [Total, Core, PMS, Drive, Arm, Science]
                ["TXCount"] = new RoveCommPacketDesc
                (
                    2104,
                    6,
                    RoveCommDataType.UINT32_T
                )
            },
            error: new Dictionary<string, RoveCommPacketDesc>
            {
                // [ErrorCode] (bitmasked error, LSB -> MSB)
                ["CANbusError"] = new RoveCommPacketDesc
                (
                    2200,
                    1,
                    RoveCommDataType.UINT16_T
                )
            }
        ),
        ["Core"] = new RoveCommBoardDesc
        (
            ip: "192.168.2.110",
            commands: new Dictionary<string, RoveCommPacketDesc>
            {
                // [0: Disabled, 1: Enabled]
                ["WatchdogMode"] = new RoveCommPacketDesc
                (
                    3000,
                    1,
                    RoveCommDataType.UINT8_T
                ),
                // [LeftPan, LeftTilt, RightPan, RightTilt, BackPan, BackTilt] (deg)
                ["GimbalIncrement"] = new RoveCommPacketDesc
                (
                    3001,
                    6,
                    RoveCommDataType.INT8_T
                ),
                // [Speed] (-32768 - 32767) -> (-100% - 100%)
                ["MastSpeed"] = new RoveCommPacketDesc
                (
                    3002,
                    1,
                    RoveCommDataType.INT16_T
                ),
                // [Speed] (-32768 - 32767) -> (-100% - 100%)
                ["WinchSpeed"] = new RoveCommPacketDesc
                (
                    3003,
                    1,
                    RoveCommDataType.INT16_T
                ),
                // [Position] (0 - 255)
                ["GripperServo"] = new RoveCommPacketDesc
                (
                    3004,
                    1,
                    RoveCommDataType.UINT8_T
                ),
                // [Fan1, Fan2, Fan3] (0 - 255)
                ["FanSpeed"] = new RoveCommPacketDesc
                (
                    3005,
                    3,
                    RoveCommDataType.UINT8_T
                ),
                // [State] (Enum DisplayState)
                ["BackDisplayState"] = new RoveCommPacketDesc
                (
                    3006,
                    1,
                    RoveCommDataType.UINT8_T
                ),
                // [R, G, B] (brightness 0 - 255)
                ["BackRGB"] = new RoveCommPacketDesc
                (
                    3007,
                    3,
                    RoveCommDataType.UINT8_T
                ),
                // [Color] (RGBA)
                ["BackImage"] = new RoveCommPacketDesc
                (
                    3008,
                    256,
                    RoveCommDataType.UINT32_T
                ),
                // [Message] (null terminated string)
                ["BackText"] = new RoveCommPacketDesc
                (
                    3009,
                    256,
                    RoveCommDataType.CHAR
                ),
                // [Mode] (Enum InternalLEDMode)
                ["InternalMode"] = new RoveCommPacketDesc
                (
                    3010,
                    1,
                    RoveCommDataType.UINT8_T
                ),
                // [R, G, B] (brightness 0 - 255)
                ["InternalRGB"] = new RoveCommPacketDesc
                (
                    3011,
                    3,
                    RoveCommDataType.UINT8_T
                ),
                // [Color] (RGBA)
                ["InternalImage"] = new RoveCommPacketDesc
                (
                    3012,
                    256,
                    RoveCommDataType.UINT32_T
                )
            },
            telemetry: new Dictionary<string, RoveCommPacketDesc>
            {
                // [FanSpeed1, FanSpeed2, FanSpeed3, InternalTemperature] (rpm, rpm, rpm, C)
                ["Thermal"] = new RoveCommPacketDesc
                (
                    3100,
                    4,
                    RoveCommDataType.FLOAT
                ),
                // [Mast, Winch] (A, A)
                ["ActuationMotorCurrent"] = new RoveCommPacketDesc
                (
                    3101,
                    2,
                    RoveCommDataType.FLOAT
                ),
                // [Mast, Winch] (in, in)
                ["ActuationPosition"] = new RoveCommPacketDesc
                (
                    3102,
                    2,
                    RoveCommDataType.FLOAT
                ),
                // [Mast+, Mast-, Winch+, Winch-] (bitmask triggered, LSB -> MSB)
                ["ActuationLimitSwitch"] = new RoveCommPacketDesc
                (
                    3103,
                    1,
                    RoveCommDataType.UINT8_T
                ),
                // [LeftPan, LeftTilt, RightPan, RightTilt, BackPan, BackTilt] (0 - 360)
                ["GimbalPosition"] = new RoveCommPacketDesc
                (
                    3104,
                    6,
                    RoveCommDataType.UINT16_T
                ),
                // [Mast, Winch] (ping time ms)
                ["SMoCoPing"] = new RoveCommPacketDesc
                (
                    3105,
                    2,
                    RoveCommDataType.UINT16_T
                )
            }
        ),
        ["PMS"] = new RoveCommBoardDesc
        (
            ip: "192.168.2.102",
            commands: new Dictionary<string, RoveCommPacketDesc>
            {
                // Power off all systems except network (PMS will stay on)
                ["EStop"] = new RoveCommPacketDesc
                (
                    4000,
                    0,
                    RoveCommDataType.UINT8_T
                ),
                // Power off all systems including network, cannot recover without physical reboot (PMS will stay on)
                ["Suicide"] = new RoveCommPacketDesc
                (
                    4001,
                    0,
                    RoveCommDataType.UINT8_T
                ),
                // Cycle all systems including network off and back on (PMS will stay on)
                ["Reboot"] = new RoveCommPacketDesc
                (
                    4002,
                    0,
                    RoveCommDataType.UINT8_T
                ),
                // [Core, Networking, Motors, Aux, Cameras] (bitmask enable, LSB -> MSB)
                ["EnableBus"] = new RoveCommPacketDesc
                (
                    4003,
                    1,
                    RoveCommDataType.UINT8_T
                ),
                // [Core, Networking, Motors, Aux, Cameras] (bitmask disable, LSB -> MSB)
                ["DisableBus"] = new RoveCommPacketDesc
                (
                    4004,
                    1,
                    RoveCommDataType.UINT8_T
                ),
                // [Core, Networking, Motors, Aux, Cameras] (bitmask enabled, LSB -> MSB)
                ["SetBus"] = new RoveCommPacketDesc
                (
                    4005,
                    1,
                    RoveCommDataType.UINT8_T
                )
            },
            telemetry: new Dictionary<string, RoveCommPacketDesc>
            {
                // [Pack, Core, Networking, Motors, Aux, Cameras] (A, A, A, A, A, A)
                ["Current"] = new RoveCommPacketDesc
                (
                    4100,
                    6,
                    RoveCommDataType.FLOAT
                ),
                // [Pack, Cell1, Cell2, Cell3, Cell4, Cell5, Cell6] (V, V, V, V, V, V, V)
                ["Voltage"] = new RoveCommPacketDesc
                (
                    4101,
                    7,
                    RoveCommDataType.FLOAT
                ),
                // [Core, Networking, Motors, Aux, Cameras] (bitmask enabled, LSB -> MSB)
                ["BusStatus"] = new RoveCommPacketDesc
                (
                    4102,
                    1,
                    RoveCommDataType.UINT8_T
                )
            },
            error: new Dictionary<string, RoveCommPacketDesc>
            {
                // Higher current draw than the battery can support. Rover will Reboot automatically
                ["PackOvercurrent"] = new RoveCommPacketDesc
                (
                    4200,
                    0,
                    RoveCommDataType.UINT8_T
                ),
                // [Cell1, Cell2, Cell3, Cell4, Cell5, Cell6] (bitmask undervolt, LSB -> MSB) Rover will EStop automatically
                ["CellUndervoltage"] = new RoveCommPacketDesc
                (
                    4201,
                    1,
                    RoveCommDataType.UINT8_T
                ),
                // [Cell1, Cell2, Cell3, Cell4, Cell5, Cell6] (bitmask critical, LSB -> MSB) Rover will Suicide automatically
                ["CellCritical"] = new RoveCommPacketDesc
                (
                    4202,
                    1,
                    RoveCommDataType.UINT8_T
                ),
                // Aux system current draw too high. Rover will disable Aux bus automatically
                ["AuxOvercurrent"] = new RoveCommPacketDesc
                (
                    4203,
                    0,
                    RoveCommDataType.UINT8_T
                )
            }
        ),
        ["Drive"] = new RoveCommBoardDesc
        (
            ip: "192.168.2.104",
            commands: new Dictionary<string, RoveCommPacketDesc>
            {
                // [Timeout] (ms) (0: Disabled)
                ["WatchdogTimeout"] = new RoveCommPacketDesc
                (
                    6000,
                    1,
                    RoveCommDataType.UINT16_T
                ),
                // [VX, VY, VR] (-1 - 1) -> (-100% - 100%) VX+/-: right/left speed, VY+/-: forward/backward speed, VR+/-: CW/CCW speed
                ["SwerveDrive"] = new RoveCommPacketDesc
                (
                    6001,
                    3,
                    RoveCommDataType.FLOAT
                ),
                // [LeftSpeed, RightSpeed] (-1 - 1) -> (-100% - 100%)
                ["TankDrive"] = new RoveCommPacketDesc
                (
                    6002,
                    2,
                    RoveCommDataType.FLOAT
                )
            },
            telemetry: new Dictionary<string, RoveCommPacketDesc>
            {
                // [Lat, Lon, Alt, HorizontalAccuracy, VerticalAccuracy, HeadingAccuracy] (deg, deg, m, m, m, deg)
                ["GPSLatLonAlt"] = new RoveCommPacketDesc
                (
                    6100,
                    6,
                    RoveCommDataType.DOUBLE
                ),
                // [Heading] (0 - 360)
                ["CompassHeading"] = new RoveCommPacketDesc
                (
                    6101,
                    1,
                    RoveCommDataType.FLOAT
                ),
                // [Satellites]
                ["SatelliteCount"] = new RoveCommPacketDesc
                (
                    6102,
                    1,
                    RoveCommDataType.UINT8_T
                ),
                // [FL, FR, BL, BR] (-1 - 1) -> (-100% - 100%)
                ["WheelSpeed"] = new RoveCommPacketDesc
                (
                    6103,
                    4,
                    RoveCommDataType.FLOAT
                ),
                // [FL, FR, BL, BR] (deg, deg, deg, deg)
                ["WheelPosition"] = new RoveCommPacketDesc
                (
                    6104,
                    4,
                    RoveCommDataType.FLOAT
                ),
                // [FL, FR, BL, BR] (deg, deg, deg, deg)
                ["WheelTarget"] = new RoveCommPacketDesc
                (
                    6105,
                    4,
                    RoveCommDataType.FLOAT
                ),
                // [FL, FR, BL, BR] (bitmask depressed, LSB -> MSB)
                ["LimitSwitch"] = new RoveCommPacketDesc
                (
                    6106,
                    1,
                    RoveCommDataType.UINT8_T
                ),
                // [FLW, FLT, FRW, FRT, BLW, BLT, BRW, BRT] (A, A, A, A, A, A, A, A)
                ["MotorCurrent"] = new RoveCommPacketDesc
                (
                    6107,
                    8,
                    RoveCommDataType.FLOAT
                ),
                // [FLW, FLT, FRW, FRT, BLW, BLT, BRW, BRT] (A, A, A, A, A, A, A, A)
                ["VESCCurrent"] = new RoveCommPacketDesc
                (
                    6108,
                    8,
                    RoveCommDataType.FLOAT
                ),
                // [Roll, Pitch] (deg)
                ["IMUData"] = new RoveCommPacketDesc
                (
                    6109,
                    2,
                    RoveCommDataType.FLOAT
                ),
                // [X, Y, Z] (m/s2)
                ["AccelerometerData"] = new RoveCommPacketDesc
                (
                    6110,
                    3,
                    RoveCommDataType.FLOAT
                ),
                // [Speed] (m/s)
                ["GPSVelocity"] = new RoveCommPacketDesc
                (
                    6111,
                    1,
                    RoveCommDataType.FLOAT
                )
            },
            error: new Dictionary<string, RoveCommPacketDesc>
            {
                // 
                ["GPSLockError"] = new RoveCommPacketDesc
                (
                    6200,
                    0,
                    RoveCommDataType.UINT8_T
                ),
                // [MotorID, VESCFaultCode]
                ["VESCFault"] = new RoveCommPacketDesc
                (
                    6201,
                    2,
                    RoveCommDataType.UINT8_T
                )
            }
        ),
        ["SignalStack"] = new RoveCommBoardDesc
        (
            ip: "192.168.100.101",
            commands: new Dictionary<string, RoveCommPacketDesc>
            {
                // [0: Disabled, 1: Enabled]
                ["WatchdogMode"] = new RoveCommPacketDesc
                (
                    7000,
                    1,
                    RoveCommDataType.UINT8_T
                ),
                // [Speed] (-32768 - 32767) -> (-100% - 100%)
                ["StackSpeed"] = new RoveCommPacketDesc
                (
                    7001,
                    1,
                    RoveCommDataType.INT16_T
                ),
                // [Heading] (0 - 360)
                ["StackTargetAngle"] = new RoveCommPacketDesc
                (
                    7002,
                    1,
                    RoveCommDataType.FLOAT
                ),
                // [RoverLat, RoverLon, BasestationLat, BasestationLon] (-90 - 90, -180 - 180, -90 - 90, -180 - 180)
                ["StackGPSTarget"] = new RoveCommPacketDesc
                (
                    7003,
                    4,
                    RoveCommDataType.FLOAT
                )
            },
            telemetry: new Dictionary<string, RoveCommPacketDesc>
            {
                // [Heading] (0 - 360)
                ["CompassHeading"] = new RoveCommPacketDesc
                (
                    7100,
                    1,
                    RoveCommDataType.FLOAT
                )
            }
        ),
        ["Arm"] = new RoveCommBoardDesc
        (
            ip: "192.168.2.107",
            commands: new Dictionary<string, RoveCommPacketDesc>
            {
                // [0: Disabled, 1: Enabled]
                ["WatchdogMode"] = new RoveCommPacketDesc
                (
                    8000,
                    1,
                    RoveCommDataType.UINT8_T
                ),
                // [J1, J2, J3, J4, J5] (-32768 - 32767) -> (-100% - 100%)
                ["JointSpeed"] = new RoveCommPacketDesc
                (
                    8001,
                    5,
                    RoveCommDataType.INT16_T
                ),
                // [Speed] (-32768 - 32767) -> (-100% - 100%)
                ["GripperSpeed"] = new RoveCommPacketDesc
                (
                    8002,
                    1,
                    RoveCommDataType.INT16_T
                ),
                // [J1, J2, J3, J4, J5] (in, deg, deg, deg, deg)
                ["SetJointTarget"] = new RoveCommPacketDesc
                (
                    8003,
                    5,
                    RoveCommDataType.FLOAT
                ),
                // [J1, J2, J3, J4, J5] (in, deg, deg, deg, deg)
                ["JointTargetIncrement"] = new RoveCommPacketDesc
                (
                    8004,
                    5,
                    RoveCommDataType.FLOAT
                ),
                // [X, Y, Z, Pitch, Roll] (in, in, in, deg, deg)
                ["IKPosition"] = new RoveCommPacketDesc
                (
                    8005,
                    5,
                    RoveCommDataType.FLOAT
                ),
                // [X, Y, Z, Pitch, Roll] (in, in, in, deg, deg)
                ["IKPositionIncrement"] = new RoveCommPacketDesc
                (
                    8006,
                    5,
                    RoveCommDataType.FLOAT
                ),
                // [0: Disabled, 1: Enabled]
                ["Laser"] = new RoveCommPacketDesc
                (
                    8007,
                    1,
                    RoveCommDataType.UINT8_T
                ),
                // [Position] (0 - 255)
                ["LinearServo"] = new RoveCommPacketDesc
                (
                    8008,
                    1,
                    RoveCommDataType.UINT8_T
                ),
                // [Position] (0 - 255)
                ["Cache"] = new RoveCommPacketDesc
                (
                    8009,
                    1,
                    RoveCommDataType.UINT8_T
                ),
                // [J1+, J1-, J2+, J2-, J3+, J3-, J4+, J4-] (bitmask override enabled, LSB -> MSB)
                ["LimitSwitchOverride"] = new RoveCommPacketDesc
                (
                    8010,
                    1,
                    RoveCommDataType.UINT8_T
                ),
                // [J1+, J1-, J2+, J2-, J3+, J3-, J4+, J4-] (bitmask override enabled, LSB -> MSB)
                ["SoftLimitOverride"] = new RoveCommPacketDesc
                (
                    8011,
                    1,
                    RoveCommDataType.UINT8_T
                ),
                // [J1, J2, J3, J4, J5] (bitmask override enabled, LSB -> MSB)
                ["ClosedLoopOverride"] = new RoveCommPacketDesc
                (
                    8012,
                    1,
                    RoveCommDataType.UINT8_T
                ),
                // [J1, J5] (bitmask start calibration, LSB -> MSB)
                ["CalibrateJoint"] = new RoveCommPacketDesc
                (
                    8013,
                    1,
                    RoveCommDataType.UINT8_T
                ),
                // [Gimbal1Pan, Gimbal1Tilt, Gimbal2Pan, Gimbal2Tilt] (deg)
                ["GimbalIncrement"] = new RoveCommPacketDesc
                (
                    8014,
                    4,
                    RoveCommDataType.INT8_T
                )
            },
            telemetry: new Dictionary<string, RoveCommPacketDesc>
            {
                // [J1, J2, J3, J4, J5, J4toGround] (in, deg, deg, deg, deg, deg)
                ["JointPosition"] = new RoveCommPacketDesc
                (
                    8100,
                    6,
                    RoveCommDataType.FLOAT
                ),
                // [J1, J2, J3, J4, J5] (in, deg, deg, deg, deg)
                ["JointTarget"] = new RoveCommPacketDesc
                (
                    8101,
                    5,
                    RoveCommDataType.FLOAT
                ),
                // [J1+, J1-, J2+, J2-, J3+, J3-, J4+, J4-] (bitmask depressed, LSB -> MSB)
                ["LimitSwitch"] = new RoveCommPacketDesc
                (
                    8102,
                    1,
                    RoveCommDataType.UINT8_T
                ),
                // [J1+, J1-, J2+, J2-, J3+, J3-, J4+, J4-] (bitmask triggered, LSB -> MSB)
                ["SoftLimit"] = new RoveCommPacketDesc
                (
                    8103,
                    1,
                    RoveCommDataType.UINT8_T
                ),
                // [J1, J2, J3, J4, J5, Gripper] (ping time ms)
                ["SMoCoPing"] = new RoveCommPacketDesc
                (
                    8104,
                    6,
                    RoveCommDataType.UINT16_T
                )
            },
            error: new Dictionary<string, RoveCommPacketDesc>
            {

            }
        ),
        ["Science"] = new RoveCommBoardDesc
        (
            ip: "192.168.2.108",
            commands: new Dictionary<string, RoveCommPacketDesc>
            {
                // [0: Disabled, 1: Enabled]
                ["WatchdogMode"] = new RoveCommPacketDesc
                (
                    9000,
                    1,
                    RoveCommDataType.UINT8_T
                ),
                // [ScienceGantry, AugerGantry] (-32768 - 32767) -> (-100% - 100%)
                ["GantrySpeed"] = new RoveCommPacketDesc
                (
                    9001,
                    2,
                    RoveCommDataType.INT16_T
                ),
                // [ScienceGantry+, ScienceGantry-, AugerGantry+, AugerGantry-] (bitmask override enabled, LSB -> MSB)
                ["LimitSwitchOverride"] = new RoveCommPacketDesc
                (
                    9002,
                    1,
                    RoveCommDataType.UINT8_T
                ),
                // [ScienceGantry, AugerGantry] (bitmask start calibration, LSB -> MSB)
                ["CalibrateGantry"] = new RoveCommPacketDesc
                (
                    9003,
                    1,
                    RoveCommDataType.UINT8_T
                ),
                // [Speed] (-32768 - 32767) -> (-100% - 100%)
                ["SetAugerSpeed"] = new RoveCommPacketDesc
                (
                    9004,
                    1,
                    RoveCommDataType.INT16_T
                ),
                // [State] (Enum AFLEDState)
                ["AutofluorescenceLED"] = new RoveCommPacketDesc
                (
                    9005,
                    1,
                    RoveCommDataType.UINT8_T
                ),
                // [Servo1, Servo2] (0 - 255)
                ["SoilDistributionServoPosition"] = new RoveCommPacketDesc
                (
                    9006,
                    2,
                    RoveCommDataType.UINT8_T
                ),
                // [Servo1, Servo2] (0 - 255)
                ["ChemicalWashServoPosition"] = new RoveCommPacketDesc
                (
                    9007,
                    2,
                    RoveCommDataType.UINT8_T
                ),
                // [Pan, Tilt] (deg)
                ["GimbalIncrement"] = new RoveCommPacketDesc
                (
                    9008,
                    2,
                    RoveCommDataType.INT8_T
                ),
                // [0: None, 1: Amp1, 2: Amp2, 3: Amp3]
                ["UVVisAmplification"] = new RoveCommPacketDesc
                (
                    9009,
                    1,
                    RoveCommDataType.UINT8_T
                ),
                // [0: Disabled, 1: Enabled]
                ["UVVisLEDMode"] = new RoveCommPacketDesc
                (
                    9010,
                    1,
                    RoveCommDataType.UINT8_T
                ),
                // Request UV Vis reading of chemical absorbance
                ["UVVisReadingRequest"] = new RoveCommPacketDesc
                (
                    9011,
                    0,
                    RoveCommDataType.UINT8_T
                )
            },
            telemetry: new Dictionary<string, RoveCommPacketDesc>
            {
                // [ScienceGantry, AugerGantry] (in, in)
                ["Position"] = new RoveCommPacketDesc
                (
                    9100,
                    2,
                    RoveCommDataType.FLOAT
                ),
                // [Speed] (rpm)
                ["AugerSpeed"] = new RoveCommPacketDesc
                (
                    9101,
                    1,
                    RoveCommDataType.FLOAT
                ),
                // [ScienceGantry+, ScienceGantry-, AugerGantry+, AugerGantry-] (bitmask depressed, LSB -> MSB)
                ["LimitSwitch"] = new RoveCommPacketDesc
                (
                    9102,
                    1,
                    RoveCommDataType.UINT8_T
                ),
                // [Temperature, Humidity] (C, relative %)
                ["SensorHubs"] = new RoveCommPacketDesc
                (
                    9103,
                    2,
                    RoveCommDataType.FLOAT
                ),
                // [Absorption] (0 - 65535) -> (0% - 100%)
                ["UVVisReading"] = new RoveCommPacketDesc
                (
                    9104,
                    1,
                    RoveCommDataType.UINT16_T
                ),
                // [Current] (A)
                ["AugerCurrent"] = new RoveCommPacketDesc
                (
                    9105,
                    1,
                    RoveCommDataType.FLOAT
                ),
                // [ScienceGantry, AugerGantry] (ping time ms)
                ["SMoCoPing"] = new RoveCommPacketDesc
                (
                    9106,
                    2,
                    RoveCommDataType.UINT16_T
                )
            }
        ),
        ["Autonomy"] = new RoveCommBoardDesc
        (
            ip: "192.168.3.100",
            commands: new Dictionary<string, RoveCommPacketDesc>
            {
                // Start Autonomy_Software
                ["StartAutonomy"] = new RoveCommPacketDesc
                (
                    11000,
                    1,
                    RoveCommDataType.UINT8_T
                ),
                // Return Autonomy_Software to Idle state
                ["DisableAutonomy"] = new RoveCommPacketDesc
                (
                    11001,
                    1,
                    RoveCommDataType.UINT8_T
                ),
                // [Lat, Lon, AUTONOMYWAYPOINTTYPES]
                ["AddPositionLeg"] = new RoveCommPacketDesc
                (
                    11002,
                    3,
                    RoveCommDataType.DOUBLE
                ),
                // [Lat, Lon, AUTONOMYWAYPOINTTYPES, MarkerRadius (meters)]
                ["AddMarkerLeg"] = new RoveCommPacketDesc
                (
                    11003,
                    4,
                    RoveCommDataType.DOUBLE
                ),
                // [Lat, Lon, AUTONOMYWAYPOINTTYPES, ObjectRadius (meters)]
                ["AddObjectLeg"] = new RoveCommPacketDesc
                (
                    11004,
                    4,
                    RoveCommDataType.DOUBLE
                ),
                // Clear queued positions, markers, and objects waypoints.
                ["ClearWaypoints"] = new RoveCommPacketDesc
                (
                    11005,
                    1,
                    RoveCommDataType.UINT8_T
                ),
                // A multiplier from 0.0 to 1.0 that will scale the max power effort of Autonomy.
                ["SetMaxSpeed"] = new RoveCommPacketDesc
                (
                    11006,
                    1,
                    RoveCommDataType.FLOAT
                ),
                // A multiplier from 0.0 to 1.0 that will filter points from the traversability map. Higher values will result in more conservative pathing.
                ["SetMinTravScore"] = new RoveCommPacketDesc
                (
                    11007,
                    1,
                    RoveCommDataType.FLOAT
                ),
                // A multiplier from 0.0 to 1.0 that will bias the pathing algorithm towards shorter paths (lower values) or safer paths (higher values).
                ["SetBetaBias"] = new RoveCommPacketDesc
                (
                    11008,
                    1,
                    RoveCommDataType.FLOAT
                ),
                // [Enum (AUTONOMYLOG), Enum (AUTONOMYLOG), Enum (AUTONOMYLOG)] {Console, File, RoveComm}
                ["SetLoggingLevels"] = new RoveCommPacketDesc
                (
                    11009,
                    3,
                    RoveCommDataType.UINT8_T
                ),
                // [Lat, Lon, ObstacleRadius (meters)]
                ["AddObstacle"] = new RoveCommPacketDesc
                (
                    11010,
                    3,
                    RoveCommDataType.DOUBLE
                ),
                // Clear queued permanent obstacles.
                ["ClearObstacles"] = new RoveCommPacketDesc
                (
                    11011,
                    1,
                    RoveCommDataType.UINT8_T
                ),
                // [Motor Power] (-1.0 - 1.0)
                ["DriveClawAxis"] = new RoveCommPacketDesc
                (
                    11012,
                    1,
                    RoveCommDataType.FLOAT
                ),
                // [Motor Power] (-1.0 - 1.0)
                ["DriveClawEndEffector"] = new RoveCommPacketDesc
                (
                    11013,
                    1,
                    RoveCommDataType.FLOAT
                ),
                // Boot Autonomy binary
                ["BootAutonomy"] = new RoveCommPacketDesc
                (
                    11014,
                    1,
                    RoveCommDataType.UINT8_T
                )
            },
            telemetry: new Dictionary<string, RoveCommPacketDesc>
            {
                // [State] (AUTONOMYSTATE)
                ["CurrentState"] = new RoveCommPacketDesc
                (
                    11100,
                    1,
                    RoveCommDataType.UINT8_T
                ),
                // [State] (0: Teleop 1: Autonomy 2: Reached Goal)
                ["StateDisplay"] = new RoveCommPacketDesc
                (
                    11101,
                    1,
                    RoveCommDataType.UINT8_T
                ),
                // [Thread, FPS] (AUTONOMYTHREADS, fps)
                ["ThreadFPS"] = new RoveCommPacketDesc
                (
                    11103,
                    2,
                    RoveCommDataType.UINT32_T
                ),
                // [Lat, Lon, Lat, Lon, ...] (deg, deg, deg, deg, ...)
                ["PathWaypoints"] = new RoveCommPacketDesc
                (
                    11104,
                    1000,
                    RoveCommDataType.DOUBLE
                ),
                // [EstimatedTimeToGoal] (s)
                ["TimeRemaining"] = new RoveCommPacketDesc
                (
                    11105,
                    1,
                    RoveCommDataType.DOUBLE
                )
            },
            error: new Dictionary<string, RoveCommPacketDesc>
            {

            }
        ),
        ["Camera1"] = new RoveCommBoardDesc
        (
            ip: "192.168.4.100",
            commands: new Dictionary<string, RoveCommPacketDesc>
            {
                // [Camera, Restart]
                ["TakePicture"] = new RoveCommPacketDesc
                (
                    12000,
                    2,
                    RoveCommDataType.UINT8_T
                ),
                // [Camera, Restart]
                ["ToggleStream"] = new RoveCommPacketDesc
                (
                    12001,
                    2,
                    RoveCommDataType.UINT8_T
                ),
                // [Arguments] (0x1f delimited, 0x00 terminated list with maximum length of 16383 characters for RPi-Camera/config.toml/ffmpeg_arguments, first byte is camera index. See RPI-Camera/config.toml for substitutions)
                ["SetFFMPEGArguments"] = new RoveCommPacketDesc
                (
                    12002,
                    16384,
                    RoveCommDataType.CHAR
                ),
                // [Arguments] (0x1f delimited, 0x00 terminated list with maximum length of 16383 characters for RPi-Camera/config.toml/picture_arguments, first byte is camera index. See RPI-Camera/config.toml for substitutions)
                ["SetPictureArguments"] = new RoveCommPacketDesc
                (
                    12003,
                    16384,
                    RoveCommDataType.CHAR
                ),
                // [Command] (0x1f delimited, 0x00 terminated list of commands, first byte is camera index)
                ["ZMQCommands"] = new RoveCommPacketDesc
                (
                    12004,
                    16384,
                    RoveCommDataType.CHAR
                ),
                // [Command] (0x00 terminated argument passed to v4l2-ctl --set-ctrl, first byte is camera index)
                ["V4L2SetControls"] = new RoveCommPacketDesc
                (
                    12005,
                    16384,
                    RoveCommDataType.CHAR
                )
            },
            telemetry: new Dictionary<string, RoveCommPacketDesc>
            {
                // [Connected, Streaming] (bitmask indexes, bitmask indexes)
                ["AvailableCameras"] = new RoveCommPacketDesc
                (
                    12100,
                    2,
                    RoveCommDataType.UINT8_T
                ),
                // Picture has been taken.
                ["PictureTaken"] = new RoveCommPacketDesc
                (
                    12101,
                    0,
                    RoveCommDataType.UINT8_T
                ),
                // [cpu0, cpu1, cpu2, cpu3, mem, storage, temp] (% usage, % usage, % usage, % usage, % usage, C)
                ["Utilization"] = new RoveCommPacketDesc
                (
                    12102,
                    7,
                    RoveCommDataType.UINT8_T
                )
            },
            error: new Dictionary<string, RoveCommPacketDesc>
            {

            }
        ),
        ["Camera2"] = new RoveCommBoardDesc
        (
            ip: "192.168.4.101",
            commands: new Dictionary<string, RoveCommPacketDesc>
            {
                // [Camera, Restart]
                ["TakePicture"] = new RoveCommPacketDesc
                (
                    13000,
                    2,
                    RoveCommDataType.UINT8_T
                ),
                // [Camera, Restart]
                ["ToggleStream"] = new RoveCommPacketDesc
                (
                    13001,
                    2,
                    RoveCommDataType.UINT8_T
                ),
                // [Arguments] (0x1f delimited, 0x00 terminated list with maximum length of 16383 characters for RPi-Camera/config.toml/ffmpeg_arguments, first byte is camera index. See RPI-Camera/config.toml for substitutions)
                ["SetFFMPEGArguments"] = new RoveCommPacketDesc
                (
                    13002,
                    16384,
                    RoveCommDataType.CHAR
                ),
                // [Arguments] (0x1f delimited, 0x00 terminated list with maximum length of 16383 characters for RPi-Camera/config.toml/picture_arguments, first byte is camera index. See RPI-Camera/config.toml for substitutions)
                ["SetPictureArguments"] = new RoveCommPacketDesc
                (
                    13003,
                    16384,
                    RoveCommDataType.CHAR
                ),
                // [Command] (0x1f delimited, 0x00 terminated list of commands, first byte is camera index)
                ["ZMQCommands"] = new RoveCommPacketDesc
                (
                    13004,
                    16384,
                    RoveCommDataType.CHAR
                ),
                // [Command] (0x00 terminated argument passed to v4l2-ctl --set-ctrl, first byte is camera index)
                ["V4L2SetControls"] = new RoveCommPacketDesc
                (
                    13005,
                    16384,
                    RoveCommDataType.CHAR
                )
            },
            telemetry: new Dictionary<string, RoveCommPacketDesc>
            {
                // [Connected, Streaming] (bitmask indexes, bitmask indexes)
                ["AvailableCameras"] = new RoveCommPacketDesc
                (
                    13100,
                    2,
                    RoveCommDataType.UINT8_T
                ),
                // Picture has been taken.
                ["PictureTaken"] = new RoveCommPacketDesc
                (
                    13101,
                    0,
                    RoveCommDataType.UINT8_T
                ),
                // [cpu0, cpu1, cpu2, cpu3, mem, storage, temp] (% usage, % usage, % usage, % usage, % usage, C)
                ["Utilization"] = new RoveCommPacketDesc
                (
                    13102,
                    7,
                    RoveCommDataType.UINT8_T
                )
            },
            error: new Dictionary<string, RoveCommPacketDesc>
            {

            }
        ),
        ["CameraServer"] = new RoveCommBoardDesc
        (
            ip: "192.168.4.102",
            commands: new Dictionary<string, RoveCommPacketDesc>
            {
                // [Camera]
                ["TakePhoto"] = new RoveCommPacketDesc
                (
                    14000,
                    1,
                    RoveCommDataType.UINT8_T
                ),
                // [Camera]
                ["TakePano"] = new RoveCommPacketDesc
                (
                    14001,
                    1,
                    RoveCommDataType.UINT8_T
                ),
                // [Camera, Action] (id, 0: Shutdown 1: Startup 2: Restart)
                ["ToggleStream"] = new RoveCommPacketDesc
                (
                    14002,
                    2,
                    RoveCommDataType.UINT8_T
                ),
                // [Arguments] (0x1f delimited, 0x00 terminated list with maximum length of 16383 characters for RPi-Camera/config.toml/ffmpeg_arguments, first byte is camera index. See RPI-Camera/config.toml for substitutions)
                ["SetStreamBinaryArguments"] = new RoveCommPacketDesc
                (
                    14011,
                    16384,
                    RoveCommDataType.CHAR
                ),
                // [Arguments] (0x1f delimited, 0x00 terminated list with maximum length of 16383 characters for RPi-Camera/config.toml/picture_arguments, first byte is camera index. See RPI-Camera/config.toml for substitutions)
                ["SetPictureArguments"] = new RoveCommPacketDesc
                (
                    14012,
                    16384,
                    RoveCommDataType.CHAR
                )
            },
            telemetry: new Dictionary<string, RoveCommPacketDesc>
            {
                // [Camera0, Camera1, Camera2, Camera3, Camera4, Camera5, Camera6, Camera7] (bitmask able to stream)
                ["AvailableCameras"] = new RoveCommPacketDesc
                (
                    14100,
                    1,
                    RoveCommDataType.UINT8_T
                ),
                // [Port0, Port1, Port2, Port3] (currently streaming on each port)
                ["StreamingCameras"] = new RoveCommPacketDesc
                (
                    14101,
                    4,
                    RoveCommDataType.UINT8_T
                ),
                // Picture has been taken
                ["PictureTaken"] = new RoveCommPacketDesc
                (
                    14102,
                    0,
                    RoveCommDataType.UINT8_T
                )
            },
            error: new Dictionary<string, RoveCommPacketDesc>
            {
                // [Camera] (id) Camera has errored and stopped streaming
                ["CameraUnavailable"] = new RoveCommPacketDesc
                (
                    14200,
                    1,
                    RoveCommDataType.UINT8_T
                )
            }
        ),
        ["RoveSoSimulator"] = new RoveCommBoardDesc
        (
            ip: "127.0.0.1",
            commands: new Dictionary<string, RoveCommPacketDesc>
            {

            },
            telemetry: new Dictionary<string, RoveCommPacketDesc>
            {
                // [Accel X, Accel Y, Accel Z, Gyro X, Gyro Y, Gyro Z, Quat X, Quat Y, Quat Z, Quat W]
                ["IMU"] = new RoveCommPacketDesc
                (
                    18100,
                    10,
                    RoveCommDataType.DOUBLE
                )
            },
            error: new Dictionary<string, RoveCommPacketDesc>
            {

            }
        )
    };
}
