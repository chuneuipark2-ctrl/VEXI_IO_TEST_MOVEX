namespace VEXI
{
    public static class ClientApp
    {
#if VEXI_CLIENT_RTV
        public const byte FixedDeviceType = ConstClass.TYPE_RTV;
        public const string FixedDeviceTypeName = "RTV";
#elif VEXI_CLIENT_EMS
        public const byte FixedDeviceType = ConstClass.TYPE_EMS;
        public const string FixedDeviceTypeName = "EMS";
#elif VEXI_CLIENT_SRM
        public const byte FixedDeviceType = ConstClass.TYPE_SRM;
        public const string FixedDeviceTypeName = "SRM";
#else
        public const byte FixedDeviceType = 0;
        public const string FixedDeviceTypeName = null;
#endif

        public static bool IsDeviceTypeLocked
        {
            get
            {
#if VEXI_CLIENT_RTV || VEXI_CLIENT_EMS || VEXI_CLIENT_SRM
                return true;
#else
                return false;
#endif
            }
        }

        public static string ApplicationTitle
        {
            get
            {
                if (string.IsNullOrEmpty(FixedDeviceTypeName))
                    return "VEXI IO TEST";
                return FixedDeviceTypeName + " IO TEST";
            }
        }

        public static string FormatSelectDeviceLabel(int deviceId)
        {
            if (string.IsNullOrEmpty(FixedDeviceTypeName))
                return "선택장치 : ----";
            return "선택장치 : " + FixedDeviceTypeName + " " + deviceId.ToString();
        }

        public static string GetDeviceTypeDisplayName(byte deviceType)
        {
            switch (deviceType)
            {
                case ConstClass.TYPE_SRM: return "SRM";
                case ConstClass.TYPE_RTV: return "RTV";
                case ConstClass.TYPE_EMS: return "EMS";
                default:
                    if (IsDeviceTypeLocked && deviceType == FixedDeviceType)
                        return FixedDeviceTypeName;
                    return string.Format("{0:X2}", deviceType);
            }
        }

        public static byte GetUiDeviceType(byte rxDestDevType, byte selectDestDevType)
        {
            if (IsDeviceTypeLocked)
                return FixedDeviceType;

            if (rxDestDevType == ConstClass.TYPE_SRM ||
                rxDestDevType == ConstClass.TYPE_RTV ||
                rxDestDevType == ConstClass.TYPE_EMS)
            {
                return rxDestDevType;
            }

            return selectDestDevType;
        }
    }
}
