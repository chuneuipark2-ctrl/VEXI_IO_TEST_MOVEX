using System;

namespace VEXI
{
    public static class RtvPhysicalIoClass
    {
        public const int MaxEthercatSlotCount = 10;
        public const int McuSlotIndex = 0;

        public const byte BoardTypeNone = 0;
        public const byte BoardTypeMxDio10X = 1;
        public const byte BoardTypeMxDio20X = 2;
        public const byte BoardTypeMxDio30X = 3;
        public const byte BoardTypeMxRly10X = 4;
        public const byte BoardTypeMxExt10X = 5;
        public const byte BoardTypeGxMd1611 = 6;
        public const byte BoardTypeGxId1618 = 7;
        public const byte BoardTypeGxId3218 = 8;
        public const byte BoardTypeGxEc0211 = 9;
        public const byte BoardTypeGxMd1612 = 10;
        public const byte BoardTypeNotDefine = 255;

        private enum PhyIoProfile
        {
            Rtv = 0,
            Srm = 1,
            Ems = 2
        }

        private static readonly byte[][] VexiSlotBoardTypeOverride =
        {
            new byte[MaxEthercatSlotCount + 1],
            new byte[MaxEthercatSlotCount + 1],
            new byte[MaxEthercatSlotCount + 1]
        };

        private static readonly bool[][] VexiSlotForceEnable =
        {
            new bool[MaxEthercatSlotCount + 1],
            new bool[MaxEthercatSlotCount + 1],
            new bool[MaxEthercatSlotCount + 1]
        };

        public static void LoadDisplayOverrides(string iniFilePath)
        {
            LoadProfileOverrides(iniFilePath, PhyIoProfile.Rtv, "RTV_PHY_IO");
            LoadProfileOverrides(iniFilePath, PhyIoProfile.Srm, "SRM_PHY_IO");
            LoadProfileOverrides(iniFilePath, PhyIoProfile.Ems, "EMS_PHY_IO");
        }

        private static void LoadProfileOverrides(string iniFilePath, PhyIoProfile profile, string iniSection)
        {
            int profileIndex = (int)profile;

            for (int slot = 0; slot <= MaxEthercatSlotCount; slot++)
            {
                VexiSlotBoardTypeOverride[profileIndex][slot] = 0;
                VexiSlotForceEnable[profileIndex][slot] = false;
            }

            if (string.IsNullOrEmpty(iniFilePath))
                return;

            for (int slot = 0; slot <= MaxEthercatSlotCount; slot++)
            {
                string keyType = string.Format("Slot{0}_BoardType", slot);
                string keyEnable = string.Format("Slot{0}_Enable", slot);
                VexiSlotBoardTypeOverride[profileIndex][slot] =
                    (byte)IniControl.ReadInteger(iniFilePath, iniSection, keyType, 0);
                VexiSlotForceEnable[profileIndex][slot] =
                    IniControl.ReadInteger(iniFilePath, iniSection, keyEnable, 0) != 0;
            }
        }

        public static byte GetVexiOverrideBoardType(int slotIndex)
        {
            return GetVexiOverrideBoardType(slotIndex, PhyIoProfile.Rtv);
        }

        public static byte GetVexiOverrideBoardTypeSrm(int slotIndex)
        {
            return GetVexiOverrideBoardType(slotIndex, PhyIoProfile.Srm);
        }

        public static byte GetVexiOverrideBoardTypeEms(int slotIndex)
        {
            return GetVexiOverrideBoardType(slotIndex, PhyIoProfile.Ems);
        }

        private static byte GetVexiOverrideBoardType(int slotIndex, PhyIoProfile profile)
        {
            if (slotIndex < 0 || slotIndex > MaxEthercatSlotCount)
                return 0;
            return VexiSlotBoardTypeOverride[(int)profile][slotIndex];
        }

        public static bool IsVexiSlotForceEnabled(int slotIndex)
        {
            return IsVexiSlotForceEnabled(slotIndex, PhyIoProfile.Rtv);
        }

