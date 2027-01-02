namespace RoveComm
{
    public class _Boards
    {
        public Boards.Bridge1 Bridge1;
        public Boards.Bridge2 Bridge2;
        public Boards.Core Core;
        public Boards.PMS PMS;
        public Boards.Drive Drive;
        public Boards.SignalStack SignalStack;
        public Boards.Arm Arm;
        public Boards.Science Science;
        public Boards.Autonomy Autonomy;
        public Boards.Camera1 Camera1;
        public Boards.Camera2 Camera2;
        public Boards.CameraServer CameraServer;
        public Boards.RoveSoSimulator RoveSoSimulator;

        internal _Boards(RoveCommService service)
        {
            Bridge1 = new(service);
            Bridge2 = new(service);
            Core = new(service);
            PMS = new(service);
            Drive = new(service);
            SignalStack = new(service);
            Arm = new(service);
            Science = new(service);
            Autonomy = new(service);
            Camera1 = new(service);
            Camera2 = new(service);
            CameraServer = new(service);
            RoveSoSimulator = new(service);
        }
    }
}

namespace RoveComm.Boards
{
    public class Bridge1
    {
        private RoveCommService _service;
        private static string _ip = "192.168.2.111";

        internal Bridge1(RoveCommService service)
        {
            _service = service;

            _service.UDP._telemetryUInt8[1100] = new byte[5];
            _service.UDP._telemetryUInt16[1101] = new ushort[6];
            _service.UDP._telemetryFloat[1102] = new float[1];
            _service.UDP._telemetryUInt32[1103] = new uint[6];
            _service.UDP._telemetryUInt32[1104] = new uint[6];
            _service.UDP._telemetryUInt16[1200] = new ushort[1];
        }
        /// <summary>
        /// [0: Disabled, 1: Enabled]
        /// </summary>
        /// <param name="Data0"></param>
        public void WatchdogMode(byte Data0)
        {
            _service.SendBG(1000, [Data0], _ip);
        }

        /// <summary>
        /// [0: Disabled, 1: Enabled]
        /// </summary>
        /// <param name="Data0"></param>
        public void DiagnosticsMode(byte Data0)
        {
            _service.SendBG(1001, [Data0], _ip);
        }

        public byte[] NodePing { get => _service.UDP._telemetryUInt8[1100]; }
        public byte NodePing_Core { get => _service.UDP._telemetryUInt8[1100][0]; }
        public byte NodePing_PMS { get => _service.UDP._telemetryUInt8[1100][1]; }
        public byte NodePing_Drive { get => _service.UDP._telemetryUInt8[1100][2]; }
        public byte NodePing_Arm { get => _service.UDP._telemetryUInt8[1100][3]; }
        public byte NodePing_Science { get => _service.UDP._telemetryUInt8[1100][4]; }
        /// <summary>
        /// [Core, PMS, Drive, Arm, Science] (ping time ms)
        /// </summary>
        public void OnNodePing(RoveCommCallback<byte> handler) { _service.On(1100, handler); }

        public ushort[] DroppedPackets { get => _service.UDP._telemetryUInt16[1101]; }
        public ushort DroppedPackets_Total { get => _service.UDP._telemetryUInt16[1101][0]; }
        public ushort DroppedPackets_Core { get => _service.UDP._telemetryUInt16[1101][1]; }
        public ushort DroppedPackets_PMS { get => _service.UDP._telemetryUInt16[1101][2]; }
        public ushort DroppedPackets_Drive { get => _service.UDP._telemetryUInt16[1101][3]; }
        public ushort DroppedPackets_Arm { get => _service.UDP._telemetryUInt16[1101][4]; }
        public ushort DroppedPackets_Science { get => _service.UDP._telemetryUInt16[1101][5]; }
        /// <summary>
        /// [Total, Core, PMS, Drive, Arm, Science]
        /// </summary>
        public void OnDroppedPackets(RoveCommCallback<ushort> handler) { _service.On(1101, handler); }

        public float CANbusBandwidth { get => _service.UDP._telemetryFloat[1102][0]; }
        /// <summary>
        /// [Bandwidth] (0 - 100) -> (0% - 100%)
        /// </summary>
        public void OnCANbusBandwidth(RoveCommCallback<float> handler) { _service.On(1102, handler); }

        public uint[] RXCount { get => _service.UDP._telemetryUInt32[1103]; }
        public uint RXCount_Total { get => _service.UDP._telemetryUInt32[1103][0]; }
        public uint RXCount_Core { get => _service.UDP._telemetryUInt32[1103][1]; }
        public uint RXCount_PMS { get => _service.UDP._telemetryUInt32[1103][2]; }
        public uint RXCount_Drive { get => _service.UDP._telemetryUInt32[1103][3]; }
        public uint RXCount_Arm { get => _service.UDP._telemetryUInt32[1103][4]; }
        public uint RXCount_Science { get => _service.UDP._telemetryUInt32[1103][5]; }
        /// <summary>
        /// [Total, Core, PMS, Drive, Arm, Science]
        /// </summary>
        public void OnRXCount(RoveCommCallback<uint> handler) { _service.On(1103, handler); }

        public uint[] TXCount { get => _service.UDP._telemetryUInt32[1104]; }
        public uint TXCount_Total { get => _service.UDP._telemetryUInt32[1104][0]; }
        public uint TXCount_Core { get => _service.UDP._telemetryUInt32[1104][1]; }
        public uint TXCount_PMS { get => _service.UDP._telemetryUInt32[1104][2]; }
        public uint TXCount_Drive { get => _service.UDP._telemetryUInt32[1104][3]; }
        public uint TXCount_Arm { get => _service.UDP._telemetryUInt32[1104][4]; }
        public uint TXCount_Science { get => _service.UDP._telemetryUInt32[1104][5]; }
        /// <summary>
        /// [Total, Core, PMS, Drive, Arm, Science]
        /// </summary>
        public void OnTXCount(RoveCommCallback<uint> handler) { _service.On(1104, handler); }

        public ushort CANbusError { get => _service.UDP._telemetryUInt16[1200][0]; }
        /// <summary>
        /// [ErrorCode] (bitmasked error, LSB -> MSB)
        /// </summary>
        public void OnCANbusError(RoveCommCallback<ushort> handler) { _service.On(1200, handler); }

        public enum CANbusErrorCode
        {
            NONE = 0,
            TIMEOUT = 1,
            NOT_INITIALIZED = 2,
            NOT_READY = 3,
            NOT_STARTED = 4,
            NOT_SUPPORTED = 5,
            PARAM = 6,
            PENDING = 7,
            RAM_ACCESS = 8,
            FIFO_EMPTY = 9,
            FIFO_FULL = 10,
        }
    }

    public class Bridge2
    {
        private RoveCommService _service;
        private static string _ip = "192.168.2.112";

        internal Bridge2(RoveCommService service)
        {
            _service = service;

            _service.UDP._telemetryUInt16[2100] = new ushort[5];
            _service.UDP._telemetryUInt32[2101] = new uint[6];
            _service.UDP._telemetryFloat[2102] = new float[1];
            _service.UDP._telemetryUInt32[2103] = new uint[6];
            _service.UDP._telemetryUInt32[2104] = new uint[6];
            _service.UDP._telemetryUInt16[2200] = new ushort[1];
        }
        /// <summary>
        /// [0: Disabled, 1: Enabled]
        /// </summary>
        /// <param name="Data0"></param>
        public void WatchdogMode(byte Data0)
        {
            _service.SendBG(2000, [Data0], _ip);
        }

        /// <summary>
        /// [0: Disabled, 1: Enabled]
        /// </summary>
        /// <param name="Data0"></param>
        public void DiagnosticsMode(byte Data0)
        {
            _service.SendBG(2001, [Data0], _ip);
        }

        public ushort[] NodePing { get => _service.UDP._telemetryUInt16[2100]; }
        public ushort NodePing_Core { get => _service.UDP._telemetryUInt16[2100][0]; }
        public ushort NodePing_PMS { get => _service.UDP._telemetryUInt16[2100][1]; }
        public ushort NodePing_Drive { get => _service.UDP._telemetryUInt16[2100][2]; }
        public ushort NodePing_Arm { get => _service.UDP._telemetryUInt16[2100][3]; }
        public ushort NodePing_Science { get => _service.UDP._telemetryUInt16[2100][4]; }
        /// <summary>
        /// [Core, PMS, Drive, Arm, Science] (ping time ms)
        /// </summary>
        public void OnNodePing(RoveCommCallback<ushort> handler) { _service.On(2100, handler); }

        public uint[] DroppedPackets { get => _service.UDP._telemetryUInt32[2101]; }
        public uint DroppedPackets_Total { get => _service.UDP._telemetryUInt32[2101][0]; }
        public uint DroppedPackets_Core { get => _service.UDP._telemetryUInt32[2101][1]; }
        public uint DroppedPackets_PMS { get => _service.UDP._telemetryUInt32[2101][2]; }
        public uint DroppedPackets_Drive { get => _service.UDP._telemetryUInt32[2101][3]; }
        public uint DroppedPackets_Arm { get => _service.UDP._telemetryUInt32[2101][4]; }
        public uint DroppedPackets_Science { get => _service.UDP._telemetryUInt32[2101][5]; }
        /// <summary>
        /// [Total, Core, PMS, Drive, Arm, Science]
        /// </summary>
        public void OnDroppedPackets(RoveCommCallback<uint> handler) { _service.On(2101, handler); }

        public float CANbusBandwidth { get => _service.UDP._telemetryFloat[2102][0]; }
        /// <summary>
        /// [Bandwidth] (0 - 100) -> (0% - 100%)
        /// </summary>
        public void OnCANbusBandwidth(RoveCommCallback<float> handler) { _service.On(2102, handler); }

