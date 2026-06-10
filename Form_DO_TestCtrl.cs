using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace VEXI
{
    public partial class Form_DO_TestCtrl : Form
    {
        public Form_Main form_Main;
        private Label[] lbl_DIO_Title;
        private Label[] lbl_DIO_ST;
        private Label[] lbl_DIO_MDOE;
        private Button[] btn_OutMODE;
        private Button[] btn_OutSt;
        private Label[] lbl_RowNo;
        private ComboBox cb_PhyBoardSlot;
        private int[] phyBoardSlotIndices = new int[] { 0 };
        private bool physicalIoConfigApplied = false;
        private bool physicalIoControlsInitialized = false;
        private bool suppressPhyBoardSlotChanged = false;
        private VEXI_DEFS.TDEV_REC_DO_TEST dev_REC_DO_Test;

        private const int RtvDoTestMaxRows = 80;
        private const int RtvIoDigitalOutBytes = 10;
        private const int SrmIoDigitalOutBytes = 7;
        private const int EmsIoDigitalOutBytes = 10;

        public Form_DO_TestCtrl()
        {
            InitializeComponent();

            btn_OutSt = new Button[] {
                Btn_DOCtrl_1,
                Btn_DOCtrl_2,
                Btn_DOCtrl_3,
                Btn_DOCtrl_4,
                Btn_DOCtrl_5,
                Btn_DOCtrl_6,
                Btn_DOCtrl_7,
                Btn_DOCtrl_8,
                Btn_DOCtrl_9,
                Btn_DOCtrl_10,
                Btn_DOCtrl_11,
                Btn_DOCtrl_12,
                Btn_DOCtrl_13,
                Btn_DOCtrl_14,
                Btn_DOCtrl_15,
                Btn_DOCtrl_16,
                Btn_DOCtrl_17,
                Btn_DOCtrl_18,
                Btn_DOCtrl_19,
                Btn_DOCtrl_20,
                Btn_DOCtrl_21,
                Btn_DOCtrl_22,
                Btn_DOCtrl_23,
                Btn_DOCtrl_24,
                Btn_DOCtrl_25,
                Btn_DOCtrl_26,
                Btn_DOCtrl_27,
                Btn_DOCtrl_28,
                Btn_DOCtrl_29,
                Btn_DOCtrl_30,
                Btn_DOCtrl_31,
                Btn_DOCtrl_32,
                Btn_DOCtrl_33,
                Btn_DOCtrl_34,
                Btn_DOCtrl_35,
                Btn_DOCtrl_36,
                Btn_DOCtrl_37,
                Btn_DOCtrl_38,
                Btn_DOCtrl_39,
                Btn_DOCtrl_40,
                Btn_DOCtrl_41,
                Btn_DOCtrl_42,
                Btn_DOCtrl_43,
                Btn_DOCtrl_44,
                Btn_DOCtrl_45,
                Btn_DOCtrl_46,
                Btn_DOCtrl_47,
                Btn_DOCtrl_48,
                Btn_DOCtrl_49,
                Btn_DOCtrl_50,
                Btn_DOCtrl_51,
                Btn_DOCtrl_52,
                Btn_DOCtrl_53,
                Btn_DOCtrl_54,
                Btn_DOCtrl_55,
                Btn_DOCtrl_56,
                Btn_DOCtrl_57,
                Btn_DOCtrl_58,
                Btn_DOCtrl_59,
                Btn_DOCtrl_60,
                Btn_DOCtrl_61,
                Btn_DOCtrl_62,
                Btn_DOCtrl_63,
                Btn_DOCtrl_64,
                Btn_DOCtrl_65,
                Btn_DOCtrl_66,
                Btn_DOCtrl_67,
                Btn_DOCtrl_68,
                Btn_DOCtrl_69,
                Btn_DOCtrl_70,
                Btn_DOCtrl_71,
                Btn_DOCtrl_72,
                Btn_DOCtrl_73,
                Btn_DOCtrl_74,
                Btn_DOCtrl_75,
                Btn_DOCtrl_76,
                Btn_DOCtrl_77,
                Btn_DOCtrl_78,
                Btn_DOCtrl_79,
                Btn_DOCtrl_80
            };

            btn_OutMODE = new Button[] {Btn_ModeCtrl_1,
                Btn_ModeCtrl_2,
                Btn_ModeCtrl_3,
                Btn_ModeCtrl_4,
                Btn_ModeCtrl_5,
                Btn_ModeCtrl_6,
                Btn_ModeCtrl_7,
                Btn_ModeCtrl_8,
                Btn_ModeCtrl_9,
                Btn_ModeCtrl_10,
                Btn_ModeCtrl_11,
                Btn_ModeCtrl_12,
                Btn_ModeCtrl_13,
                Btn_ModeCtrl_14,
                Btn_ModeCtrl_15,
                Btn_ModeCtrl_16,
                Btn_ModeCtrl_17,
                Btn_ModeCtrl_18,
                Btn_ModeCtrl_19,
                Btn_ModeCtrl_20,
                Btn_ModeCtrl_21,
                Btn_ModeCtrl_22,
                Btn_ModeCtrl_23,
                Btn_ModeCtrl_24,
                Btn_ModeCtrl_25,
                Btn_ModeCtrl_26,
                Btn_ModeCtrl_27,
                Btn_ModeCtrl_28,
                Btn_ModeCtrl_29,
                Btn_ModeCtrl_30,
                Btn_ModeCtrl_31,
                Btn_ModeCtrl_32,
                Btn_ModeCtrl_33,
                Btn_ModeCtrl_34,
                Btn_ModeCtrl_35,
                Btn_ModeCtrl_36,
                Btn_ModeCtrl_37,
                Btn_ModeCtrl_38,
                Btn_ModeCtrl_39,
                Btn_ModeCtrl_40,
                Btn_ModeCtrl_41,
                Btn_ModeCtrl_42,
                Btn_ModeCtrl_43,
                Btn_ModeCtrl_44,
                Btn_ModeCtrl_45,
                Btn_ModeCtrl_46,
                Btn_ModeCtrl_47,
                Btn_ModeCtrl_48,
                Btn_ModeCtrl_49,
                Btn_ModeCtrl_50,
                Btn_ModeCtrl_51,
                Btn_ModeCtrl_52,
                Btn_ModeCtrl_53,
                Btn_ModeCtrl_54,
                Btn_ModeCtrl_55,
                Btn_ModeCtrl_56,
                Btn_ModeCtrl_57,
                Btn_ModeCtrl_58,
                Btn_ModeCtrl_59,
                Btn_ModeCtrl_60,
                Btn_ModeCtrl_61,
                Btn_ModeCtrl_62,
                Btn_ModeCtrl_63,
                Btn_ModeCtrl_64,
                Btn_ModeCtrl_65,
                Btn_ModeCtrl_66,
                Btn_ModeCtrl_67,
                Btn_ModeCtrl_68,
                Btn_ModeCtrl_69,
                Btn_ModeCtrl_70,
                Btn_ModeCtrl_71,
                Btn_ModeCtrl_72,
                Btn_ModeCtrl_73,
                Btn_ModeCtrl_74,
                Btn_ModeCtrl_75,
                Btn_ModeCtrl_76,
                Btn_ModeCtrl_77,
                Btn_ModeCtrl_78,
                Btn_ModeCtrl_79,
                Btn_ModeCtrl_80
            };

            lbl_DIO_Title = new Label[] {lbl_IO_Title_1, 
                lbl_IO_Title_2,
                lbl_IO_Title_3,
                lbl_IO_Title_4,
                lbl_IO_Title_5,
                lbl_IO_Title_6,
                lbl_IO_Title_7,
                lbl_IO_Title_8,
                lbl_IO_Title_9,
                lbl_IO_Title_10,
                lbl_IO_Title_11,
                lbl_IO_Title_12,
                lbl_IO_Title_13,
                lbl_IO_Title_14,
                lbl_IO_Title_15,
                lbl_IO_Title_16,
                lbl_IO_Title_17,
                lbl_IO_Title_18,
                lbl_IO_Title_19,
                lbl_IO_Title_20,
                lbl_IO_Title_21,
                lbl_IO_Title_22,
                lbl_IO_Title_23,
                lbl_IO_Title_24,
                lbl_IO_Title_25,
                lbl_IO_Title_26,
                lbl_IO_Title_27,
                lbl_IO_Title_28,
                lbl_IO_Title_29,
                lbl_IO_Title_30,
                lbl_IO_Title_31,
                lbl_IO_Title_32,
                lbl_IO_Title_33,
                lbl_IO_Title_34,
                lbl_IO_Title_35,
                lbl_IO_Title_36,
                lbl_IO_Title_37,
                lbl_IO_Title_38,
                lbl_IO_Title_39,
                lbl_IO_Title_40,
                lbl_IO_Title_41,
                lbl_IO_Title_42,
                lbl_IO_Title_43,
                lbl_IO_Title_44,
                lbl_IO_Title_45,
                lbl_IO_Title_46,
                lbl_IO_Title_47,
                lbl_IO_Title_48,
                lbl_IO_Title_49,
                lbl_IO_Title_50,
                lbl_IO_Title_51,
                lbl_IO_Title_52,
                lbl_IO_Title_53,
                lbl_IO_Title_54,
                lbl_IO_Title_55,
                lbl_IO_Title_56,
                lbl_IO_Title_57,
                lbl_IO_Title_58,
                lbl_IO_Title_59,
                lbl_IO_Title_60,
                lbl_IO_Title_61,
                lbl_IO_Title_62,
                lbl_IO_Title_63,
                lbl_IO_Title_64,
                lbl_IO_Title_65,
                lbl_IO_Title_66,
                lbl_IO_Title_67,
                lbl_IO_Title_68,
                lbl_IO_Title_69,
                lbl_IO_Title_70,
                lbl_IO_Title_71,
                lbl_IO_Title_72,
                lbl_IO_Title_73,
                lbl_IO_Title_74,
                lbl_IO_Title_75,
                lbl_IO_Title_76,
                lbl_IO_Title_77,
                lbl_IO_Title_78,
                lbl_IO_Title_79,
                lbl_IO_Title_80
            };

            lbl_DIO_ST = new Label[] {lbl_IOSt_1,
                lbl_IOSt_2,
                lbl_IOSt_3,
                lbl_IOSt_4,
                lbl_IOSt_5,
                lbl_IOSt_6,
                lbl_IOSt_7,
                lbl_IOSt_8,
                lbl_IOSt_9,
                lbl_IOSt_10,
                lbl_IOSt_11,
                lbl_IOSt_12,
                lbl_IOSt_13,
                lbl_IOSt_14,
                lbl_IOSt_15,
                lbl_IOSt_16,
                lbl_IOSt_17,
                lbl_IOSt_18,
                lbl_IOSt_19,
                lbl_IOSt_20,
                lbl_IOSt_21,
                lbl_IOSt_22,
                lbl_IOSt_23,
                lbl_IOSt_24,
                lbl_IOSt_25,
                lbl_IOSt_26,
                lbl_IOSt_27,
                lbl_IOSt_28,
                lbl_IOSt_29,
                lbl_IOSt_30,
                lbl_IOSt_31,
                lbl_IOSt_32,
                lbl_IOSt_33,
                lbl_IOSt_34,
                lbl_IOSt_35,
                lbl_IOSt_36,
                lbl_IOSt_37,
                lbl_IOSt_38,
                lbl_IOSt_39,
                lbl_IOSt_40,
                lbl_IOSt_41,
                lbl_IOSt_42,
                lbl_IOSt_43,
                lbl_IOSt_44,
                lbl_IOSt_45,
                lbl_IOSt_46,
                lbl_IOSt_47,
                lbl_IOSt_48,
                lbl_IOSt_49,
                lbl_IOSt_50,
                lbl_IOSt_51,
                lbl_IOSt_52,
                lbl_IOSt_53,
                lbl_IOSt_54,
                lbl_IOSt_55,
                lbl_IOSt_56,
                lbl_IOSt_57,
                lbl_IOSt_58,
                lbl_IOSt_59,
                lbl_IOSt_60,
                lbl_IOSt_61,
                lbl_IOSt_62,
                lbl_IOSt_63,
                lbl_IOSt_64,
                lbl_IOSt_65,
                lbl_IOSt_66,
                lbl_IOSt_67,
                lbl_IOSt_68,
                lbl_IOSt_69,
                lbl_IOSt_70,
                lbl_IOSt_71,
                lbl_IOSt_72,
                lbl_IOSt_73,
                lbl_IOSt_74,
                lbl_IOSt_75,
                lbl_IOSt_76,
                lbl_IOSt_77,
                lbl_IOSt_78,
                lbl_IOSt_79,
                lbl_IOSt_80
            };


            lbl_DIO_MDOE = new Label[] {lbl_IOMode_1,
                lbl_IOMode_2,
                lbl_IOMode_3,
                lbl_IOMode_4,
                lbl_IOMode_5,
                lbl_IOMode_6,
                lbl_IOMode_7,
                lbl_IOMode_8,
                lbl_IOMode_9,
                lbl_IOMode_10,
                lbl_IOMode_11,
                lbl_IOMode_12,
                lbl_IOMode_13,
                lbl_IOMode_14,
                lbl_IOMode_15,
                lbl_IOMode_16,
                lbl_IOMode_17,
                lbl_IOMode_18,
                lbl_IOMode_19,
                lbl_IOMode_20,
                lbl_IOMode_21,
                lbl_IOMode_22,
                lbl_IOMode_23,
                lbl_IOMode_24,
                lbl_IOMode_25,
                lbl_IOMode_26,
                lbl_IOMode_27,
                lbl_IOMode_28,
                lbl_IOMode_29,
                lbl_IOMode_30,
                lbl_IOMode_31,
                lbl_IOMode_32,
                lbl_IOMode_33,
                lbl_IOMode_34,
                lbl_IOMode_35,
                lbl_IOMode_36,
                lbl_IOMode_37,
                lbl_IOMode_38,
                lbl_IOMode_39,
                lbl_IOMode_40,
                lbl_IOMode_41,
                lbl_IOMode_42,
                lbl_IOMode_43,
                lbl_IOMode_44,
                lbl_IOMode_45,
                lbl_IOMode_46,
                lbl_IOMode_47,
                lbl_IOMode_48,
                lbl_IOMode_49,
                lbl_IOMode_50,
                lbl_IOMode_51,
                lbl_IOMode_52,
                lbl_IOMode_53,
                lbl_IOMode_54,
                lbl_IOMode_55,
                lbl_IOMode_56,
                lbl_IOMode_57,
                lbl_IOMode_58,
                lbl_IOMode_59,
                lbl_IOMode_60,
                lbl_IOMode_61,
                lbl_IOMode_62,
                lbl_IOMode_63,
                lbl_IOMode_64,
                lbl_IOMode_65,
                lbl_IOMode_66,
                lbl_IOMode_67,
                lbl_IOMode_68,
                lbl_IOMode_69,
                lbl_IOMode_70,
                lbl_IOMode_71,
                lbl_IOMode_72,
                lbl_IOMode_73,
                lbl_IOMode_74,
                lbl_IOMode_75,
                lbl_IOMode_76,
                lbl_IOMode_77,
                lbl_IOMode_78,
                lbl_IOMode_79,
                lbl_IOMode_80
            };

            lbl_RowNo = new Label[] {
                label289, label288, label287, label286, label285, label284, label283, label282,
                label281, label280, label279, label278, label277, label276, label275, label274,
                label241, label240, label239, label238, label237, label236, label235, label234,
                label233, label232, label231, label230, label229, label228, label227, label30,
                label23, label97, label96, label94, label92, label90, label88, label86,
                label84, label82, label80, label78, label76, label74, label73, label72,
                label24, label25, label27, label29, label26, label33, label35, label37,
                label39, label41, label28, label10, label11, label20, label21, label9,
                label50, label51, label52, label53, label54, label55, label56, label57,
                label58, label59, label60, label34, label36, label38, label40, label22
            };

            SetupPhysicalIoControls();
            SetupDoTestRowLabels();
        }

        private static string FormatDoTestRowPinLabel(int pinIndex)
        {
            return string.Format("Y{0:00}", pinIndex);
        }

        private void SetupDoTestRowLabels()
        {
            if (lbl_RowNo != null)
            {
                for (int i = 0; i < lbl_RowNo.Length; i++)
                {
                    lbl_RowNo[i].TextAlign = ContentAlignment.MiddleCenter;
                    lbl_RowNo[i].UseCompatibleTextRendering = true;
                }
            }

            if (lbl_DIO_Title != null)
            {
                for (int i = 0; i < lbl_DIO_Title.Length; i++)
                {
                    lbl_DIO_Title[i].TextAlign = ContentAlignment.MiddleCenter;
                    lbl_DIO_Title[i].UseCompatibleTextRendering = true;
                }
            }
        }

        private void SetupPhysicalIoControls()
        {
            if (physicalIoControlsInitialized)
                return;
            physicalIoControlsInitialized = true;

            Label lblPhyBoard = new Label();
            lblPhyBoard.AutoSize = true;
            lblPhyBoard.Location = new Point(13, 14);
            lblPhyBoard.Text = "보드";

            cb_PhyBoardSlot = new ComboBox();
            cb_PhyBoardSlot.DropDownStyle = ComboBoxStyle.DropDownList;
            cb_PhyBoardSlot.Location = new Point(52, 10);
            cb_PhyBoardSlot.Size = new Size(150, 21);
            cb_PhyBoardSlot.SelectedIndexChanged += PhyBoardSlot_Changed;

            panel1.Controls.Add(lblPhyBoard);
            panel1.Controls.Add(cb_PhyBoardSlot);
            lblPhyBoard.BringToFront();
            cb_PhyBoardSlot.BringToFront();
        }

        private int GetSelectedPhysicalBoardSlot()
        {
            if (cb_PhyBoardSlot == null || phyBoardSlotIndices == null || phyBoardSlotIndices.Length == 0)
                return 0;

            int idx = cb_PhyBoardSlot.SelectedIndex;
            if (idx < 0 || idx >= phyBoardSlotIndices.Length)
                return 0;

            return phyBoardSlotIndices[idx];
        }

        private bool GetDeviceHasIoConfig()
        {
            if (form_Main?.COMMDataManager == null)
                return false;

            return RtvPhysicalIoClass.HasDeviceIoConfig(
                form_Main.COMMDataManager.DevRec,
                form_Main.COMMDataManager.RX_DestDevType);
        }

        private void RefreshPhysicalBoardSlotList()
        {
            if (cb_PhyBoardSlot == null || form_Main == null)
                return;

            int prevSlot = GetSelectedPhysicalBoardSlot();
            bool hasIoConfig = GetDeviceHasIoConfig();

            List<int> slots = new List<int>();
            slots.Add(RtvPhysicalIoClass.McuSlotIndex);

            switch (form_Main.COMMDataManager.RX_DestDevType)
            {
                case ConstClass.TYPE_SRM:
                    {
                        VEXI_DEFS.SRM_IOConfig ioConfig = form_Main.COMMDataManager.DevRec.srm_REC_IOConfig;
                        for (int slot = 1; slot <= RtvPhysicalIoClass.MaxEthercatSlotCount; slot++)
                        {
                            if (RtvPhysicalIoClass.IsSlotDisplayable(slot, ref ioConfig, hasIoConfig))
                                slots.Add(slot);
                        }
                    }
                    break;
                case ConstClass.TYPE_EMS:
                    {
                        VEXI_DEFS.EMS_IOConfig ioConfig = form_Main.COMMDataManager.DevRec.ems_REC_IOConfig;
                        for (int slot = 1; slot <= RtvPhysicalIoClass.MaxEthercatSlotCount; slot++)
                        {
                            if (RtvPhysicalIoClass.IsSlotDisplayable(slot, ref ioConfig, hasIoConfig))
                                slots.Add(slot);
                        }
                    }
                    break;
                default:
                    {
                        VEXI_DEFS.RTV_IOConfig ioConfig = form_Main.COMMDataManager.DevRec.rtv_REC_IOConfig;
                        for (int slot = 1; slot <= RtvPhysicalIoClass.MaxEthercatSlotCount; slot++)
                        {
                            if (RtvPhysicalIoClass.IsSlotDisplayable(slot, ref ioConfig, hasIoConfig))
                                slots.Add(slot);
                        }
                    }
                    break;
            }

            phyBoardSlotIndices = slots.ToArray();
            cb_PhyBoardSlot.Items.Clear();
            for (int i = 0; i < phyBoardSlotIndices.Length; i++)
            {
                int slot = phyBoardSlotIndices[i];
                cb_PhyBoardSlot.Items.Add(slot == RtvPhysicalIoClass.McuSlotIndex
                    ? "MCU"
                    : string.Format("EC#{0}", slot));
            }

            int newIndex = 0;
            for (int i = 0; i < phyBoardSlotIndices.Length; i++)
            {
                if (phyBoardSlotIndices[i] == prevSlot)
                {
                    newIndex = i;
                    break;
                }
            }

            suppressPhyBoardSlotChanged = true;
            try
            {
                if (cb_PhyBoardSlot.Items.Count > 0)
                    cb_PhyBoardSlot.SelectedIndex = newIndex;
            }
            finally
            {
                suppressPhyBoardSlotChanged = false;
            }
        }

        private void ApplyPhysicalIoConfigWhenReady()
        {
            if (form_Main == null || physicalIoConfigApplied)
                return;

            if (!GetDeviceHasIoConfig())
                return;

            physicalIoConfigApplied = true;
            RefreshPhysicalBoardSlotList();
        }

        public void ResetPhysicalIoConfig()
        {
            physicalIoConfigApplied = false;
            RefreshPhysicalBoardSlotList();
        }

        private void PhyBoardSlot_Changed(object sender, EventArgs e)
        {
            if (suppressPhyBoardSlotChanged)
                return;

            if (form_Main == null)
                return;

            switch (form_Main.COMMDataManager.RX_DestDevType)
            {
                case ConstClass.TYPE_RTV:
                case ConstClass.TYPE_SRM:
                case ConstClass.TYPE_EMS:
                    Display_Sub_DIO();
                    break;
            }
        }

        private static bool TryGetIoMapFromTable(string[,] ioNames, int signalIndex, out byte byteIndex, out byte bitIndex, out bool invert)
        {
            byteIndex = 0;
            bitIndex = 0;
            invert = false;

            if (signalIndex < 0 || signalIndex >= ioNames.GetLength(0))
                return false;

            int wordIndex = Global_Class.UTIL_StrToIntDef(ioNames[signalIndex, 1], 0);
            int bitInWord = Global_Class.UTIL_StrToIntDef(ioNames[signalIndex, 2], 0);
            int globalBit = wordIndex * 32 + bitInWord;
            byteIndex = (byte)(globalBit / 8);
            bitIndex = (byte)(globalBit % 8);
            invert = ioNames[signalIndex, 3] != "0";
            return true;
        }

        private static bool TryGetRtvDoIoMap(int signalIndex, out byte byteIndex, out byte bitIndex, out bool invert)
        {
            byteIndex = 0;
            bitIndex = 0;
            invert = false;

            int doCount1 = ConstClass.RTV_DO_Names_1.GetLength(0);
            if (signalIndex < 0)
                return false;

            if (signalIndex < doCount1)
                return TryGetIoMapFromTable(ConstClass.RTV_DO_Names_1, signalIndex, out byteIndex, out bitIndex, out invert);

            signalIndex -= doCount1;
            if (signalIndex >= ConstClass.RTV_DO_Names_2.GetLength(0))
                return false;

            return TryGetIoMapFromTable(ConstClass.RTV_DO_Names_2, signalIndex, out byteIndex, out bitIndex, out invert);
        }

        private static byte GetRtvDoLogicalSignalId(int signalIndex, bool isSecondTable)
        {
            if (isSecondTable)
                return (byte)(ConstClass.RTV_DO_Names_1.GetLength(0) + signalIndex + 1);

            return (byte)(signalIndex + 1);
        }

        private static bool TryGetSrmDoIoMap(int signalIndex, out byte byteIndex, out byte bitIndex, out bool invert)
        {
            byteIndex = 0;
            bitIndex = 0;
            invert = false;

            int doCount1 = ConstClass.SRM_DO_Names_1.GetLength(0);
            if (signalIndex < 0)
                return false;

            if (signalIndex < doCount1)
                return TryGetIoMapFromTable(ConstClass.SRM_DO_Names_1, signalIndex, out byteIndex, out bitIndex, out invert);

            signalIndex -= doCount1;
            if (signalIndex >= ConstClass.SRM_DO_Names_2.GetLength(0))
                return false;

            return TryGetIoMapFromTable(ConstClass.SRM_DO_Names_2, signalIndex, out byteIndex, out bitIndex, out invert);
        }

        private static byte GetSrmDoLogicalSignalId(int signalIndex, bool isSecondTable)
        {
            if (isSecondTable)
                return (byte)(ConstClass.SRM_DO_Names_1.GetLength(0) + signalIndex + 1);

            return (byte)(signalIndex + 1);
        }

        private static bool TryGetEmsDoIoMap(int signalIndex, out byte byteIndex, out byte bitIndex, out bool invert)
        {
            return TryGetIoMapFromTable(ConstClass.EMS_DO_Names, signalIndex, out byteIndex, out bitIndex, out invert);
        }

        private static byte GetEmsDoLogicalSignalId(int signalIndex)
        {
            return (byte)(signalIndex + 1);
        }

        private void SetDoTestRowVisible(int rowIndex, bool visible)
        {
            if (rowIndex < 0 || rowIndex >= RtvDoTestMaxRows)
                return;

            if (lbl_RowNo != null)
                lbl_RowNo[rowIndex].Visible = visible;
            lbl_DIO_Title[rowIndex].Visible = visible;
            lbl_DIO_ST[rowIndex].Visible = visible;
            lbl_DIO_MDOE[rowIndex].Visible = visible;
            btn_OutMODE[rowIndex].Visible = visible;
            btn_OutSt[rowIndex].Visible = visible;
        }

        private void ClearDoTestRow(int rowIndex)
        {
            lbl_DIO_Title[rowIndex].BackColor = Color.Gray;
            lbl_DIO_Title[rowIndex].Text = "";
            lbl_DIO_ST[rowIndex].BackColor = Color.Gray;
            lbl_DIO_ST[rowIndex].Text = "";
            lbl_DIO_MDOE[rowIndex].BackColor = Color.Gray;
            lbl_DIO_MDOE[rowIndex].Text = "";
            btn_OutMODE[rowIndex].Enabled = false;
            btn_OutSt[rowIndex].Enabled = false;
            btn_OutMODE[rowIndex].Tag = "0";
            btn_OutSt[rowIndex].Tag = "0";
        }

        private void SetDoTestRowUnused(int rowIndex, string pinTitle)
        {
            lbl_DIO_Title[rowIndex].BackColor = Color.DarkGray;
            lbl_DIO_Title[rowIndex].TextAlign = ContentAlignment.MiddleCenter;
            lbl_DIO_Title[rowIndex].UseCompatibleTextRendering = true;
            lbl_DIO_Title[rowIndex].Text = pinTitle;
            lbl_DIO_ST[rowIndex].BackColor = Color.Gray;
            lbl_DIO_ST[rowIndex].Text = "미사용";
            lbl_DIO_MDOE[rowIndex].BackColor = Color.Gray;
            lbl_DIO_MDOE[rowIndex].Text = "";
            btn_OutMODE[rowIndex].Enabled = false;
            btn_OutSt[rowIndex].Enabled = false;
            btn_OutMODE[rowIndex].Tag = "0";
            btn_OutSt[rowIndex].Tag = "0";
        }

        private unsafe void UpdatePhysicalDoTestRow(
            int rowIndex,
            int slotBoardIndex,
            int pinIndex,
            ref VEXI_DEFS.RTV_IOConfig ioConfig,
            bool hasIoConfig,
            VEXI_DEFS.TRTV_StatusRes* DevSt)
        {
            string pinTitle = RtvPhysicalIoClass.FormatPhysicalPinTitle(slotBoardIndex, pinIndex, false);

            if (lbl_RowNo != null)
            {
                lbl_RowNo[rowIndex].BackColor = SystemColors.Highlight;
                lbl_RowNo[rowIndex].ForeColor = Color.White;
                lbl_RowNo[rowIndex].TextAlign = ContentAlignment.MiddleCenter;
                lbl_RowNo[rowIndex].UseCompatibleTextRendering = true;
                lbl_RowNo[rowIndex].Text = FormatDoTestRowPinLabel(pinIndex);
            }

            if (!hasIoConfig)
            {
                SetDoTestRowUnused(rowIndex, pinTitle);
                return;
            }

            if (!RtvPhysicalIoClass.TryFindMappedDoSignal(slotBoardIndex, pinIndex, ref ioConfig, out int signalIndex, out string signalName, out bool isSecondTable))
            {
                SetDoTestRowUnused(rowIndex, pinTitle);
                return;
            }

            lbl_DIO_Title[rowIndex].BackColor = Color.DarkOliveGreen;
            lbl_DIO_Title[rowIndex].TextAlign = ContentAlignment.MiddleCenter;
            lbl_DIO_Title[rowIndex].UseCompatibleTextRendering = true;
            lbl_DIO_Title[rowIndex].Text = pinTitle;

            bool mapped;
            byte byteIndex;
            byte bitIndex;
            bool invert;
            if (isSecondTable)
                mapped = TryGetIoMapFromTable(ConstClass.RTV_DO_Names_2, signalIndex, out byteIndex, out bitIndex, out invert);
            else
                mapped = TryGetIoMapFromTable(ConstClass.RTV_DO_Names_1, signalIndex, out byteIndex, out bitIndex, out invert);

            byte logicalSignalId = GetRtvDoLogicalSignalId(signalIndex, isSecondTable);
            btn_OutMODE[rowIndex].Tag = logicalSignalId.ToString();
            btn_OutSt[rowIndex].Tag = logicalSignalId.ToString();

            if (!mapped || byteIndex >= RtvIoDigitalOutBytes)
            {
                SetDoTestRowUnused(rowIndex, pinTitle);
                return;
            }

            btn_OutMODE[rowIndex].Enabled = true;
            btn_OutSt[rowIndex].Enabled = true;

            bool on = Global_Class.BitStatus(DevSt->IO_Digital_OUT[byteIndex], bitIndex);
            if (invert)
                on = !on;

            if (on)
            {
                lbl_DIO_ST[rowIndex].BackColor = Color.Yellow;
                lbl_DIO_ST[rowIndex].Text = "ON";
            }
            else
            {
                lbl_DIO_ST[rowIndex].BackColor = Color.Silver;
                lbl_DIO_ST[rowIndex].Text = "OFF";
            }

            bool manual;
            if (byteIndex <= 7)
                manual = Global_Class.BitStatus(DevSt->IO_Digital_OUTMode_1[byteIndex], bitIndex);
            else
                manual = Global_Class.BitStatus(DevSt->IO_Digital_OUTMode_2[byteIndex - 8], bitIndex);

            if (manual)
            {
                lbl_DIO_MDOE[rowIndex].BackColor = Color.Tomato;
                lbl_DIO_MDOE[rowIndex].Text = "수동";
            }
            else
            {
                lbl_DIO_MDOE[rowIndex].BackColor = Color.White;
                lbl_DIO_MDOE[rowIndex].Text = "자동";
            }
        }

        private unsafe void Display_Physical_Rtv_DO_Test(VEXI_DEFS.TRTV_StatusRes* DevSt)
        {
            if (cb_PhyBoardSlot != null && cb_PhyBoardSlot.Items.Count == 0)
                RefreshPhysicalBoardSlotList();

            ApplyPhysicalIoConfigWhenReady();

            if (cb_PhyBoardSlot != null)
                cb_PhyBoardSlot.Visible = true;

            int slotBoardIndex = GetSelectedPhysicalBoardSlot();
            bool hasIoConfig = form_Main.COMMDataManager.DevRec.Flag_In_Rtv_IOConfig;
            VEXI_DEFS.RTV_IOConfig ioConfig = form_Main.COMMDataManager.DevRec.rtv_REC_IOConfig;
            byte boardType = RtvPhysicalIoClass.GetEffectiveBoardType(slotBoardIndex, ref ioConfig, hasIoConfig);
            RtvPhysicalIoClass.ResolvePhysicalPinCounts(slotBoardIndex, boardType, out int inPinCount, out int outPinCount);

            for (int row = 0; row < RtvDoTestMaxRows; row++)
            {
                if (row >= outPinCount)
                {
                    SetDoTestRowVisible(row, false);
                    continue;
                }

                SetDoTestRowVisible(row, true);
                UpdatePhysicalDoTestRow(row, slotBoardIndex, row, ref ioConfig, hasIoConfig, DevSt);
            }
        }

        private static unsafe bool TryGetRtvDoModeBit(VEXI_DEFS.TRTV_StatusRes* DevSt, byte logicalSignalId, out bool manual)
        {
            manual = false;
            int globalSignalIndex = logicalSignalId - 1;
            if (!TryGetRtvDoIoMap(globalSignalIndex, out byte byteIndex, out byte bitIndex, out bool invert))
                return false;

            if (byteIndex >= RtvIoDigitalOutBytes)
                return false;

            if (byteIndex <= 7)
                manual = Global_Class.BitStatus(DevSt->IO_Digital_OUTMode_1[byteIndex], bitIndex);
            else
                manual = Global_Class.BitStatus(DevSt->IO_Digital_OUTMode_2[byteIndex - 8], bitIndex);

            return true;
        }

        private static unsafe bool TryGetRtvDoOutputBit(VEXI_DEFS.TRTV_StatusRes* DevSt, byte logicalSignalId, out bool on)
        {
            on = false;
            int globalSignalIndex = logicalSignalId - 1;
            if (!TryGetRtvDoIoMap(globalSignalIndex, out byte byteIndex, out byte bitIndex, out bool invert))
                return false;

            if (byteIndex >= RtvIoDigitalOutBytes)
                return false;

            on = Global_Class.BitStatus(DevSt->IO_Digital_OUT[byteIndex], bitIndex);
            if (invert)
                on = !on;

            return true;
        }

        private static unsafe bool TryGetSrmDoModeBit(VEXI_DEFS.TSRM_StatusRes* DevSt, byte logicalSignalId, out bool manual)
        {
            manual = false;
            int globalSignalIndex = logicalSignalId - 1;
            if (!TryGetSrmDoIoMap(globalSignalIndex, out byte byteIndex, out byte bitIndex, out bool invert))
                return false;

            if (byteIndex >= SrmIoDigitalOutBytes)
                return false;

            if (byteIndex <= 4)
                manual = Global_Class.BitStatus(DevSt->IO_Digital_OUTMode_1[byteIndex], bitIndex);
            else
                manual = Global_Class.BitStatus(DevSt->IO_Digital_OUTMode_2[byteIndex - 5], bitIndex);

            return true;
        }

        private static unsafe bool TryGetSrmDoOutputBit(VEXI_DEFS.TSRM_StatusRes* DevSt, byte logicalSignalId, out bool on)
        {
            on = false;
            int globalSignalIndex = logicalSignalId - 1;
            if (!TryGetSrmDoIoMap(globalSignalIndex, out byte byteIndex, out byte bitIndex, out bool invert))
                return false;

            if (byteIndex >= SrmIoDigitalOutBytes)
                return false;

            on = Global_Class.BitStatus(DevSt->IO_Digital_OUT[byteIndex], bitIndex);
            if (invert)
                on = !on;

            return true;
        }

        private static unsafe bool TryGetEmsDoModeBit(VEXI_DEFS.TEMS_StatusRes* DevSt, byte logicalSignalId, out bool manual)
        {
            manual = false;
            int globalSignalIndex = logicalSignalId - 1;
            if (!TryGetEmsDoIoMap(globalSignalIndex, out byte byteIndex, out byte bitIndex, out bool invert))
                return false;

            if (byteIndex >= EmsIoDigitalOutBytes)
                return false;

            manual = Global_Class.BitStatus(DevSt->IO_Digital_OUTMode[byteIndex], bitIndex);
            return true;
        }

        private static unsafe bool TryGetEmsDoOutputBit(VEXI_DEFS.TEMS_StatusRes* DevSt, byte logicalSignalId, out bool on)
        {
            on = false;
            int globalSignalIndex = logicalSignalId - 1;
            if (!TryGetEmsDoIoMap(globalSignalIndex, out byte byteIndex, out byte bitIndex, out bool invert))
                return false;

            if (byteIndex >= EmsIoDigitalOutBytes)
                return false;

            on = Global_Class.BitStatus(DevSt->IO_Digital_OUT[byteIndex], bitIndex);
            if (invert)
                on = !on;

            return true;
        }

        private unsafe void UpdatePhysicalSrmDoTestRow(
            int rowIndex,
            int slotBoardIndex,
            int pinIndex,
            ref VEXI_DEFS.SRM_IOConfig ioConfig,
            bool hasIoConfig,
            VEXI_DEFS.TSRM_StatusRes* DevSt)
        {
            string pinTitle = RtvPhysicalIoClass.FormatPhysicalPinTitle(slotBoardIndex, pinIndex, false);

            if (lbl_RowNo != null)
            {
                lbl_RowNo[rowIndex].BackColor = SystemColors.Highlight;
                lbl_RowNo[rowIndex].ForeColor = Color.White;
                lbl_RowNo[rowIndex].TextAlign = ContentAlignment.MiddleCenter;
                lbl_RowNo[rowIndex].UseCompatibleTextRendering = true;
                lbl_RowNo[rowIndex].Text = FormatDoTestRowPinLabel(pinIndex);
            }

            if (!hasIoConfig)
            {
                SetDoTestRowUnused(rowIndex, pinTitle);
                return;
            }

            if (!RtvPhysicalIoClass.TryFindMappedDoSignal(slotBoardIndex, pinIndex, ref ioConfig, out int signalIndex, out string signalName, out bool isSecondTable))
            {
                SetDoTestRowUnused(rowIndex, pinTitle);
                return;
            }

            lbl_DIO_Title[rowIndex].BackColor = Color.DarkOliveGreen;
            lbl_DIO_Title[rowIndex].TextAlign = ContentAlignment.MiddleCenter;
            lbl_DIO_Title[rowIndex].UseCompatibleTextRendering = true;
            lbl_DIO_Title[rowIndex].Text = pinTitle;

            bool mapped;
            byte byteIndex;
            byte bitIndex;
            bool invert;
            if (isSecondTable)
                mapped = TryGetIoMapFromTable(ConstClass.SRM_DO_Names_2, signalIndex, out byteIndex, out bitIndex, out invert);
            else
                mapped = TryGetIoMapFromTable(ConstClass.SRM_DO_Names_1, signalIndex, out byteIndex, out bitIndex, out invert);

            byte logicalSignalId = GetSrmDoLogicalSignalId(signalIndex, isSecondTable);
            btn_OutMODE[rowIndex].Tag = logicalSignalId.ToString();
            btn_OutSt[rowIndex].Tag = logicalSignalId.ToString();

            if (!mapped || byteIndex >= SrmIoDigitalOutBytes)
            {
                SetDoTestRowUnused(rowIndex, pinTitle);
                return;
            }

            btn_OutMODE[rowIndex].Enabled = true;
            btn_OutSt[rowIndex].Enabled = true;

            bool on = Global_Class.BitStatus(DevSt->IO_Digital_OUT[byteIndex], bitIndex);
            if (invert)
                on = !on;

            if (on)
            {
                lbl_DIO_ST[rowIndex].BackColor = Color.Yellow;
                lbl_DIO_ST[rowIndex].Text = "ON";
            }
            else
            {
                lbl_DIO_ST[rowIndex].BackColor = Color.Silver;
                lbl_DIO_ST[rowIndex].Text = "OFF";
            }

            bool manual;
            if (byteIndex <= 4)
                manual = Global_Class.BitStatus(DevSt->IO_Digital_OUTMode_1[byteIndex], bitIndex);
            else
                manual = Global_Class.BitStatus(DevSt->IO_Digital_OUTMode_2[byteIndex - 5], bitIndex);

            if (manual)
            {
                lbl_DIO_MDOE[rowIndex].BackColor = Color.Tomato;
                lbl_DIO_MDOE[rowIndex].Text = "수동";
            }
            else
            {
                lbl_DIO_MDOE[rowIndex].BackColor = Color.White;
                lbl_DIO_MDOE[rowIndex].Text = "자동";
            }
        }

        private unsafe void UpdatePhysicalEmsDoTestRow(
            int rowIndex,
            int slotBoardIndex,
            int pinIndex,
            ref VEXI_DEFS.EMS_IOConfig ioConfig,
            bool hasIoConfig,
            VEXI_DEFS.TEMS_StatusRes* DevSt)
        {
            string pinTitle = RtvPhysicalIoClass.FormatPhysicalPinTitle(slotBoardIndex, pinIndex, false);

            if (lbl_RowNo != null)
            {
                lbl_RowNo[rowIndex].BackColor = SystemColors.Highlight;
                lbl_RowNo[rowIndex].ForeColor = Color.White;
                lbl_RowNo[rowIndex].TextAlign = ContentAlignment.MiddleCenter;
                lbl_RowNo[rowIndex].UseCompatibleTextRendering = true;
                lbl_RowNo[rowIndex].Text = FormatDoTestRowPinLabel(pinIndex);
            }

            if (!hasIoConfig)
            {
                SetDoTestRowUnused(rowIndex, pinTitle);
                return;
            }

            if (!RtvPhysicalIoClass.TryFindMappedDoSignal(slotBoardIndex, pinIndex, ref ioConfig, out int signalIndex, out string signalName, out bool isSecondTable))
            {
                SetDoTestRowUnused(rowIndex, pinTitle);
                return;
            }

            lbl_DIO_Title[rowIndex].BackColor = Color.DarkOliveGreen;
            lbl_DIO_Title[rowIndex].TextAlign = ContentAlignment.MiddleCenter;
            lbl_DIO_Title[rowIndex].UseCompatibleTextRendering = true;
            lbl_DIO_Title[rowIndex].Text = pinTitle;

            bool mapped = TryGetIoMapFromTable(ConstClass.EMS_DO_Names, signalIndex, out byte byteIndex, out byte bitIndex, out bool invert);
            byte logicalSignalId = GetEmsDoLogicalSignalId(signalIndex);
            btn_OutMODE[rowIndex].Tag = logicalSignalId.ToString();
            btn_OutSt[rowIndex].Tag = logicalSignalId.ToString();

            if (!mapped || byteIndex >= EmsIoDigitalOutBytes)
            {
                SetDoTestRowUnused(rowIndex, pinTitle);
                return;
            }

            btn_OutMODE[rowIndex].Enabled = true;
            btn_OutSt[rowIndex].Enabled = true;

            bool on = Global_Class.BitStatus(DevSt->IO_Digital_OUT[byteIndex], bitIndex);
            if (invert)
                on = !on;

            if (on)
            {
                lbl_DIO_ST[rowIndex].BackColor = Color.Yellow;
                lbl_DIO_ST[rowIndex].Text = "ON";
            }
            else
            {
                lbl_DIO_ST[rowIndex].BackColor = Color.Silver;
                lbl_DIO_ST[rowIndex].Text = "OFF";
            }

            bool manual = Global_Class.BitStatus(DevSt->IO_Digital_OUTMode[byteIndex], bitIndex);
            if (manual)
            {
                lbl_DIO_MDOE[rowIndex].BackColor = Color.Tomato;
                lbl_DIO_MDOE[rowIndex].Text = "수동";
            }
            else
            {
                lbl_DIO_MDOE[rowIndex].BackColor = Color.White;
                lbl_DIO_MDOE[rowIndex].Text = "자동";
            }
        }

        private unsafe void Display_Physical_Srm_DO_Test(VEXI_DEFS.TSRM_StatusRes* DevSt)
        {
            if (cb_PhyBoardSlot != null && cb_PhyBoardSlot.Items.Count == 0)
                RefreshPhysicalBoardSlotList();

            ApplyPhysicalIoConfigWhenReady();

            if (cb_PhyBoardSlot != null)
                cb_PhyBoardSlot.Visible = true;

            int slotBoardIndex = GetSelectedPhysicalBoardSlot();
            bool hasIoConfig = form_Main.COMMDataManager.DevRec.Flag_In_Srm_IOConfig;
            VEXI_DEFS.SRM_IOConfig ioConfig = form_Main.COMMDataManager.DevRec.srm_REC_IOConfig;
            byte boardType = RtvPhysicalIoClass.GetEffectiveBoardType(slotBoardIndex, ref ioConfig, hasIoConfig);
            RtvPhysicalIoClass.ResolvePhysicalPinCounts(slotBoardIndex, boardType, out int inPinCount, out int outPinCount);

            for (int row = 0; row < RtvDoTestMaxRows; row++)
            {
                if (row >= outPinCount)
                {
                    SetDoTestRowVisible(row, false);
                    continue;
                }

                SetDoTestRowVisible(row, true);
                UpdatePhysicalSrmDoTestRow(row, slotBoardIndex, row, ref ioConfig, hasIoConfig, DevSt);
            }
        }

        private unsafe void Display_Physical_Ems_DO_Test(VEXI_DEFS.TEMS_StatusRes* DevSt)
        {
            if (cb_PhyBoardSlot != null && cb_PhyBoardSlot.Items.Count == 0)
                RefreshPhysicalBoardSlotList();

            ApplyPhysicalIoConfigWhenReady();

            if (cb_PhyBoardSlot != null)
                cb_PhyBoardSlot.Visible = true;

            int slotBoardIndex = GetSelectedPhysicalBoardSlot();
            bool hasIoConfig = form_Main.COMMDataManager.DevRec.Flag_In_Ems_IOConfig;
            VEXI_DEFS.EMS_IOConfig ioConfig = form_Main.COMMDataManager.DevRec.ems_REC_IOConfig;
            byte boardType = RtvPhysicalIoClass.GetEffectiveBoardType(slotBoardIndex, ref ioConfig, hasIoConfig);
            RtvPhysicalIoClass.ResolvePhysicalPinCounts(slotBoardIndex, boardType, out int inPinCount, out int outPinCount);

            for (int row = 0; row < RtvDoTestMaxRows; row++)
            {
                if (row >= outPinCount)
                {
                    SetDoTestRowVisible(row, false);
                    continue;
                }

                SetDoTestRowVisible(row, true);
                UpdatePhysicalEmsDoTestRow(row, slotBoardIndex, row, ref ioConfig, hasIoConfig, DevSt);
            }
        }

        #region 컴포넌트 이벤트
        private void Form_SRMSt_Load(object sender, EventArgs e)
        {
            if (this.IsMdiChild)
            {
                form_Main = (Form_Main)this.MdiParent;
                                    }
                                    else
                                    {
                form_Main = (Form_Main)this.Owner;
            }
            RefreshPhysicalBoardSlotList();
            Display_DevSt();
        }
        #endregion

        #region 기능함수

        private unsafe void Display_Sub_DIO()
        {
            if (form_Main?.COMMDataManager == null)
                return;

            try
            {
                switch (form_Main.COMMDataManager.RX_DestDevType)
                {
                    case ConstClass.TYPE_SRM:
                        fixed (VEXI_DEFS.TSRM_StatusRes* DevSt = &form_Main.COMMDataManager.DevRec.srm_REC_SRMSt)
                        {
                            Display_Physical_Srm_DO_Test(DevSt);
                        }
                        break;
                    case ConstClass.TYPE_RTV:
                        fixed (VEXI_DEFS.TRTV_StatusRes* DevSt = &form_Main.COMMDataManager.DevRec.rtv_REC_RTVSt)
                        {
                            Display_Physical_Rtv_DO_Test(DevSt);
                        }
                        break;
                    case ConstClass.TYPE_EMS:
                        fixed (VEXI_DEFS.TEMS_StatusRes* DevSt = &form_Main.COMMDataManager.DevRec.ems_REC_EMSSt)
                        {
                            Display_Physical_Ems_DO_Test(DevSt);
                        }
                        break;
                }
            }
            catch (Exception)
            {
            }
        }

        private void Display_Init()
        {
            //Display_Sub_DIO
            for (byte i = 1; i <= 80; i++)
            {

                lbl_DIO_Title[i - 1].BackColor = Color.Gray;
                lbl_DIO_Title[i - 1].Text = "";

                lbl_DIO_ST[i - 1].BackColor = Color.Gray;
                lbl_DIO_ST[i - 1].Text = "";

                lbl_DIO_MDOE[i - 1].BackColor = Color.Gray;
                lbl_DIO_MDOE[i - 1].Text = "";

                btn_OutMODE[i - 1].Enabled = false;
                btn_OutSt[i - 1].Enabled = false;
            }
        }

        public unsafe void Display_DevSt()
        {
            if (form_Main?.COMMDataManager == null)
                return;

            if ((form_Main.COMMDataManager.DevRec.Flag_In_DevStatus) && (form_Main.COMMDataManager.CommSt != 0))
            {
                Display_Sub_DIO();
            } else
            {
                Display_Init();
                Display_Sub_DIO();
            }
        }
        #endregion

        private void Btn_ModeCtrl_1_Click(object sender, EventArgs e)
        {
            Button bt = sender as Button;
            if (bt == null) return;

            byte signalId = Convert.ToByte(bt.Tag.ToString());
            if (signalId == 0)
                return;

            Do_Ctrl_Mode(signalId);
        }

        private unsafe void Do_Ctrl_Mode(byte TmpSignalID)
        {
            dev_REC_DO_Test.CtrlFlag = 0x01;
            dev_REC_DO_Test.OutCtrl_ID = 0;
            dev_REC_DO_Test.OutCtrl_Value = 0;


            dev_REC_DO_Test.OutMode_ID = TmpSignalID;

            switch (form_Main.COMMDataManager.RX_DestDevType)
            {
                case ConstClass.TYPE_SRM:
                    fixed (VEXI_DEFS.TSRM_StatusRes* DevSt = &form_Main.COMMDataManager.DevRec.srm_REC_SRMSt)
                    {
                        if (TryGetSrmDoModeBit(DevSt, TmpSignalID, out bool manual))
                        {
                            dev_REC_DO_Test.OutMode_Value = manual ? (byte)0 : (byte)1;
                        }
                    }
                    break;
                case ConstClass.TYPE_RTV:
                    fixed (VEXI_DEFS.TRTV_StatusRes* DevSt = &form_Main.COMMDataManager.DevRec.rtv_REC_RTVSt)
                    {
                        if (TryGetRtvDoModeBit(DevSt, TmpSignalID, out bool manual))
                        {
                            dev_REC_DO_Test.OutMode_Value = manual ? (byte)0 : (byte)1;
                        }
                    }
                    break;
                case ConstClass.TYPE_EMS:
                    fixed (VEXI_DEFS.TEMS_StatusRes* DevSt = &form_Main.COMMDataManager.DevRec.ems_REC_EMSSt)
                    {
                        if (TryGetEmsDoModeBit(DevSt, TmpSignalID, out bool manual))
                        {
                            dev_REC_DO_Test.OutMode_Value = manual ? (byte)0 : (byte)1;
                        }
                    }
                    break;
            }
            form_Main.COMMDataManager.ADD_TxUserData(ConstClass.TYPE_02, 0x00, ConstClass.CMD1_01, ConstClass.CMD2_16, dev_REC_DO_Test);
        }

        private unsafe void Do_Ctrl_AllAutoMode()
        {
            dev_REC_DO_Test.CtrlFlag = 0x01;
            dev_REC_DO_Test.OutCtrl_ID = 0;
            dev_REC_DO_Test.OutCtrl_Value = 0;
            dev_REC_DO_Test.OutMode_ID = 0xFF;
            dev_REC_DO_Test.OutMode_Value = 0;
            form_Main.COMMDataManager.ADD_TxUserData(ConstClass.TYPE_02, 0x00, ConstClass.CMD1_01, ConstClass.CMD2_16, dev_REC_DO_Test);
        }

        private unsafe void Do_Ctrl_St(byte TmpSignalID)
        {
            dev_REC_DO_Test.CtrlFlag = 0x02;
            dev_REC_DO_Test.OutMode_ID = 0;
            dev_REC_DO_Test.OutMode_Value = 0;

            dev_REC_DO_Test.OutCtrl_ID = TmpSignalID;

            switch (form_Main.COMMDataManager.RX_DestDevType)
            {
                case ConstClass.TYPE_SRM:
                    fixed (VEXI_DEFS.TSRM_StatusRes* DevSt = &form_Main.COMMDataManager.DevRec.srm_REC_SRMSt)
                    {
                        if (TryGetSrmDoOutputBit(DevSt, TmpSignalID, out bool on))
                        {
                            dev_REC_DO_Test.OutCtrl_Value = on ? (byte)0 : (byte)1;
                        }
                    }
                    break;
                case ConstClass.TYPE_RTV:
                    fixed (VEXI_DEFS.TRTV_StatusRes* DevSt = &form_Main.COMMDataManager.DevRec.rtv_REC_RTVSt)
                    {
                        if (TryGetRtvDoOutputBit(DevSt, TmpSignalID, out bool on))
                        {
                            dev_REC_DO_Test.OutCtrl_Value = on ? (byte)0 : (byte)1;
                        }
                    }
                    break;
                case ConstClass.TYPE_EMS:
                    fixed (VEXI_DEFS.TEMS_StatusRes* DevSt = &form_Main.COMMDataManager.DevRec.ems_REC_EMSSt)
                    {
                        if (TryGetEmsDoOutputBit(DevSt, TmpSignalID, out bool on))
                        {
                            dev_REC_DO_Test.OutCtrl_Value = on ? (byte)0 : (byte)1;
                        }
                    }
                    break;
            }
            form_Main.COMMDataManager.ADD_TxUserData(ConstClass.TYPE_02, 0x00, ConstClass.CMD1_01, ConstClass.CMD2_16, dev_REC_DO_Test);
        }

        private void Btn_DOCtrl_1_Click(object sender, EventArgs e)
        {
            Button bt = sender as Button;
            if (bt == null) return;

            byte signalId = Convert.ToByte(bt.Tag.ToString());
            if (signalId == 0)
                return;

            Do_Ctrl_St(signalId);
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            Do_Ctrl_AllAutoMode();
        }
    }
}