        public static bool IsVexiSlotForceEnabledSrm(int slotIndex)
        {
            return IsVexiSlotForceEnabled(slotIndex, PhyIoProfile.Srm);
        }

        public static bool IsVexiSlotForceEnabledEms(int slotIndex)
        {
            return IsVexiSlotForceEnabled(slotIndex, PhyIoProfile.Ems);
        }

        private static bool IsVexiSlotForceEnabled(int slotIndex, PhyIoProfile profile)
        {
            if (slotIndex < 0 || slotIndex > MaxEthercatSlotCount)
                return false;
            return VexiSlotForceEnable[(int)profile][slotIndex];
        }

        public static bool IsKnownBoardType(byte boardType)
        {
            return (boardType >= 1 && boardType <= 10) || boardType == 50;
        }

        private static unsafe byte GetRawBoardTypeFromLayout(
            int slotIndex,
            VEXI_DEFS.REC_Scan_EthercatSlave* scanBase,
            byte* ethercatBoard)
        {
            if (slotIndex < 1 || slotIndex > MaxEthercatSlotCount)
                return 0;

            byte configType = ethercatBoard[slotIndex - 1];
            if (IsKnownBoardType(configType))
                return configType;

            byte scanType = (scanBase + (slotIndex - 1))->BoardType;
            if (IsKnownBoardType(scanType))
                return scanType;

            return 0;
        }

        public static unsafe byte GetRawBoardTypeFromConfig(int slotIndex, ref VEXI_DEFS.RTV_IOConfig ioConfig)
        {
            fixed (VEXI_DEFS.REC_Scan_EthercatSlave* scanPtr = &ioConfig.Scan_EthercatSlave1)
            fixed (byte* boardPtr = ioConfig.EthercatBoard)
            {
                return GetRawBoardTypeFromLayout(slotIndex, scanPtr, boardPtr);
            }
        }

        public static unsafe byte GetRawBoardTypeFromConfig(int slotIndex, ref VEXI_DEFS.SRM_IOConfig ioConfig)
        {
            fixed (VEXI_DEFS.REC_Scan_EthercatSlave* scanPtr = &ioConfig.Scan_EthercatSlave1)
            fixed (byte* boardPtr = ioConfig.EthercatBoard)
            {
                return GetRawBoardTypeFromLayout(slotIndex, scanPtr, boardPtr);
            }
        }

        public static unsafe byte GetRawBoardTypeFromConfig(int slotIndex, ref VEXI_DEFS.EMS_IOConfig ioConfig)
        {
            fixed (VEXI_DEFS.REC_Scan_EthercatSlave* scanPtr = &ioConfig.Scan_EthercatSlave1)
            fixed (byte* boardPtr = ioConfig.EthercatBoard)
            {
                return GetRawBoardTypeFromLayout(slotIndex, scanPtr, boardPtr);
            }
        }

        private static unsafe bool IsSlotDisplayableCore(
            int slotIndex,
            PhyIoProfile profile,
            bool hasIoConfig,
            VEXI_DEFS.REC_Scan_EthercatSlave* scanBase,
            byte* ethercatBoard)
        {
            if (slotIndex == McuSlotIndex)
                return true;

            byte overrideType = GetVexiOverrideBoardType(slotIndex, profile);
            if (overrideType != 0 && overrideType != BoardTypeNotDefine)
                return true;

            if (IsVexiSlotForceEnabled(slotIndex, profile))
                return true;

            if (!hasIoConfig)
                return false;

            return IsKnownBoardType(GetRawBoardTypeFromLayout(slotIndex, scanBase, ethercatBoard));
        }

        public static unsafe bool IsSlotDisplayable(int slotIndex, ref VEXI_DEFS.RTV_IOConfig ioConfig, bool hasIoConfig)
        {
            fixed (VEXI_DEFS.REC_Scan_EthercatSlave* scanPtr = &ioConfig.Scan_EthercatSlave1)
            fixed (byte* boardPtr = ioConfig.EthercatBoard)
            {
                return IsSlotDisplayableCore(slotIndex, PhyIoProfile.Rtv, hasIoConfig, scanPtr, boardPtr);
            }
        }