        public uint[] RXCount { get => _service.UDP._telemetryUInt32[2103]; }
        public uint RXCount_Total { get => _service.UDP._telemetryUInt32[2103][0]; }
        public uint RXCount_Core { get => _service.UDP._telemetryUInt32[2103][1]; }
        public uint RXCount_PMS { get => _service.UDP._telemetryUInt32[2103][2]; }
        public uint RXCount_Drive { get => _service.UDP._telemetryUInt32[2103][3]; }
        public uint RXCount_Arm { get => _service.UDP._telemetryUInt32[2103][4]; }
        public uint RXCount_Science { get => _service.UDP._telemetryUInt32[2103][5]; }
        /// <summary>
        /// [Total, Core, PMS, Drive, Arm, Science]
        /// </summary>
        public void OnRXCount(RoveCommCallback<uint> handler) { _service.On(2103, handler); }

        public uint[] TXCount { get => _service.UDP._telemetryUInt32[2104]; }
        public uint TXCount_Total { get => _service.UDP._telemetryUInt32[2104][0]; }
        public uint TXCount_Core { get => _service.UDP._telemetryUInt32[2104][1]; }
        public uint TXCount_PMS { get => _service.UDP._telemetryUInt32[2104][2]; }
        public uint TXCount_Drive { get => _service.UDP._telemetryUInt32[2104][3]; }
        public uint TXCount_Arm { get => _service.UDP._telemetryUInt32[2104][4]; }
        public uint TXCount_Science { get => _service.UDP._telemetryUInt32[2104][5]; }
        /// <summary>
        /// [Total, Core, PMS, Drive, Arm, Science]
        /// </summary>
        public void OnTXCount(RoveCommCallback<uint> handler) { _service.On(2104, handler); }

        public ushort CANbusError { get => _service.UDP._telemetryUInt16[2200][0]; }
        /// <summary>
        /// [ErrorCode] (bitmasked error, LSB -> MSB)
        /// </summary>
        public void OnCANbusError(RoveCommCallback<ushort> handler) { _service.On(2200, handler); }

        public enum CANbusErrorCode
        {
            NONE = 0,
            TIMEOUT = 1,
            NOT_INITIALIZED = 2,
            NOT_READY = 3,
            NOT_STARTED = 4,
            NOT_SUPPORTED = 5,
            PARAM = 6,
            PENDING = 7,
            RAM_ACCESS = 8,
            FIFO_EMPTY = 9,
            FIFO_FULL = 10,
        }
    }

    public class Core
    {
        private RoveCommService _service;
        private static string _ip = "192.168.2.110";

        internal Core(RoveCommService service)
        {
            _service = service;

            _service.UDP._telemetryFloat[3100] = new float[4];
            _service.UDP._telemetryFloat[3101] = new float[2];
            _service.UDP._telemetryFloat[3102] = new float[2];
            _service.UDP._telemetryUInt8[3103] = new byte[1];
            _service.UDP._telemetryUInt16[3104] = new ushort[6];
            _service.UDP._telemetryUInt16[3105] = new ushort[2];
        }
        /// <summary>
        /// [0: Disabled, 1: Enabled]
        /// </summary>
        /// <param name="Data0"></param>
        public void WatchdogMode(byte Data0)
        {
            _service.SendBG(3000, [Data0], _ip);
        }

        /// <summary>
        /// [LeftPan, LeftTilt, RightPan, RightTilt, BackPan, BackTilt] (deg)
        /// </summary>
        /// <param name="LeftPan"></param>
        /// <param name="LeftTilt"></param>
        /// <param name="RightPan"></param>
        /// <param name="RightTilt"></param>
        /// <param name="BackPan"></param>
        /// <param name="BackTilt"></param>
        public void GimbalIncrement(sbyte LeftPan, sbyte LeftTilt, sbyte RightPan, sbyte RightTilt, sbyte BackPan, sbyte BackTilt)
        {
            _service.SendBG(3001, [LeftPan, LeftTilt, RightPan, RightTilt, BackPan, BackTilt], _ip);
        }

        /// <summary>
        /// [Speed] (-32768 - 32767) -> (-100% - 100%)
        /// </summary>
        /// <param name="Speed"></param>
        public void MastSpeed(short Speed)
        {
            _service.SendBG(3002, [Speed], _ip);
        }

        /// <summary>
        /// [Speed] (-32768 - 32767) -> (-100% - 100%)
        /// </summary>
        /// <param name="Speed"></param>
        public void WinchSpeed(short Speed)
        {
            _service.SendBG(3003, [Speed], _ip);
        }

        /// <summary>
        /// [Position] (0 - 255)
        /// </summary>
        /// <param name="Position"></param>
        public void GripperServo(byte Position)
        {
            _service.SendBG(3004, [Position], _ip);
        }

        /// <summary>
        /// [Fan1, Fan2, Fan3] (0 - 255)
        /// </summary>
        /// <param name="Fan1"></param>
        /// <param name="Fan2"></param>
        /// <param name="Fan3"></param>
        public void FanSpeed(byte Fan1, byte Fan2, byte Fan3)
        {
            _service.SendBG(3005, [Fan1, Fan2, Fan3], _ip);
        }

        /// <summary>
        /// [State] (Enum DisplayState)
        /// </summary>
        /// <param name="State"></param>
        public void BackDisplayState(byte State)
        {
            _service.SendBG(3006, [State], _ip);
        }

        /// <summary>
        /// [R, G, B] (brightness 0 - 255)
        /// </summary>
        /// <param name="R"></param>
        /// <param name="G"></param>
        /// <param name="B"></param>
        public void BackRGB(byte R, byte G, byte B)
        {
            _service.SendBG(3007, [R, G, B], _ip);
        }

        /// <summary>
        /// [Color] (RGBA)
        /// </summary>
        /// <param name="Data"></param>

        public void BackImage(uint[] Data)
        {
            _service.SendBG(3008, Data, _ip);
        }

        /// <summary>
        /// [Message] (null terminated string)
        /// </summary>
        /// <param name="Data"></param>

        public void BackText(char[] Data)
        {
            _service.SendBG(3009, Data, _ip);
        }

        /// <summary>
        /// [Mode] (Enum InternalLEDMode)
        /// </summary>
        /// <param name="Mode"></param>
        public void InternalMode(byte Mode)
        {
            _service.SendBG(3010, [Mode], _ip);
        }

        /// <summary>
        /// [R, G, B] (brightness 0 - 255)
        /// </summary>
        /// <param name="R"></param>
        /// <param name="G"></param>
        /// <param name="B"></param>
        public void InternalRGB(byte R, byte G, byte B)
        {
            _service.SendBG(3011, [R, G, B], _ip);
        }

        /// <summary>
        /// [Color] (RGBA)
        /// </summary>
        /// <param name="Data"></param>

        public void InternalImage(uint[] Data)
        {
            _service.SendBG(3012, Data, _ip);
        }

        public float[] Thermal { get => _service.UDP._telemetryFloat[3100]; }
        public float Thermal_FanSpeed1 { get => _service.UDP._telemetryFloat[3100][0]; }
        public float Thermal_FanSpeed2 { get => _service.UDP._telemetryFloat[3100][1]; }
        public float Thermal_FanSpeed3 { get => _service.UDP._telemetryFloat[3100][2]; }
        public float Thermal_InternalTemperature { get => _service.UDP._telemetryFloat[3100][3]; }
        /// <summary>
        /// [FanSpeed1, FanSpeed2, FanSpeed3, InternalTemperature] (rpm, rpm, rpm, C)
        /// </summary>
        public void OnThermal(RoveCommCallback<float> handler) { _service.On(3100, handler); }

        public float[] ActuationMotorCurrent { get => _service.UDP._telemetryFloat[3101]; }
        public float ActuationMotorCurrent_Mast { get => _service.UDP._telemetryFloat[3101][0]; }
        public float ActuationMotorCurrent_Winch { get => _service.UDP._telemetryFloat[3101][1]; }
        /// <summary>
        /// [Mast, Winch] (A, A)
        /// </summary>
        public void OnActuationMotorCurrent(RoveCommCallback<float> handler) { _service.On(3101, handler); }

        public float[] ActuationPosition { get => _service.UDP._telemetryFloat[3102]; }
        public float ActuationPosition_Mast { get => _service.UDP._telemetryFloat[3102][0]; }
        public float ActuationPosition_Winch { get => _service.UDP._telemetryFloat[3102][1]; }
        /// <summary>
        /// [Mast, Winch] (in, in)
        /// </summary>
        public void OnActuationPosition(RoveCommCallback<float> handler) { _service.On(3102, handler); }

        public byte ActuationLimitSwitch { get => _service.UDP._telemetryUInt8[3103][0]; }
        /// <summary>
        /// [Mast+, Mast-, Winch+, Winch-] (bitmask triggered, LSB -> MSB)
        /// </summary>
        public void OnActuationLimitSwitch(RoveCommCallback<byte> handler) { _service.On(3103, handler); }

        public ushort[] GimbalPosition { get => _service.UDP._telemetryUInt16[3104]; }
        public ushort GimbalPosition_LeftPan { get => _service.UDP._telemetryUInt16[3104][0]; }
        public ushort GimbalPosition_LeftTilt { get => _service.UDP._telemetryUInt16[3104][1]; }
        public ushort GimbalPosition_RightPan { get => _service.UDP._telemetryUInt16[3104][2]; }
        public ushort GimbalPosition_RightTilt { get => _service.UDP._telemetryUInt16[3104][3]; }
        public ushort GimbalPosition_BackPan { get => _service.UDP._telemetryUInt16[3104][4]; }
        public ushort GimbalPosition_BackTilt { get => _service.UDP._telemetryUInt16[3104][5]; }
        /// <summary>
        /// [LeftPan, LeftTilt, RightPan, RightTilt, BackPan, BackTilt] (0 - 360)
        /// </summary>
        public void OnGimbalPosition(RoveCommCallback<ushort> handler) { _service.On(3104, handler); }