        public static unsafe bool IsSlotDisplayable(int slotIndex, ref VEXI_DEFS.SRM_IOConfig ioConfig, bool hasIoConfig)
        {
            fixed (VEXI_DEFS.REC_Scan_EthercatSlave* scanPtr = &ioConfig.Scan_EthercatSlave1)
            fixed (byte* boardPtr = ioConfig.EthercatBoard)
            {
                return IsSlotDisplayableCore(slotIndex, PhyIoProfile.Srm, hasIoConfig, scanPtr, boardPtr);
            }
        }

        public static unsafe bool IsSlotDisplayable(int slotIndex, ref VEXI_DEFS.EMS_IOConfig ioConfig, bool hasIoConfig)
        {
            fixed (VEXI_DEFS.REC_Scan_EthercatSlave* scanPtr = &ioConfig.Scan_EthercatSlave1)
            fixed (byte* boardPtr = ioConfig.EthercatBoard)
            {
                return IsSlotDisplayableCore(slotIndex, PhyIoProfile.Ems, hasIoConfig, scanPtr, boardPtr);
            }
        }

        private static unsafe byte GetEffectiveBoardTypeCore(
            int slotIndex,
            PhyIoProfile profile,
            bool hasIoConfig,
            VEXI_DEFS.REC_Scan_EthercatSlave* scanBase,
            byte* ethercatBoard)
        {
            if (slotIndex == McuSlotIndex)
                return BoardTypeNone;

            byte overrideType = GetVexiOverrideBoardType(slotIndex, profile);
            if (overrideType != 0 && overrideType != BoardTypeNotDefine)
                return overrideType;

            if (hasIoConfig && slotIndex >= 1 && slotIndex <= MaxEthercatSlotCount)
            {
                byte configType = GetRawBoardTypeFromLayout(slotIndex, scanBase, ethercatBoard);
                if (IsKnownBoardType(configType))
                    return configType;
            }

            if (IsVexiSlotForceEnabled(slotIndex, profile))
            {
                if (overrideType != 0)
                    return overrideType;
                return BoardTypeGxId1618;
            }

            return BoardTypeNotDefine;
        }

        public static unsafe byte GetEffectiveBoardType(int slotIndex, ref VEXI_DEFS.RTV_IOConfig ioConfig, bool hasIoConfig)
        {
            fixed (VEXI_DEFS.REC_Scan_EthercatSlave* scanPtr = &ioConfig.Scan_EthercatSlave1)
            fixed (byte* boardPtr = ioConfig.EthercatBoard)
            {
                return GetEffectiveBoardTypeCore(slotIndex, PhyIoProfile.Rtv, hasIoConfig, scanPtr, boardPtr);
            }
        }

        public static unsafe byte GetEffectiveBoardType(int slotIndex, ref VEXI_DEFS.SRM_IOConfig ioConfig, bool hasIoConfig)
        {
            fixed (VEXI_DEFS.REC_Scan_EthercatSlave* scanPtr = &ioConfig.Scan_EthercatSlave1)
            fixed (byte* boardPtr = ioConfig.EthercatBoard)
            {
                return GetEffectiveBoardTypeCore(slotIndex, PhyIoProfile.Srm, hasIoConfig, scanPtr, boardPtr);
            }
        }

        public static unsafe byte GetEffectiveBoardType(int slotIndex, ref VEXI_DEFS.EMS_IOConfig ioConfig, bool hasIoConfig)
        {
            fixed (VEXI_DEFS.REC_Scan_EthercatSlave* scanPtr = &ioConfig.Scan_EthercatSlave1)
            fixed (byte* boardPtr = ioConfig.EthercatBoard)
            {
                return GetEffectiveBoardTypeCore(slotIndex, PhyIoProfile.Ems, hasIoConfig, scanPtr, boardPtr);
            }
        }

        public static int GetInputPinCount(byte boardType)
        {
            switch (boardType)
            {
                case BoardTypeNone: return 8;
                case BoardTypeMxDio10X:
                case BoardTypeGxId3218: return 32;
                case BoardTypeMxDio20X:
                case BoardTypeMxDio30X:
                case BoardTypeGxId1618: return 16;
                case BoardTypeMxExt10X:
                case BoardTypeGxMd1611:
                case BoardTypeGxMd1612: return 8;
                case BoardTypeMxRly10X:
                case BoardTypeGxEc0211: return 0;
                default: return 0;
            }
        }

        public static int GetOutputPinCount(byte boardType)
        {
            switch (boardType)
            {
                case BoardTypeNone: return 8;
                case BoardTypeMxDio10X:
                case BoardTypeGxId3218: return 32;
                case BoardTypeMxDio20X:
                case BoardTypeMxDio30X:
                case BoardTypeMxRly10X:
                case BoardTypeGxId1618: return 16;
                case BoardTypeMxExt10X:
                case BoardTypeGxMd1611:
                case BoardTypeGxMd1612: return 8;
                case BoardTypeGxEc0211: return 0;
                default: return 0;
            }
        }

        public static string GetBoardTypeName(byte boardType)
        {
            switch (boardType)
            {
                case BoardTypeNone: return "MCU";
                case BoardTypeMxDio10X: return "MX-DIO-10X";
                case BoardTypeMxDio20X: return "MX-DIO-20X";
                case BoardTypeMxDio30X: return "MX-DIO-30X";
                case BoardTypeMxRly10X: return "MX-RLY-10X";
                case BoardTypeMxExt10X: return "MX-EXT-10X";
                case BoardTypeGxMd1611: return "GX-MD1611";
                case BoardTypeGxId1618: return "GX-ID1618";
                case BoardTypeGxId3218: return "GX-ID3218";
                case BoardTypeGxEc0211: return "GX-EC0211";
                case BoardTypeGxMd1612: return "GX-MD1612";
                case BoardTypeNotDefine: return "Not Define";
                default: return string.Format("Type{0}", boardType);
            }
        }

        public static string FormatPhysicalPinTitle(int slotIndex, int pinIndex, bool isInput)
        {
            string axis = isInput ? "X" : "Y";
            string pinText = string.Format("{0}{1:00}", axis, pinIndex);
            if (slotIndex == McuSlotIndex)
                return string.Format("MCU {0}", pinText);
            return string.Format("EC#{0} {1}", slotIndex, pinText);
        }

        public static string GetSlotDisplayName(int slotIndex, byte boardType)
        {
            if (slotIndex == McuSlotIndex)
                return "MCU";
            return string.Format("EC#{0} ({1})", slotIndex, GetBoardTypeName(boardType));
        }

        public static unsafe bool TryFindMappedDiSignal(int slotIndex, int pinIndex, ref VEXI_DEFS.RTV_IOConfig ioConfig, out int signalIndex, out string signalName)
        {
            signalIndex = -1;
            signalName = "";
            byte targetId = (byte)slotIndex;
            int diCount = ConstClass.RTV_DI_Names.GetLength(0);

            fixed (VEXI_DEFS.REC_DIConfig* cfgPtr = &ioConfig.DIConfig_1)
            {
                for (int i = 0; i < diCount; i++)
                {
                    if ((cfgPtr + i)->EthercatID == 255)
                        continue;
                    if ((cfgPtr + i)->EthercatID != targetId)
                        continue;
                    if ((cfgPtr + i)->Pin != pinIndex)
                        continue;

                    signalIndex = i;
                    signalName = ConstClass.RTV_DI_Names[i, 0];
                    return true;
                }
            }

            return false;
        }