        public ushort[] SMoCoPing { get => _service.UDP._telemetryUInt16[3105]; }
        public ushort SMoCoPing_Mast { get => _service.UDP._telemetryUInt16[3105][0]; }
        public ushort SMoCoPing_Winch { get => _service.UDP._telemetryUInt16[3105][1]; }
        /// <summary>
        /// [Mast, Winch] (ping time ms)
        /// </summary>
        public void OnSMoCoPing(RoveCommCallback<ushort> handler) { _service.On(3105, handler); }

        public enum DisplayState
        {
            TELEOP = 0,
            AUTONOMY = 1,
            REACHED_GOAL = 2,
        }
        public enum InternalLEDMode
        {
            OFF = 0,
            STATIC = 1,
            STROBE = 2,
            RAINBOW = 3,
            FADE = 4,
            FLASH = 5,
        }
    }

    public class PMS
    {
        private RoveCommService _service;
        private static string _ip = "192.168.2.102";

        internal PMS(RoveCommService service)
        {
            _service = service;

            _service.UDP._telemetryFloat[4100] = new float[6];
            _service.UDP._telemetryFloat[4101] = new float[7];
            _service.UDP._telemetryUInt8[4102] = new byte[1];
            _service.UDP._telemetryUInt8[4201] = new byte[1];
            _service.UDP._telemetryUInt8[4202] = new byte[1];
        }
        /// <summary>
        /// Power off all systems except network (PMS will stay on)
        /// </summary>
        public void EStop()
        {
            _service.SendBG<byte>(4000, [], _ip);
        }

        /// <summary>
        /// Power off all systems including network, cannot recover without physical reboot (PMS will stay on)
        /// </summary>
        public void Suicide()
        {
            _service.SendBG<byte>(4001, [], _ip);
        }

        /// <summary>
        /// Cycle all systems including network off and back on (PMS will stay on)
        /// </summary>
        public void Reboot()
        {
            _service.SendBG<byte>(4002, [], _ip);
        }

        /// <summary>
        /// [Core, Networking, Motors, Aux, Cameras] (bitmask enable, LSB -> MSB)
        /// </summary>
        /// <param name="Data0"></param>
        public void EnableBus(byte Data0)
        {
            _service.SendBG(4003, [Data0], _ip);
        }

        /// <summary>
        /// [Core, Networking, Motors, Aux, Cameras] (bitmask disable, LSB -> MSB)
        /// </summary>
        /// <param name="Data0"></param>
        public void DisableBus(byte Data0)
        {
            _service.SendBG(4004, [Data0], _ip);
        }

        /// <summary>
        /// [Core, Networking, Motors, Aux, Cameras] (bitmask enabled, LSB -> MSB)
        /// </summary>
        /// <param name="Data0"></param>
        public void SetBus(byte Data0)
        {
            _service.SendBG(4005, [Data0], _ip);
        }

        public float[] Current { get => _service.UDP._telemetryFloat[4100]; }
        public float Current_Pack { get => _service.UDP._telemetryFloat[4100][0]; }
        public float Current_Core { get => _service.UDP._telemetryFloat[4100][1]; }
        public float Current_Networking { get => _service.UDP._telemetryFloat[4100][2]; }
        public float Current_Motors { get => _service.UDP._telemetryFloat[4100][3]; }
        public float Current_Aux { get => _service.UDP._telemetryFloat[4100][4]; }
        public float Current_Cameras { get => _service.UDP._telemetryFloat[4100][5]; }
        /// <summary>
        /// [Pack, Core, Networking, Motors, Aux, Cameras] (A, A, A, A, A, A)
        /// </summary>
        public void OnCurrent(RoveCommCallback<float> handler) { _service.On(4100, handler); }

        public float[] Voltage { get => _service.UDP._telemetryFloat[4101]; }
        public float Voltage_Pack { get => _service.UDP._telemetryFloat[4101][0]; }
        public float Voltage_Cell1 { get => _service.UDP._telemetryFloat[4101][1]; }
        public float Voltage_Cell2 { get => _service.UDP._telemetryFloat[4101][2]; }
        public float Voltage_Cell3 { get => _service.UDP._telemetryFloat[4101][3]; }
        public float Voltage_Cell4 { get => _service.UDP._telemetryFloat[4101][4]; }
        public float Voltage_Cell5 { get => _service.UDP._telemetryFloat[4101][5]; }
        public float Voltage_Cell6 { get => _service.UDP._telemetryFloat[4101][6]; }
        /// <summary>
        /// [Pack, Cell1, Cell2, Cell3, Cell4, Cell5, Cell6] (V, V, V, V, V, V, V)
        /// </summary>
        public void OnVoltage(RoveCommCallback<float> handler) { _service.On(4101, handler); }

        public byte BusStatus { get => _service.UDP._telemetryUInt8[4102][0]; }
        /// <summary>
        /// [Core, Networking, Motors, Aux, Cameras] (bitmask enabled, LSB -> MSB)
        /// </summary>
        public void OnBusStatus(RoveCommCallback<byte> handler) { _service.On(4102, handler); }

        /// <summary>
        /// Higher current draw than the battery can support. Rover will Reboot automatically
        /// </summary>
        public void OnPackOvercurrent(RoveCommCallback<byte> handler) { _service.On(4200, handler); }

        public byte CellUndervoltage { get => _service.UDP._telemetryUInt8[4201][0]; }
        /// <summary>
        /// [Cell1, Cell2, Cell3, Cell4, Cell5, Cell6] (bitmask undervolt, LSB -> MSB) Rover will EStop automatically
        /// </summary>
        public void OnCellUndervoltage(RoveCommCallback<byte> handler) { _service.On(4201, handler); }

        public byte CellCritical { get => _service.UDP._telemetryUInt8[4202][0]; }
        /// <summary>
        /// [Cell1, Cell2, Cell3, Cell4, Cell5, Cell6] (bitmask critical, LSB -> MSB) Rover will Suicide automatically
        /// </summary>
        public void OnCellCritical(RoveCommCallback<byte> handler) { _service.On(4202, handler); }

        /// <summary>
        /// Aux system current draw too high. Rover will disable Aux bus automatically
        /// </summary>
        public void OnAuxOvercurrent(RoveCommCallback<byte> handler) { _service.On(4203, handler); }
    }

    public class Drive
    {
        private RoveCommService _service;
        private static string _ip = "192.168.2.104";

        internal Drive(RoveCommService service)
        {
            _service = service;

            _service.UDP._telemetryDouble[6100] = new double[6];
            _service.UDP._telemetryFloat[6101] = new float[1];
            _service.UDP._telemetryUInt8[6102] = new byte[1];
            _service.UDP._telemetryFloat[6103] = new float[4];
            _service.UDP._telemetryFloat[6104] = new float[4];
            _service.UDP._telemetryFloat[6105] = new float[4];
            _service.UDP._telemetryUInt8[6106] = new byte[1];
            _service.UDP._telemetryFloat[6107] = new float[8];
            _service.UDP._telemetryFloat[6108] = new float[8];
            _service.UDP._telemetryFloat[6109] = new float[2];
            _service.UDP._telemetryFloat[6110] = new float[3];
            _service.UDP._telemetryFloat[6111] = new float[1];
            _service.UDP._telemetryUInt8[6201] = new byte[2];
        }
        /// <summary>
        /// [Timeout] (ms) (0: Disabled)
        /// </summary>
        /// <param name="Timeout"></param>
        public void WatchdogTimeout(ushort Timeout)
        {
            _service.SendBG(6000, [Timeout], _ip);
        }

        /// <summary>
        /// [VX, VY, VR] (-1 - 1) -> (-100% - 100%) VX+/-: right/left speed, VY+/-: forward/backward speed, VR+/-: CW/CCW speed
        /// </summary>
        /// <param name="VX"></param>
        /// <param name="VY"></param>
        /// <param name="VR"></param>
        public void SwerveDrive(float VX, float VY, float VR)
        {
            _service.SendBG(6001, [VX, VY, VR], _ip);
        }

        /// <summary>
        /// [LeftSpeed, RightSpeed] (-1 - 1) -> (-100% - 100%)
        /// </summary>
        /// <param name="LeftSpeed"></param>
        /// <param name="RightSpeed"></param>
        public void TankDrive(float LeftSpeed, float RightSpeed)
        {
            _service.SendBG(6002, [LeftSpeed, RightSpeed], _ip);
        }

        public double[] GPSLatLonAlt { get => _service.UDP._telemetryDouble[6100]; }
        public double GPSLatLonAlt_Lat { get => _service.UDP._telemetryDouble[6100][0]; }
        public double GPSLatLonAlt_Lon { get => _service.UDP._telemetryDouble[6100][1]; }
        public double GPSLatLonAlt_Alt { get => _service.UDP._telemetryDouble[6100][2]; }
        public double GPSLatLonAlt_HorizontalAccuracy { get => _service.UDP._telemetryDouble[6100][3]; }
        public double GPSLatLonAlt_VerticalAccuracy { get => _service.UDP._telemetryDouble[6100][4]; }
        public double GPSLatLonAlt_HeadingAccuracy { get => _service.UDP._telemetryDouble[6100][5]; }
        /// <summary>
        /// [Lat, Lon, Alt, HorizontalAccuracy, VerticalAccuracy, HeadingAccuracy] (deg, deg, m, m, m, deg)
        /// </summary>
        public void OnGPSLatLonAlt(RoveCommCallback<double> handler) { _service.On(6100, handler); }

        public float CompassHeading { get => _service.UDP._telemetryFloat[6101][0]; }
        /// <summary>
        /// [Heading] (0 - 360)
        /// </summary>
        public void OnCompassHeading(RoveCommCallback<float> handler) { _service.On(6101, handler); }

        public byte SatelliteCount { get => _service.UDP._telemetryUInt8[6102][0]; }
        /// <summary>
        /// [Satellites]
        /// </summary>
        public void OnSatelliteCount(RoveCommCallback<byte> handler) { _service.On(6102, handler); }

        public float[] WheelSpeed { get => _service.UDP._telemetryFloat[6103]; }
        public float WheelSpeed_FL { get => _service.UDP._telemetryFloat[6103][0]; }
        public float WheelSpeed_FR { get => _service.UDP._telemetryFloat[6103][1]; }
        public float WheelSpeed_BL { get => _service.UDP._telemetryFloat[6103][2]; }
        public float WheelSpeed_BR { get => _service.UDP._telemetryFloat[6103][3]; }
        /// <summary>
        /// [FL, FR, BL, BR] (-1 - 1) -> (-100% - 100%)
        /// </summary>
        public void OnWheelSpeed(RoveCommCallback<float> handler) { _service.On(6103, handler); }

        public float[] WheelPosition { get => _service.UDP._telemetryFloat[6104]; }
        public float WheelPosition_FL { get => _service.UDP._telemetryFloat[6104][0]; }
        public float WheelPosition_FR { get => _service.UDP._telemetryFloat[6104][1]; }
        public float WheelPosition_BL { get => _service.UDP._telemetryFloat[6104][2]; }
        public float WheelPosition_BR { get => _service.UDP._telemetryFloat[6104][3]; }
        /// <summary>
        /// [FL, FR, BL, BR] (deg, deg, deg, deg)
        /// </summary>
        public void OnWheelPosition(RoveCommCallback<float> handler) { _service.On(6104, handler); }

        public float[] WheelTarget { get => _service.UDP._telemetryFloat[6105]; }
        public float WheelTarget_FL { get => _service.UDP._telemetryFloat[6105][0]; }
        public float WheelTarget_FR { get => _service.UDP._telemetryFloat[6105][1]; }
        public float WheelTarget_BL { get => _service.UDP._telemetryFloat[6105][2]; }
        public float WheelTarget_BR { get => _service.UDP._telemetryFloat[6105][3]; }
        /// <summary>
        /// [FL, FR, BL, BR] (deg, deg, deg, deg)
        /// </summary>
        public void OnWheelTarget(RoveCommCallback<float> handler) { _service.On(6105, handler); }

        public byte LimitSwitch { get => _service.UDP._telemetryUInt8[6106][0]; }
        /// <summary>
        /// [FL, FR, BL, BR] (bitmask depressed, LSB -> MSB)
        /// </summary>
        public void OnLimitSwitch(RoveCommCallback<byte> handler) { _service.On(6106, handler); }

        public float[] MotorCurrent { get => _service.UDP._telemetryFloat[6107]; }
        public float MotorCurrent_FLW { get => _service.UDP._telemetryFloat[6107][0]; }
        public float MotorCurrent_FLT { get => _service.UDP._telemetryFloat[6107][1]; }
        public float MotorCurrent_FRW { get => _service.UDP._telemetryFloat[6107][2]; }
        public float MotorCurrent_FRT { get => _service.UDP._telemetryFloat[6107][3]; }
        public float MotorCurrent_BLW { get => _service.UDP._telemetryFloat[6107][4]; }
        public float MotorCurrent_BLT { get => _service.UDP._telemetryFloat[6107][5]; }
        public float MotorCurrent_BRW { get => _service.UDP._telemetryFloat[6107][6]; }
        public float MotorCurrent_BRT { get => _service.UDP._telemetryFloat[6107][7]; }
        /// <summary>
        /// [FLW, FLT, FRW, FRT, BLW, BLT, BRW, BRT] (A, A, A, A, A, A, A, A)
        /// </summary>
        public void OnMotorCurrent(RoveCommCallback<float> handler) { _service.On(6107, handler); }

        public float[] VESCCurrent { get => _service.UDP._telemetryFloat[6108]; }
        public float VESCCurrent_FLW { get => _service.UDP._telemetryFloat[6108][0]; }
        public float VESCCurrent_FLT { get => _service.UDP._telemetryFloat[6108][1]; }
        public float VESCCurrent_FRW { get => _service.UDP._telemetryFloat[6108][2]; }
        public float VESCCurrent_FRT { get => _service.UDP._telemetryFloat[6108][3]; }
        public float VESCCurrent_BLW { get => _service.UDP._telemetryFloat[6108][4]; }
        public float VESCCurrent_BLT { get => _service.UDP._telemetryFloat[6108][5]; }
        public float VESCCurrent_BRW { get => _service.UDP._telemetryFloat[6108][6]; }
        public float VESCCurrent_BRT { get => _service.UDP._telemetryFloat[6108][7]; }
        /// <summary>
        /// [FLW, FLT, FRW, FRT, BLW, BLT, BRW, BRT] (A, A, A, A, A, A, A, A)
        /// </summary>
        public void OnVESCCurrent(RoveCommCallback<float> handler) { _service.On(6108, handler); }

        public float[] IMUData { get => _service.UDP._telemetryFloat[6109]; }
        public float IMUData_Roll { get => _service.UDP._telemetryFloat[6109][0]; }
        public float IMUData_Pitch { get => _service.UDP._telemetryFloat[6109][1]; }
        /// <summary>
        /// [Roll, Pitch] (deg)
        /// </summary>
        public void OnIMUData(RoveCommCallback<float> handler) { _service.On(6109, handler); }

        public float[] AccelerometerData { get => _service.UDP._telemetryFloat[6110]; }
        public float AccelerometerData_X { get => _service.UDP._telemetryFloat[6110][0]; }
        public float AccelerometerData_Y { get => _service.UDP._telemetryFloat[6110][1]; }
        public float AccelerometerData_Z { get => _service.UDP._telemetryFloat[6110][2]; }
        /// <summary>
        /// [X, Y, Z] (m/s2)
        /// </summary>
        public void OnAccelerometerData(RoveCommCallback<float> handler) { _service.On(6110, handler); }

        public float GPSVelocity { get => _service.UDP._telemetryFloat[6111][0]; }
        /// <summary>
        /// [Speed] (m/s)
        /// </summary>
        public void OnGPSVelocity(RoveCommCallback<float> handler) { _service.On(6111, handler); }

        /// <summary>
        /// 
        /// </summary>
        public void OnGPSLockError(RoveCommCallback<byte> handler) { _service.On(6200, handler); }

        public byte[] VESCFault { get => _service.UDP._telemetryUInt8[6201]; }
        public byte VESCFault_MotorID { get => _service.UDP._telemetryUInt8[6201][0]; }
        public byte VESCFault_VESCFaultCode { get => _service.UDP._telemetryUInt8[6201][1]; }
        /// <summary>
        /// [MotorID, VESCFaultCode]
        /// </summary>
        public void OnVESCFault(RoveCommCallback<byte> handler) { _service.On(6201, handler); }

        public enum MotorID
        {
            FRONT_LEFT_WHEEL = 0,
            FRONT_LEFT_TURN = 1,
            FRONT_RIGHT_WHEEL = 2,
            FRONT_RIGHT_TURN = 3,
            BACK_LEFT_WHEEL = 4,
            BACK_LEFT_TURN = 5,
            BACK_RIGHT_WHEEL = 6,
            BACK_RIGHT_TURN = 7,
        }
        public enum VESCFaultCode
        {
            NONE = 0,
            OVER_VOLTAGE = 1,
            UNDER_VOLTAGE = 2,
            DRV = 3,
            ABS_OVER_CURRENT = 4,
            OVER_TEMP_FET = 5,
            OVER_TEMP_MOTOR = 6,
            GATE_DRIVER_OVER_VOLTAGE = 7,
            GATE_DRIVER_UNDER_VOLTAGE = 8,
            MCU_UNDER_VOLTAGE = 9,
            BOOTING_FROM_WATCHDOG_RESET = 10,
            ENCODER_SPI = 11,
            ENCODER_SINCOS_BELOW_MIN_AMPLITUDE = 12,
            ENCODER_SINCOS_ABOVE_MAX_AMPLITUDE = 13,
            FLASH_CORRUPTION = 14,
            HIGH_OFFSET_CURRENT_SENSOR_1 = 15,
            HIGH_OFFSET_CURRENT_SENSOR_2 = 16,
            HIGH_OFFSET_CURRENT_SENSOR_3 = 17,
            UNBALANCED_CURRENTS = 18,
            BRK = 19,
            RESOLVER_LOT = 20,
            RESOLVER_DOS = 21,
            RESOLVER_LOS = 22,
            FLASH_CORRUPTION_APP_CFG = 23,
            FLASH_CORRUPTION_MC_CFG = 24,
            ENCODER_NO_MAGNET = 25,
            ENCODER_MAGNET_TOO_STRONG = 26,
            PHASE_FILTER = 27,
        }
    }

    public class SignalStack
    {
        private RoveCommService _service;
        private static string _ip = "192.168.100.101";

        internal SignalStack(RoveCommService service)
        {
            _service = service;

            _service.UDP._telemetryFloat[7100] = new float[1];
        }
        /// <summary>
        /// [0: Disabled, 1: Enabled]
        /// </summary>
        /// <param name="Data0"></param>
        public void WatchdogMode(byte Data0)
        {
            _service.SendBG(7000, [Data0], _ip);
        }

        /// <summary>
        /// [Speed] (-32768 - 32767) -> (-100% - 100%)
        /// </summary>
        /// <param name="Speed"></param>
        public void StackSpeed(short Speed)
        {
            _service.SendBG(7001, [Speed], _ip);
        }

        /// <summary>
        /// [Heading] (0 - 360)
        /// </summary>
        /// <param name="Heading"></param>
        public void StackTargetAngle(float Heading)
        {
            _service.SendBG(7002, [Heading], _ip);
        }