        public static unsafe bool TryFindMappedDiSignal(int slotIndex, int pinIndex, ref VEXI_DEFS.SRM_IOConfig ioConfig, out int signalIndex, out string signalName, out bool isSecondTable)
        {
            signalIndex = -1;
            signalName = "";
            isSecondTable = false;
            byte targetId = (byte)slotIndex;

            fixed (VEXI_DEFS.REC_DIConfig* cfgPtr = &ioConfig.DIConfig_1)
            {
                int diCount1 = ConstClass.SRM_DI_Names_1.GetLength(0);
                for (int i = 0; i < diCount1; i++)
                {
                    if ((cfgPtr + i)->EthercatID == 255)
                        continue;
                    if ((cfgPtr + i)->EthercatID != targetId)
                        continue;
                    if ((cfgPtr + i)->Pin != pinIndex)
                        continue;

                    signalIndex = i;
                    signalName = ConstClass.SRM_DI_Names_1[i, 0];
                    return true;
                }
            }

            fixed (VEXI_DEFS.REC_DIConfig* cfgPtr = &ioConfig.DIConfig_123)
            {
                int diCount2 = ConstClass.SRM_DI_Names_2.GetLength(0);
                for (int i = 0; i < diCount2; i++)
                {
                    if ((cfgPtr + i)->EthercatID == 255)
                        continue;
                    if ((cfgPtr + i)->EthercatID != targetId)
                        continue;
                    if ((cfgPtr + i)->Pin != pinIndex)
                        continue;

                    signalIndex = i;
                    signalName = ConstClass.SRM_DI_Names_2[i, 0];
                    isSecondTable = true;
                    return true;
                }
            }

            return false;
        }

        public static unsafe bool TryFindMappedDiSignal(int slotIndex, int pinIndex, ref VEXI_DEFS.EMS_IOConfig ioConfig, out int signalIndex, out string signalName)
        {
            signalIndex = -1;
            signalName = "";
            byte targetId = (byte)slotIndex;
            int diCount = ConstClass.EMS_DI_Names.GetLength(0);

            fixed (VEXI_DEFS.REC_DIConfig* cfgPtr = &ioConfig.DIConfig)
            {
                for (int i = 0; i < diCount; i++)
                {
                    if ((cfgPtr + i)->EthercatID == 255)
                        continue;
                    if ((cfgPtr + i)->EthercatID != targetId)
                        continue;
                    if ((cfgPtr + i)->Pin != pinIndex)
                        continue;

                    signalIndex = i;
                    signalName = ConstClass.EMS_DI_Names[i, 0];
                    return true;
                }
            }

            return false;
        }

        public static unsafe bool TryFindMappedDoSignal(int slotIndex, int pinIndex, ref VEXI_DEFS.RTV_IOConfig ioConfig, out int signalIndex, out string signalName, out bool isSecondTable)
        {
            signalIndex = -1;
            signalName = "";
            isSecondTable = false;
            byte targetId = (byte)slotIndex;
            int doCount1 = ConstClass.RTV_DO_Names_1.GetLength(0);
            int doCount2 = ConstClass.RTV_DO_Names_2.GetLength(0);

            fixed (VEXI_DEFS.REC_DOConfig* cfg1 = &ioConfig.DOConfig_1)
            {
                for (int i = 0; i < doCount1; i++)
                {
                    if ((cfg1 + i)->EthercatID == 255)
                        continue;
                    if ((cfg1 + i)->EthercatID != targetId)
                        continue;
                    if ((cfg1 + i)->Pin != pinIndex)
                        continue;

                    signalIndex = i;
                    signalName = ConstClass.RTV_DO_Names_1[i, 0];
                    return true;
                }
            }

            fixed (VEXI_DEFS.REC_DOConfig* cfg2 = &ioConfig.DOConfig_64)
            {
                for (int i = 0; i < doCount2; i++)
                {
                    if ((cfg2 + i)->EthercatID == 255)
                        continue;
                    if ((cfg2 + i)->EthercatID != targetId)
                        continue;
                    if ((cfg2 + i)->Pin != pinIndex)
                        continue;

                    signalIndex = i;
                    signalName = ConstClass.RTV_DO_Names_2[i, 0];
                    isSecondTable = true;
                    return true;
                }
            }

            return false;
        }