        /// <summary>
        /// [RoverLat, RoverLon, BasestationLat, BasestationLon] (-90 - 90, -180 - 180, -90 - 90, -180 - 180)
        /// </summary>
        /// <param name="RoverLat"></param>
        /// <param name="RoverLon"></param>
        /// <param name="BasestationLat"></param>
        /// <param name="BasestationLon"></param>
        public void StackGPSTarget(float RoverLat, float RoverLon, float BasestationLat, float BasestationLon)
        {
            _service.SendBG(7003, [RoverLat, RoverLon, BasestationLat, BasestationLon], _ip);
        }

        public float CompassHeading { get => _service.UDP._telemetryFloat[7100][0]; }
        /// <summary>
        /// [Heading] (0 - 360)
        /// </summary>
        public void OnCompassHeading(RoveCommCallback<float> handler) { _service.On(7100, handler); }
    }

    public class Arm
    {
        private RoveCommService _service;
        private static string _ip = "192.168.2.107";

        internal Arm(RoveCommService service)
        {
            _service = service;

            _service.UDP._telemetryFloat[8100] = new float[6];
            _service.UDP._telemetryFloat[8101] = new float[5];
            _service.UDP._telemetryUInt8[8102] = new byte[1];
            _service.UDP._telemetryUInt8[8103] = new byte[1];
            _service.UDP._telemetryUInt16[8104] = new ushort[6];
        }
        /// <summary>
        /// [0: Disabled, 1: Enabled]
        /// </summary>
        /// <param name="Data0"></param>
        public void WatchdogMode(byte Data0)
        {
            _service.SendBG(8000, [Data0], _ip);
        }

        /// <summary>
        /// [J1, J2, J3, J4, J5] (-32768 - 32767) -> (-100% - 100%)
        /// </summary>
        /// <param name="J1"></param>
        /// <param name="J2"></param>
        /// <param name="J3"></param>
        /// <param name="J4"></param>
        /// <param name="J5"></param>
        public void JointSpeed(short J1, short J2, short J3, short J4, short J5)
        {
            _service.SendBG(8001, [J1, J2, J3, J4, J5], _ip);
        }

        /// <summary>
        /// [Speed] (-32768 - 32767) -> (-100% - 100%)
        /// </summary>
        /// <param name="Speed"></param>
        public void GripperSpeed(short Speed)
        {
            _service.SendBG(8002, [Speed], _ip);
        }

        /// <summary>
        /// [J1, J2, J3, J4, J5] (in, deg, deg, deg, deg)
        /// </summary>
        /// <param name="J1"></param>
        /// <param name="J2"></param>
        /// <param name="J3"></param>
        /// <param name="J4"></param>
        /// <param name="J5"></param>
        public void SetJointTarget(float J1, float J2, float J3, float J4, float J5)
        {
            _service.SendBG(8003, [J1, J2, J3, J4, J5], _ip);
        }

        /// <summary>
        /// [J1, J2, J3, J4, J5] (in, deg, deg, deg, deg)
        /// </summary>
        /// <param name="J1"></param>
        /// <param name="J2"></param>
        /// <param name="J3"></param>
        /// <param name="J4"></param>
        /// <param name="J5"></param>
        public void JointTargetIncrement(float J1, float J2, float J3, float J4, float J5)
        {
            _service.SendBG(8004, [J1, J2, J3, J4, J5], _ip);
        }

        /// <summary>
        /// [X, Y, Z, Pitch, Roll] (in, in, in, deg, deg)
        /// </summary>
        /// <param name="X"></param>
        /// <param name="Y"></param>
        /// <param name="Z"></param>
        /// <param name="Pitch"></param>
        /// <param name="Roll"></param>
        public void IKPosition(float X, float Y, float Z, float Pitch, float Roll)
        {
            _service.SendBG(8005, [X, Y, Z, Pitch, Roll], _ip);
        }

        /// <summary>
        /// [X, Y, Z, Pitch, Roll] (in, in, in, deg, deg)
        /// </summary>
        /// <param name="X"></param>
        /// <param name="Y"></param>
        /// <param name="Z"></param>
        /// <param name="Pitch"></param>
        /// <param name="Roll"></param>
        public void IKPositionIncrement(float X, float Y, float Z, float Pitch, float Roll)
        {
            _service.SendBG(8006, [X, Y, Z, Pitch, Roll], _ip);
        }

        /// <summary>
        /// [0: Disabled, 1: Enabled]
        /// </summary>
        /// <param name="Data0"></param>
        public void Laser(byte Data0)
        {
            _service.SendBG(8007, [Data0], _ip);
        }

        /// <summary>
        /// [Position] (0 - 255)
        /// </summary>
        /// <param name="Position"></param>
        public void LinearServo(byte Position)
        {
            _service.SendBG(8008, [Position], _ip);
        }

        /// <summary>
        /// [Position] (0 - 255)
        /// </summary>
        /// <param name="Position"></param>
        public void Cache(byte Position)
        {
            _service.SendBG(8009, [Position], _ip);
        }

        /// <summary>
        /// [J1+, J1-, J2+, J2-, J3+, J3-, J4+, J4-] (bitmask override enabled, LSB -> MSB)
        /// </summary>
        /// <param name="Data0"></param>
        public void LimitSwitchOverride(byte Data0)
        {
            _service.SendBG(8010, [Data0], _ip);
        }

        /// <summary>
        /// [J1+, J1-, J2+, J2-, J3+, J3-, J4+, J4-] (bitmask override enabled, LSB -> MSB)
        /// </summary>
        /// <param name="Data0"></param>
        public void SoftLimitOverride(byte Data0)
        {
            _service.SendBG(8011, [Data0], _ip);
        }

        /// <summary>
        /// [J1, J2, J3, J4, J5] (bitmask override enabled, LSB -> MSB)
        /// </summary>
        /// <param name="Data0"></param>
        public void ClosedLoopOverride(byte Data0)
        {
            _service.SendBG(8012, [Data0], _ip);
        }

        /// <summary>
        /// [J1, J5] (bitmask start calibration, LSB -> MSB)
        /// </summary>
        /// <param name="Data0"></param>
        public void CalibrateJoint(byte Data0)
        {
            _service.SendBG(8013, [Data0], _ip);
        }

        /// <summary>
        /// [Gimbal1Pan, Gimbal1Tilt, Gimbal2Pan, Gimbal2Tilt] (deg)
        /// </summary>
        /// <param name="Gimbal1Pan"></param>
        /// <param name="Gimbal1Tilt"></param>
        /// <param name="Gimbal2Pan"></param>
        /// <param name="Gimbal2Tilt"></param>
        public void GimbalIncrement(sbyte Gimbal1Pan, sbyte Gimbal1Tilt, sbyte Gimbal2Pan, sbyte Gimbal2Tilt)
        {
            _service.SendBG(8014, [Gimbal1Pan, Gimbal1Tilt, Gimbal2Pan, Gimbal2Tilt], _ip);
        }

        public float[] JointPosition { get => _service.UDP._telemetryFloat[8100]; }
        public float JointPosition_J1 { get => _service.UDP._telemetryFloat[8100][0]; }
        public float JointPosition_J2 { get => _service.UDP._telemetryFloat[8100][1]; }
        public float JointPosition_J3 { get => _service.UDP._telemetryFloat[8100][2]; }
        public float JointPosition_J4 { get => _service.UDP._telemetryFloat[8100][3]; }
        public float JointPosition_J5 { get => _service.UDP._telemetryFloat[8100][4]; }
        public float JointPosition_J4toGround { get => _service.UDP._telemetryFloat[8100][5]; }
        /// <summary>
        /// [J1, J2, J3, J4, J5, J4toGround] (in, deg, deg, deg, deg, deg)
        /// </summary>
        public void OnJointPosition(RoveCommCallback<float> handler) { _service.On(8100, handler); }

        public float[] JointTarget { get => _service.UDP._telemetryFloat[8101]; }
        public float JointTarget_J1 { get => _service.UDP._telemetryFloat[8101][0]; }
        public float JointTarget_J2 { get => _service.UDP._telemetryFloat[8101][1]; }
        public float JointTarget_J3 { get => _service.UDP._telemetryFloat[8101][2]; }
        public float JointTarget_J4 { get => _service.UDP._telemetryFloat[8101][3]; }
        public float JointTarget_J5 { get => _service.UDP._telemetryFloat[8101][4]; }
        /// <summary>
        /// [J1, J2, J3, J4, J5] (in, deg, deg, deg, deg)
        /// </summary>
        public void OnJointTarget(RoveCommCallback<float> handler) { _service.On(8101, handler); }

        public byte LimitSwitch { get => _service.UDP._telemetryUInt8[8102][0]; }
        /// <summary>
        /// [J1+, J1-, J2+, J2-, J3+, J3-, J4+, J4-] (bitmask depressed, LSB -> MSB)
        /// </summary>
        public void OnLimitSwitch(RoveCommCallback<byte> handler) { _service.On(8102, handler); }

        public byte SoftLimit { get => _service.UDP._telemetryUInt8[8103][0]; }
        /// <summary>
        /// [J1+, J1-, J2+, J2-, J3+, J3-, J4+, J4-] (bitmask triggered, LSB -> MSB)
        /// </summary>
        public void OnSoftLimit(RoveCommCallback<byte> handler) { _service.On(8103, handler); }

        public ushort[] SMoCoPing { get => _service.UDP._telemetryUInt16[8104]; }
        public ushort SMoCoPing_J1 { get => _service.UDP._telemetryUInt16[8104][0]; }
        public ushort SMoCoPing_J2 { get => _service.UDP._telemetryUInt16[8104][1]; }
        public ushort SMoCoPing_J3 { get => _service.UDP._telemetryUInt16[8104][2]; }
        public ushort SMoCoPing_J4 { get => _service.UDP._telemetryUInt16[8104][3]; }
        public ushort SMoCoPing_J5 { get => _service.UDP._telemetryUInt16[8104][4]; }
        public ushort SMoCoPing_Gripper { get => _service.UDP._telemetryUInt16[8104][5]; }
        /// <summary>
        /// [J1, J2, J3, J4, J5, Gripper] (ping time ms)
        /// </summary>
        public void OnSMoCoPing(RoveCommCallback<ushort> handler) { _service.On(8104, handler); }
    }

    public class Science
    {
        private RoveCommService _service;
        private static string _ip = "192.168.2.108";

        internal Science(RoveCommService service)
        {
            _service = service;

            _service.UDP._telemetryFloat[9100] = new float[2];
            _service.UDP._telemetryFloat[9101] = new float[1];
            _service.UDP._telemetryUInt8[9102] = new byte[1];
            _service.UDP._telemetryFloat[9103] = new float[2];
            _service.UDP._telemetryUInt16[9104] = new ushort[1];
            _service.UDP._telemetryFloat[9105] = new float[1];
            _service.UDP._telemetryUInt16[9106] = new ushort[2];
        }
        /// <summary>
        /// [0: Disabled, 1: Enabled]
        /// </summary>
        /// <param name="Data0"></param>
        public void WatchdogMode(byte Data0)
        {
            _service.SendBG(9000, [Data0], _ip);
        }

        /// <summary>
        /// [ScienceGantry, AugerGantry] (-32768 - 32767) -> (-100% - 100%)
        /// </summary>
        /// <param name="ScienceGantry"></param>
        /// <param name="AugerGantry"></param>
        public void GantrySpeed(short ScienceGantry, short AugerGantry)
        {
            _service.SendBG(9001, [ScienceGantry, AugerGantry], _ip);
        }

        /// <summary>
        /// [ScienceGantry+, ScienceGantry-, AugerGantry+, AugerGantry-] (bitmask override enabled, LSB -> MSB)
        /// </summary>
        /// <param name="Data0"></param>
        public void LimitSwitchOverride(byte Data0)
        {
            _service.SendBG(9002, [Data0], _ip);
        }

        /// <summary>
        /// [ScienceGantry, AugerGantry] (bitmask start calibration, LSB -> MSB)
        /// </summary>
        /// <param name="Data0"></param>
        public void CalibrateGantry(byte Data0)
        {
            _service.SendBG(9003, [Data0], _ip);
        }

        /// <summary>
        /// [Speed] (-32768 - 32767) -> (-100% - 100%)
        /// </summary>
        /// <param name="Speed"></param>
        public void SetAugerSpeed(short Speed)
        {
            _service.SendBG(9004, [Speed], _ip);
        }

        /// <summary>
        /// [State] (Enum AFLEDState)
        /// </summary>
        /// <param name="State"></param>
        public void AutofluorescenceLED(byte State)
        {
            _service.SendBG(9005, [State], _ip);
        }

        /// <summary>
        /// [Servo1, Servo2] (0 - 255)
        /// </summary>
        /// <param name="Servo1"></param>
        /// <param name="Servo2"></param>
        public void SoilDistributionServoPosition(byte Servo1, byte Servo2)
        {
            _service.SendBG(9006, [Servo1, Servo2], _ip);
        }

        /// <summary>
        /// [Servo1, Servo2] (0 - 255)
        /// </summary>
        /// <param name="Servo1"></param>
        /// <param name="Servo2"></param>
        public void ChemicalWashServoPosition(byte Servo1, byte Servo2)
        {
            _service.SendBG(9007, [Servo1, Servo2], _ip);
        }

        /// <summary>
        /// [Pan, Tilt] (deg)
        /// </summary>
        /// <param name="Pan"></param>
        /// <param name="Tilt"></param>
        public void GimbalIncrement(sbyte Pan, sbyte Tilt)
        {
            _service.SendBG(9008, [Pan, Tilt], _ip);
        }

        /// <summary>
        /// [0: None, 1: Amp1, 2: Amp2, 3: Amp3]
        /// </summary>
        /// <param name="Data0"></param>
        public void UVVisAmplification(byte Data0)
        {
            _service.SendBG(9009, [Data0], _ip);
        }

        /// <summary>
        /// [0: Disabled, 1: Enabled]
        /// </summary>
        /// <param name="Data0"></param>
        public void UVVisLEDMode(byte Data0)
        {
            _service.SendBG(9010, [Data0], _ip);
        }

        /// <summary>
        /// Request UV Vis reading of chemical absorbance
        /// </summary>
        public void UVVisReadingRequest()
        {
            _service.SendBG<byte>(9011, [], _ip);
        }

        public float[] Position { get => _service.UDP._telemetryFloat[9100]; }
        public float Position_ScienceGantry { get => _service.UDP._telemetryFloat[9100][0]; }
        public float Position_AugerGantry { get => _service.UDP._telemetryFloat[9100][1]; }
        /// <summary>
        /// [ScienceGantry, AugerGantry] (in, in)
        /// </summary>
        public void OnPosition(RoveCommCallback<float> handler) { _service.On(9100, handler); }

        public float AugerSpeed { get => _service.UDP._telemetryFloat[9101][0]; }
        /// <summary>
        /// [Speed] (rpm)
        /// </summary>
        public void OnAugerSpeed(RoveCommCallback<float> handler) { _service.On(9101, handler); }

        public byte LimitSwitch { get => _service.UDP._telemetryUInt8[9102][0]; }
        /// <summary>
        /// [ScienceGantry+, ScienceGantry-, AugerGantry+, AugerGantry-] (bitmask depressed, LSB -> MSB)
        /// </summary>
        public void OnLimitSwitch(RoveCommCallback<byte> handler) { _service.On(9102, handler); }

        public float[] SensorHubs { get => _service.UDP._telemetryFloat[9103]; }
        public float SensorHubs_Temperature { get => _service.UDP._telemetryFloat[9103][0]; }
        public float SensorHubs_Humidity { get => _service.UDP._telemetryFloat[9103][1]; }
        /// <summary>
        /// [Temperature, Humidity] (C, relative %)
        /// </summary>
        public void OnSensorHubs(RoveCommCallback<float> handler) { _service.On(9103, handler); }

        public ushort UVVisReading { get => _service.UDP._telemetryUInt16[9104][0]; }
        /// <summary>
        /// [Absorption] (0 - 65535) -> (0% - 100%)
        /// </summary>
        public void OnUVVisReading(RoveCommCallback<ushort> handler) { _service.On(9104, handler); }

        public float AugerCurrent { get => _service.UDP._telemetryFloat[9105][0]; }
        /// <summary>
        /// [Current] (A)
        /// </summary>
        public void OnAugerCurrent(RoveCommCallback<float> handler) { _service.On(9105, handler); }

        public ushort[] SMoCoPing { get => _service.UDP._telemetryUInt16[9106]; }
        public ushort SMoCoPing_ScienceGantry { get => _service.UDP._telemetryUInt16[9106][0]; }
        public ushort SMoCoPing_AugerGantry { get => _service.UDP._telemetryUInt16[9106][1]; }
        /// <summary>
        /// [ScienceGantry, AugerGantry] (ping time ms)
        /// </summary>
        public void OnSMoCoPing(RoveCommCallback<ushort> handler) { _service.On(9106, handler); }

        public enum AFLEDState
        {
            OFF = 0,
            WHITE = 1,
            UV = 2,
        }
    }

    public class Autonomy
    {
        private RoveCommService _service;
        private static string _ip = "192.168.3.100";

        internal Autonomy(RoveCommService service)
        {
            _service = service;

            _service.UDP._telemetryUInt8[11100] = new byte[1];
            _service.UDP._telemetryUInt8[11101] = new byte[1];
            _service.UDP._telemetryUInt32[11103] = new uint[2];
            _service.UDP._telemetryDouble[11104] = new double[1000];
            _service.UDP._telemetryDouble[11105] = new double[1];
        }
        /// <summary>
        /// Start Autonomy_Software
        /// </summary>
        /// <param name="Data0"></param>
        public void StartAutonomy(byte Data0)
        {
            _service.SendBG(11000, [Data0], _ip);
        }

        /// <summary>
        /// Return Autonomy_Software to Idle state
        /// </summary>
        /// <param name="Data0"></param>
        public void DisableAutonomy(byte Data0)
        {
            _service.SendBG(11001, [Data0], _ip);
        }

        /// <summary>
        /// [Lat, Lon, AUTONOMYWAYPOINTTYPES]
        /// </summary>
        /// <param name="Lat"></param>
        /// <param name="Lon"></param>
        /// <param name="AUTONOMYWAYPOINTTYPES"></param>
        public void AddPositionLeg(double Lat, double Lon, double AUTONOMYWAYPOINTTYPES)
        {
            _service.SendBG(11002, [Lat, Lon, AUTONOMYWAYPOINTTYPES], _ip);
        }

        /// <summary>
        /// [Lat, Lon, AUTONOMYWAYPOINTTYPES, MarkerRadius (meters)]
        /// </summary>
        /// <param name="Lat"></param>
        /// <param name="Lon"></param>
        /// <param name="AUTONOMYWAYPOINTTYPES"></param>
        /// <param name="MarkerRadius"></param>
        public void AddMarkerLeg(double Lat, double Lon, double AUTONOMYWAYPOINTTYPES, double MarkerRadius)
        {
            _service.SendBG(11003, [Lat, Lon, AUTONOMYWAYPOINTTYPES, MarkerRadius], _ip);
        }