        public static unsafe bool TryFindMappedDoSignal(int slotIndex, int pinIndex, ref VEXI_DEFS.SRM_IOConfig ioConfig, out int signalIndex, out string signalName, out bool isSecondTable)
        {
            signalIndex = -1;
            signalName = "";
            isSecondTable = false;
            byte targetId = (byte)slotIndex;
            int doCount1 = ConstClass.SRM_DO_Names_1.GetLength(0);
            int doCount2 = ConstClass.SRM_DO_Names_2.GetLength(0);

            fixed (VEXI_DEFS.REC_DOConfig* cfg1 = &ioConfig.DOConfig_1)
            {
                for (int i = 0; i < doCount1; i++)
                {
                    if ((cfg1 + i)->EthercatID == 255)
                        continue;
                    if ((cfg1 + i)->EthercatID != targetId)
                        continue;
                    if ((cfg1 + i)->Pin != pinIndex)
                        continue;

                    signalIndex = i;
                    signalName = ConstClass.SRM_DO_Names_1[i, 0];
                    return true;
                }
            }

            fixed (VEXI_DEFS.REC_DOConfig* cfg2 = &ioConfig.DOConfig_44)
            {
                for (int i = 0; i < doCount2; i++)
                {
                    if ((cfg2 + i)->EthercatID == 255)
                        continue;
                    if ((cfg2 + i)->EthercatID != targetId)
                        continue;
                    if ((cfg2 + i)->Pin != pinIndex)
                        continue;

                    signalIndex = i;
                    signalName = ConstClass.SRM_DO_Names_2[i, 0];
                    isSecondTable = true;
                    return true;
                }
            }

            return false;
        }

        public static unsafe bool TryFindMappedDoSignal(int slotIndex, int pinIndex, ref VEXI_DEFS.EMS_IOConfig ioConfig, out int signalIndex, out string signalName, out bool isSecondTable)
        {
            signalIndex = -1;
            signalName = "";
            isSecondTable = false;
            byte targetId = (byte)slotIndex;
            int doCount = ConstClass.EMS_DO_Names.GetLength(0);

            fixed (VEXI_DEFS.REC_DOConfig* cfgPtr = &ioConfig.DOConfig)
            {
                for (int i = 0; i < doCount; i++)
                {
                    if ((cfgPtr + i)->EthercatID == 255)
                        continue;
                    if ((cfgPtr + i)->EthercatID != targetId)
                        continue;
                    if ((cfgPtr + i)->Pin != pinIndex)
                        continue;

                    signalIndex = i;
                    signalName = ConstClass.EMS_DO_Names[i, 0];
                    return true;
                }
            }

            return false;
        }

        public static bool HasDeviceIoConfig(VEXI_DEFS.TDEV_REC devRec, byte deviceType)
        {
            switch (deviceType)
            {
                case ConstClass.TYPE_SRM:
                    return devRec.Flag_In_Srm_IOConfig;
                case ConstClass.TYPE_EMS:
                    return devRec.Flag_In_Ems_IOConfig;
                case ConstClass.TYPE_RTV:
                default:
                    return devRec.Flag_In_Rtv_IOConfig;
            }
        }

        public static void ResolvePhysicalPinCounts(int slotBoardIndex, byte boardType, out int inPinCount, out int outPinCount)
        {
            inPinCount = GetInputPinCount(boardType);
            outPinCount = GetOutputPinCount(boardType);
            if (inPinCount == 0 && outPinCount == 0)
            {
                if (slotBoardIndex == McuSlotIndex)
                {
                    inPinCount = 8;
                    outPinCount = 8;
                }
                else
                {
                    inPinCount = 16;
                    outPinCount = 16;
                }
            }
        }
    }
}