        /// <summary>
        /// [Lat, Lon, AUTONOMYWAYPOINTTYPES, ObjectRadius (meters)]
        /// </summary>
        /// <param name="Lat"></param>
        /// <param name="Lon"></param>
        /// <param name="AUTONOMYWAYPOINTTYPES"></param>
        /// <param name="ObjectRadius"></param>
        public void AddObjectLeg(double Lat, double Lon, double AUTONOMYWAYPOINTTYPES, double ObjectRadius)
        {
            _service.SendBG(11004, [Lat, Lon, AUTONOMYWAYPOINTTYPES, ObjectRadius], _ip);
        }

        /// <summary>
        /// Clear queued positions, markers, and objects waypoints.
        /// </summary>
        /// <param name="Data0"></param>
        public void ClearWaypoints(byte Data0)
        {
            _service.SendBG(11005, [Data0], _ip);
        }

        /// <summary>
        /// A multiplier from 0.0 to 1.0 that will scale the max power effort of Autonomy.
        /// </summary>
        /// <param name="Data0"></param>
        public void SetMaxSpeed(float Data0)
        {
            _service.SendBG(11006, [Data0], _ip);
        }

        /// <summary>
        /// A multiplier from 0.0 to 1.0 that will filter points from the traversability map. Higher values will result in more conservative pathing.
        /// </summary>
        /// <param name="Data0"></param>
        public void SetMinTravScore(float Data0)
        {
            _service.SendBG(11007, [Data0], _ip);
        }

        /// <summary>
        /// A multiplier from 0.0 to 1.0 that will bias the pathing algorithm towards shorter paths (lower values) or safer paths (higher values).
        /// </summary>
        /// <param name="Data0"></param>
        public void SetBetaBias(float Data0)
        {
            _service.SendBG(11008, [Data0], _ip);
        }

        /// <summary>
        /// [Enum (AUTONOMYLOG), Enum (AUTONOMYLOG), Enum (AUTONOMYLOG)] {Console, File, RoveComm}
        /// </summary>
        /// <param name="Enum0"></param>
        /// <param name="Enum1"></param>
        /// <param name="Enum2"></param>
        public void SetLoggingLevels(byte Enum0, byte Enum1, byte Enum2)
        {
            _service.SendBG(11009, [Enum0, Enum1, Enum2], _ip);
        }

        /// <summary>
        /// [Lat, Lon, ObstacleRadius (meters)]
        /// </summary>
        /// <param name="Lat"></param>
        /// <param name="Lon"></param>
        /// <param name="ObstacleRadius"></param>
        public void AddObstacle(double Lat, double Lon, double ObstacleRadius)
        {
            _service.SendBG(11010, [Lat, Lon, ObstacleRadius], _ip);
        }

        /// <summary>
        /// Clear queued permanent obstacles.
        /// </summary>
        /// <param name="Data0"></param>
        public void ClearObstacles(byte Data0)
        {
            _service.SendBG(11011, [Data0], _ip);
        }

        /// <summary>
        /// [Motor Power] (-1.0 - 1.0)
        /// </summary>
        /// <param name="MotorPower"></param>
        public void DriveClawAxis(float MotorPower)
        {
            _service.SendBG(11012, [MotorPower], _ip);
        }

        /// <summary>
        /// [Motor Power] (-1.0 - 1.0)
        /// </summary>
        /// <param name="MotorPower"></param>
        public void DriveClawEndEffector(float MotorPower)
        {
            _service.SendBG(11013, [MotorPower], _ip);
        }

        /// <summary>
        /// Boot Autonomy binary
        /// </summary>
        /// <param name="Data0"></param>
        public void BootAutonomy(byte Data0)
        {
            _service.SendBG(11014, [Data0], _ip);
        }

        public byte CurrentState { get => _service.UDP._telemetryUInt8[11100][0]; }
        /// <summary>
        /// [State] (AUTONOMYSTATE)
        /// </summary>
        public void OnCurrentState(RoveCommCallback<byte> handler) { _service.On(11100, handler); }

        public byte StateDisplay { get => _service.UDP._telemetryUInt8[11101][0]; }
        /// <summary>
        /// [State] (0: Teleop 1: Autonomy 2: Reached Goal)
        /// </summary>
        public void OnStateDisplay(RoveCommCallback<byte> handler) { _service.On(11101, handler); }

        public uint[] ThreadFPS { get => _service.UDP._telemetryUInt32[11103]; }
        public uint ThreadFPS_Thread { get => _service.UDP._telemetryUInt32[11103][0]; }
        public uint ThreadFPS_FPS { get => _service.UDP._telemetryUInt32[11103][1]; }
        /// <summary>
        /// [Thread, FPS] (AUTONOMYTHREADS, fps)
        /// </summary>
        public void OnThreadFPS(RoveCommCallback<uint> handler) { _service.On(11103, handler); }

        public double[] PathWaypoints { get => _service.UDP._telemetryDouble[11104]; }
        /// <summary>
        /// [Lat, Lon, Lat, Lon, ...] (deg, deg, deg, deg, ...)
        /// </summary>
        public void OnPathWaypoints(RoveCommCallback<double> handler) { _service.On(11104, handler); }

        public double TimeRemaining { get => _service.UDP._telemetryDouble[11105][0]; }
        /// <summary>
        /// [EstimatedTimeToGoal] (s)
        /// </summary>
        public void OnTimeRemaining(RoveCommCallback<double> handler) { _service.On(11105, handler); }

        public enum AUTONOMYSTATE
        {
            Idle = 0,
            Navigating = 1,
            SearchPattern = 2,
            ApproachingMarker = 3,
            ApproachingObject = 4,
            VerifyingGPS = 5,
            VerifyingMarker = 6,
            VerifyingObject = 7,
            Reversing = 8,
            Stuck = 9,
        }
        public enum AUTONOMYLOG
        {
            TraceL3 = 0,
            TraceL2 = 1,
            TraceL1 = 2,
            Debug = 3,
            Info = 4,
            Notice = 5,
            Warning = 6,
            Error = 7,
            Critical = 8,
        }
        public enum AUTONOMYTHREADS
        {
            NotSet = 0,
            MainProcess = 1,
            MainCam = 2,
            RearCam = 3,
            TagDetector = 4,
            ObjectDetector = 5,
            StateMachine = 6,
            RoveCommUDP = 7,
            RoveCommTCP = 8,
        }
        public enum AUTONOMYWAYPOINTTYPES
        {
            ContinuousNavigate = -99,
            RockPick = -4,
            WaterBottle = -3,
            Mallet = -2,
            Any = -1,
            Tag0 = 0,
            Tag1 = 1,
            Tag2 = 2,
            Tag3 = 3,
        }
    }

    public class Camera1
    {
        private RoveCommService _service;
        private static string _ip = "192.168.4.100";

        internal Camera1(RoveCommService service)
        {
            _service = service;

            _service.UDP._telemetryUInt8[12100] = new byte[2];
            _service.UDP._telemetryUInt8[12102] = new byte[7];
        }
        /// <summary>
        /// [Camera, Restart]
        /// </summary>
        /// <param name="Camera"></param>
        /// <param name="Restart"></param>
        public void TakePicture(byte Camera, byte Restart)
        {
            _service.SendBG(12000, [Camera, Restart], _ip);
        }

        /// <summary>
        /// [Camera, Restart]
        /// </summary>
        /// <param name="Camera"></param>
        /// <param name="Restart"></param>
        public void ToggleStream(byte Camera, byte Restart)
        {
            _service.SendBG(12001, [Camera, Restart], _ip);
        }

        /// <summary>
        /// [Arguments] (0x1f delimited, 0x00 terminated list with maximum length of 16383 characters for RPi-Camera/config.toml/ffmpeg_arguments, first byte is camera index. See RPI-Camera/config.toml for substitutions)
        /// </summary>
        /// <param name="Data"></param>

        public void SetFFMPEGArguments(char[] Data)
        {
            _service.SendBG(12002, Data, _ip);
        }

        /// <summary>
        /// [Arguments] (0x1f delimited, 0x00 terminated list with maximum length of 16383 characters for RPi-Camera/config.toml/picture_arguments, first byte is camera index. See RPI-Camera/config.toml for substitutions)
        /// </summary>
        /// <param name="Data"></param>

        public void SetPictureArguments(char[] Data)
        {
            _service.SendBG(12003, Data, _ip);
        }

        /// <summary>
        /// [Command] (0x1f delimited, 0x00 terminated list of commands, first byte is camera index)
        /// </summary>
        /// <param name="Data"></param>

        public void ZMQCommands(char[] Data)
        {
            _service.SendBG(12004, Data, _ip);
        }

        /// <summary>
        /// [Command] (0x00 terminated argument passed to v4l2-ctl --set-ctrl, first byte is camera index)
        /// </summary>
        /// <param name="Data"></param>

        public void V4L2SetControls(char[] Data)
        {
            _service.SendBG(12005, Data, _ip);
        }

        public byte[] AvailableCameras { get => _service.UDP._telemetryUInt8[12100]; }
        public byte AvailableCameras_Connected { get => _service.UDP._telemetryUInt8[12100][0]; }
        public byte AvailableCameras_Streaming { get => _service.UDP._telemetryUInt8[12100][1]; }
        /// <summary>
        /// [Connected, Streaming] (bitmask indexes, bitmask indexes)
        /// </summary>
        public void OnAvailableCameras(RoveCommCallback<byte> handler) { _service.On(12100, handler); }

        /// <summary>
        /// Picture has been taken.
        /// </summary>
        public void OnPictureTaken(RoveCommCallback<byte> handler) { _service.On(12101, handler); }

        public byte[] Utilization { get => _service.UDP._telemetryUInt8[12102]; }
        public byte Utilization_cpu0 { get => _service.UDP._telemetryUInt8[12102][0]; }
        public byte Utilization_cpu1 { get => _service.UDP._telemetryUInt8[12102][1]; }
        public byte Utilization_cpu2 { get => _service.UDP._telemetryUInt8[12102][2]; }
        public byte Utilization_cpu3 { get => _service.UDP._telemetryUInt8[12102][3]; }
        public byte Utilization_mem { get => _service.UDP._telemetryUInt8[12102][4]; }
        public byte Utilization_storage { get => _service.UDP._telemetryUInt8[12102][5]; }
        public byte Utilization_temp { get => _service.UDP._telemetryUInt8[12102][6]; }
        /// <summary>
        /// [cpu0, cpu1, cpu2, cpu3, mem, storage, temp] (% usage, % usage, % usage, % usage, % usage, C)
        /// </summary>
        public void OnUtilization(RoveCommCallback<byte> handler) { _service.On(12102, handler); }
    }

    public class Camera2
    {
        private RoveCommService _service;
        private static string _ip = "192.168.4.101";

        internal Camera2(RoveCommService service)
        {
            _service = service;

            _service.UDP._telemetryUInt8[13100] = new byte[2];
            _service.UDP._telemetryUInt8[13102] = new byte[7];
        }
        /// <summary>
        /// [Camera, Restart]
        /// </summary>
        /// <param name="Camera"></param>
        /// <param name="Restart"></param>
        public void TakePicture(byte Camera, byte Restart)
        {
            _service.SendBG(13000, [Camera, Restart], _ip);
        }

        /// <summary>
        /// [Camera, Restart]
        /// </summary>
        /// <param name="Camera"></param>
        /// <param name="Restart"></param>
        public void ToggleStream(byte Camera, byte Restart)
        {
            _service.SendBG(13001, [Camera, Restart], _ip);
        }

        /// <summary>
        /// [Arguments] (0x1f delimited, 0x00 terminated list with maximum length of 16383 characters for RPi-Camera/config.toml/ffmpeg_arguments, first byte is camera index. See RPI-Camera/config.toml for substitutions)
        /// </summary>
        /// <param name="Data"></param>

        public void SetFFMPEGArguments(char[] Data)
        {
            _service.SendBG(13002, Data, _ip);
        }

        /// <summary>
        /// [Arguments] (0x1f delimited, 0x00 terminated list with maximum length of 16383 characters for RPi-Camera/config.toml/picture_arguments, first byte is camera index. See RPI-Camera/config.toml for substitutions)
        /// </summary>
        /// <param name="Data"></param>

        public void SetPictureArguments(char[] Data)
        {
            _service.SendBG(13003, Data, _ip);
        }

        /// <summary>
        /// [Command] (0x1f delimited, 0x00 terminated list of commands, first byte is camera index)
        /// </summary>
        /// <param name="Data"></param>

        public void ZMQCommands(char[] Data)
        {
            _service.SendBG(13004, Data, _ip);
        }

        /// <summary>
        /// [Command] (0x00 terminated argument passed to v4l2-ctl --set-ctrl, first byte is camera index)
        /// </summary>
        /// <param name="Data"></param>

        public void V4L2SetControls(char[] Data)
        {
            _service.SendBG(13005, Data, _ip);
        }

        public byte[] AvailableCameras { get => _service.UDP._telemetryUInt8[13100]; }
        public byte AvailableCameras_Connected { get => _service.UDP._telemetryUInt8[13100][0]; }
        public byte AvailableCameras_Streaming { get => _service.UDP._telemetryUInt8[13100][1]; }
        /// <summary>
        /// [Connected, Streaming] (bitmask indexes, bitmask indexes)
        /// </summary>
        public void OnAvailableCameras(RoveCommCallback<byte> handler) { _service.On(13100, handler); }

        /// <summary>
        /// Picture has been taken.
        /// </summary>
        public void OnPictureTaken(RoveCommCallback<byte> handler) { _service.On(13101, handler); }

        public byte[] Utilization { get => _service.UDP._telemetryUInt8[13102]; }
        public byte Utilization_cpu0 { get => _service.UDP._telemetryUInt8[13102][0]; }
        public byte Utilization_cpu1 { get => _service.UDP._telemetryUInt8[13102][1]; }
        public byte Utilization_cpu2 { get => _service.UDP._telemetryUInt8[13102][2]; }
        public byte Utilization_cpu3 { get => _service.UDP._telemetryUInt8[13102][3]; }
        public byte Utilization_mem { get => _service.UDP._telemetryUInt8[13102][4]; }
        public byte Utilization_storage { get => _service.UDP._telemetryUInt8[13102][5]; }
        public byte Utilization_temp { get => _service.UDP._telemetryUInt8[13102][6]; }
        /// <summary>
        /// [cpu0, cpu1, cpu2, cpu3, mem, storage, temp] (% usage, % usage, % usage, % usage, % usage, C)
        /// </summary>
        public void OnUtilization(RoveCommCallback<byte> handler) { _service.On(13102, handler); }
    }

    public class CameraServer
    {
        private RoveCommService _service;
        private static string _ip = "192.168.4.102";

        internal CameraServer(RoveCommService service)
        {
            _service = service;

            _service.UDP._telemetryUInt8[14100] = new byte[1];
            _service.UDP._telemetryUInt8[14101] = new byte[4];
            _service.UDP._telemetryUInt8[14200] = new byte[1];
        }
        /// <summary>
        /// [Camera]
        /// </summary>
        /// <param name="Camera"></param>
        public void TakePhoto(byte Camera)
        {
            _service.SendBG(14000, [Camera], _ip);
        }

        /// <summary>
        /// [Camera]
        /// </summary>
        /// <param name="Camera"></param>
        public void TakePano(byte Camera)
        {
            _service.SendBG(14001, [Camera], _ip);
        }

        /// <summary>
        /// [Camera, Action] (id, 0: Shutdown 1: Startup 2: Restart)
        /// </summary>
        /// <param name="Camera"></param>
        /// <param name="Action"></param>
        public void ToggleStream(byte Camera, byte Action)
        {
            _service.SendBG(14002, [Camera, Action], _ip);
        }

        /// <summary>
        /// [Arguments] (0x1f delimited, 0x00 terminated list with maximum length of 16383 characters for RPi-Camera/config.toml/ffmpeg_arguments, first byte is camera index. See RPI-Camera/config.toml for substitutions)
        /// </summary>
        /// <param name="Data"></param>

        public void SetStreamBinaryArguments(char[] Data)
        {
            _service.SendBG(14011, Data, _ip);
        }

        /// <summary>
        /// [Arguments] (0x1f delimited, 0x00 terminated list with maximum length of 16383 characters for RPi-Camera/config.toml/picture_arguments, first byte is camera index. See RPI-Camera/config.toml for substitutions)
        /// </summary>
        /// <param name="Data"></param>

        public void SetPictureArguments(char[] Data)
        {
            _service.SendBG(14012, Data, _ip);
        }

        public byte AvailableCameras { get => _service.UDP._telemetryUInt8[14100][0]; }
        /// <summary>
        /// [Camera0, Camera1, Camera2, Camera3, Camera4, Camera5, Camera6, Camera7] (bitmask able to stream)
        /// </summary>
        public void OnAvailableCameras(RoveCommCallback<byte> handler) { _service.On(14100, handler); }

        public byte[] StreamingCameras { get => _service.UDP._telemetryUInt8[14101]; }
        public byte StreamingCameras_Port0 { get => _service.UDP._telemetryUInt8[14101][0]; }
        public byte StreamingCameras_Port1 { get => _service.UDP._telemetryUInt8[14101][1]; }
        public byte StreamingCameras_Port2 { get => _service.UDP._telemetryUInt8[14101][2]; }
        public byte StreamingCameras_Port3 { get => _service.UDP._telemetryUInt8[14101][3]; }
        /// <summary>
        /// [Port0, Port1, Port2, Port3] (currently streaming on each port)
        /// </summary>
        public void OnStreamingCameras(RoveCommCallback<byte> handler) { _service.On(14101, handler); }

        /// <summary>
        /// Picture has been taken
        /// </summary>
        public void OnPictureTaken(RoveCommCallback<byte> handler) { _service.On(14102, handler); }

        public byte CameraUnavailable { get => _service.UDP._telemetryUInt8[14200][0]; }
        /// <summary>
        /// [Camera] (id) Camera has errored and stopped streaming
        /// </summary>
        public void OnCameraUnavailable(RoveCommCallback<byte> handler) { _service.On(14200, handler); }
    }

    public class RoveSoSimulator
    {
        private RoveCommService _service;

        internal RoveSoSimulator(RoveCommService service)
        {
            _service = service;

            _service.UDP._telemetryDouble[18100] = new double[10];
        }
        public double[] IMU { get => _service.UDP._telemetryDouble[18100]; }
        public double IMU_AccelX { get => _service.UDP._telemetryDouble[18100][0]; }
        public double IMU_AccelY { get => _service.UDP._telemetryDouble[18100][1]; }
        public double IMU_AccelZ { get => _service.UDP._telemetryDouble[18100][2]; }
        public double IMU_GyroX { get => _service.UDP._telemetryDouble[18100][3]; }
        public double IMU_GyroY { get => _service.UDP._telemetryDouble[18100][4]; }
        public double IMU_GyroZ { get => _service.UDP._telemetryDouble[18100][5]; }
        public double IMU_QuatX { get => _service.UDP._telemetryDouble[18100][6]; }
        public double IMU_QuatY { get => _service.UDP._telemetryDouble[18100][7]; }
        public double IMU_QuatZ { get => _service.UDP._telemetryDouble[18100][8]; }
        public double IMU_QuatW { get => _service.UDP._telemetryDouble[18100][9]; }
        /// <summary>
        /// [Accel X, Accel Y, Accel Z, Gyro X, Gyro Y, Gyro Z, Quat X, Quat Y, Quat Z, Quat W]
        /// </summary>
        public void OnIMU(RoveCommCallback<double> handler) { _service.On(18100, handler); }
    }
}
