namespace OEM.PressurizationStationPro
{
    partial class FrmMain
    {
        /// <summary>
        /// 必需的设计器变量。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 清理所有正在使用的资源。
        /// </summary>
        /// <param name="disposing">如果应释放托管资源，为 true；否则为 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows 窗体设计器生成的代码

        /// <summary>
        /// 设计器支持所需的方法 - 不要修改
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmMain));
            this.TopPanel = new System.Windows.Forms.Panel();
            this.btn_Exit = new System.Windows.Forms.Button();
            this.lbl_User = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.lbl_Time = new System.Windows.Forms.Label();
            this.btn_Report = new System.Windows.Forms.Button();
            this.btn_History = new System.Windows.Forms.Button();
            this.btn_ParamSet = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.MainPanel = new System.Windows.Forms.Panel();
            this.label46 = new System.Windows.Forms.Label();
            this.label51 = new System.Windows.Forms.Label();
            this.label42 = new System.Windows.Forms.Label();
            this.label38 = new System.Windows.Forms.Label();
            this.btn_SysReset = new System.Windows.Forms.Button();
            this.btn_Pump2 = new System.Windows.Forms.Button();
            this.btn_Pump1 = new System.Windows.Forms.Button();
            this.btn_UserLogin = new System.Windows.Forms.Button();
            this.toggle_Pump2 = new xbd.ControlLib.xbdToggle();
            this.toggle_Pump1 = new xbd.ControlLib.xbdToggle();
            this.motor_Pump1 = new xbd.ControlLib.xbdMotor();
            this.motor_Pump2 = new xbd.ControlLib.xbdMotor();
            this.pictureBox3 = new System.Windows.Forms.PictureBox();
            this.xbdFlowControl4 = new xbd.ControlLib.xbdFlowControl();
            this.xbdFlowControl7 = new xbd.ControlLib.xbdFlowControl();
            this.xbdFlowControl5 = new xbd.ControlLib.xbdFlowControl();
            this.label29 = new System.Windows.Forms.Label();
            this.label28 = new System.Windows.Forms.Label();
            this.wave_Tank2 = new xbd.ControlLib.xbdWave();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.wave_Tank1 = new xbd.ControlLib.xbdWave();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.label33 = new System.Windows.Forms.Label();
            this.lbl_TempOut = new System.Windows.Forms.Label();
            this.label44 = new System.Windows.Forms.Label();
            this.lbl_PreTankOut = new System.Windows.Forms.Label();
            this.lbl_TempIn2 = new System.Windows.Forms.Label();
            this.label48 = new System.Windows.Forms.Label();
            this.label49 = new System.Windows.Forms.Label();
            this.label47 = new System.Windows.Forms.Label();
            this.label40 = new System.Windows.Forms.Label();
            this.lbl_TempIn1 = new System.Windows.Forms.Label();
            this.label43 = new System.Windows.Forms.Label();
            this.label39 = new System.Windows.Forms.Label();
            this.label36 = new System.Windows.Forms.Label();
            this.label35 = new System.Windows.Forms.Label();
            this.label32 = new System.Windows.Forms.Label();
            this.label31 = new System.Windows.Forms.Label();
            this.label27 = new System.Windows.Forms.Label();
            this.valve_Out = new xbd.ControlLib.xbdValve();
            this.valve_In = new xbd.ControlLib.xbdValve();
            this.label30 = new System.Windows.Forms.Label();
            this.label26 = new System.Windows.Forms.Label();
            this.pump_In2 = new xbd.ControlLib.xbdPump();
            this.pump_In1 = new xbd.ControlLib.xbdPump();
            this.xbdFlowControl3 = new xbd.ControlLib.xbdFlowControl();
            this.xbdFlowControl11 = new xbd.ControlLib.xbdFlowControl();
            this.xbdFlowControl2 = new xbd.ControlLib.xbdFlowControl();
            this.xbdFlowControl9 = new xbd.ControlLib.xbdFlowControl();
            this.xbdFlowControl8 = new xbd.ControlLib.xbdFlowControl();
            this.xbdFlowControl6 = new xbd.ControlLib.xbdFlowControl();
            this.xbdFlowControl1 = new xbd.ControlLib.xbdFlowControl();
            this.panel3 = new System.Windows.Forms.Panel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.lbl_PressureOut = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.meter_PressureOut = new xbd.ControlLib.xbdAnalogMeter();
            this.panel5 = new System.Windows.Forms.Panel();
            this.label10 = new System.Windows.Forms.Label();
            this.label22 = new System.Windows.Forms.Label();
            this.label25 = new System.Windows.Forms.Label();
            this.lbl_PressureTankOut = new System.Windows.Forms.Label();
            this.label19 = new System.Windows.Forms.Label();
            this.lbl_LevelTank2 = new System.Windows.Forms.Label();
            this.label16 = new System.Windows.Forms.Label();
            this.lbl_PressureTank2 = new System.Windows.Forms.Label();
            this.lbl_LevelTank1 = new System.Windows.Forms.Label();
            this.lbl_PressureTank1 = new System.Windows.Forms.Label();
            this.label23 = new System.Windows.Forms.Label();
            this.label20 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.label17 = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.panel6 = new System.Windows.Forms.Panel();
            this.vsp_Panel = new AForge.Controls.VideoSourcePlayer();
            this.panel4 = new System.Windows.Forms.Panel();
            this.led_SysAlarmState = new xbd.ControlLib.xbdState();
            this.led_RunState = new xbd.ControlLib.xbdState();
            this.led_PLCState = new xbd.ControlLib.xbdState();
            this.label7 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.lbl_PressureIn = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.meter_PressureIn = new xbd.ControlLib.xbdAnalogMeter();
            this.xbdFlowControl10 = new xbd.ControlLib.xbdFlowControl();
            this.ms_TempOut = new OEM.PressurizationStationPro.MeterShow();
            this.ms_PressureTank2 = new OEM.PressurizationStationPro.MeterShow();
            this.ms_PressureTank1 = new OEM.PressurizationStationPro.MeterShow();
            this.ms_PressureTankOut = new OEM.PressurizationStationPro.MeterShow();
            this.ms_TempIn2 = new OEM.PressurizationStationPro.MeterShow();
            this.ms_TempIn1 = new OEM.PressurizationStationPro.MeterShow();
            this.TopPanel.SuspendLayout();
            this.MainPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.panel3.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panel5.SuspendLayout();
            this.panel6.SuspendLayout();
            this.panel4.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // TopPanel
            // 
            this.TopPanel.BackgroundImage = global::OEM.PressurizationStationPro.Properties.Resources.TopPanel;
            this.TopPanel.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.TopPanel.Controls.Add(this.btn_Exit);
            this.TopPanel.Controls.Add(this.lbl_User);
            this.TopPanel.Controls.Add(this.label2);
            this.TopPanel.Controls.Add(this.lbl_Time);
            this.TopPanel.Controls.Add(this.btn_Report);
            this.TopPanel.Controls.Add(this.btn_History);
            this.TopPanel.Controls.Add(this.btn_ParamSet);
            this.TopPanel.Controls.Add(this.label1);
            this.TopPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.TopPanel.Location = new System.Drawing.Point(0, 0);
            this.TopPanel.Name = "TopPanel";
            this.TopPanel.Size = new System.Drawing.Size(1280, 77);
            this.TopPanel.TabIndex = 0;
            this.TopPanel.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Panel_MouseDown);
            this.TopPanel.MouseMove += new System.Windows.Forms.MouseEventHandler(this.Panel_MouseMove);
            // 
            // btn_Exit
            // 
            this.btn_Exit.BackgroundImage = global::OEM.PressurizationStationPro.Properties.Resources.Border;
            this.btn_Exit.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btn_Exit.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btn_Exit.FlatAppearance.BorderSize = 0;
            this.btn_Exit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Exit.ForeColor = System.Drawing.Color.White;
            this.btn_Exit.Location = new System.Drawing.Point(1191, 14);
            this.btn_Exit.Name = "btn_Exit";
            this.btn_Exit.Size = new System.Drawing.Size(77, 31);
            this.btn_Exit.TabIndex = 1;
            this.btn_Exit.Text = "退出系统";
            this.btn_Exit.UseVisualStyleBackColor = true;
            this.btn_Exit.Click += new System.EventHandler(this.btn_Exit_Click);
            // 
            // lbl_User
            // 
            this.lbl_User.BackColor = System.Drawing.Color.Transparent;
            this.lbl_User.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lbl_User.ForeColor = System.Drawing.Color.White;
            this.lbl_User.Location = new System.Drawing.Point(106, 52);
            this.lbl_User.Name = "lbl_User";
            this.lbl_User.Size = new System.Drawing.Size(226, 24);
            this.lbl_User.TabIndex = 0;
            this.lbl_User.Text = "未登录";
            this.lbl_User.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lbl_User.Click += new System.EventHandler(this.lbl_User_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(12, 54);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(107, 20);
            this.label2.TabIndex = 0;
            this.label2.Text = "当前登录用户：";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_Time
            // 
            this.lbl_Time.AutoSize = true;
            this.lbl_Time.BackColor = System.Drawing.Color.Transparent;
            this.lbl_Time.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lbl_Time.ForeColor = System.Drawing.Color.White;
            this.lbl_Time.Location = new System.Drawing.Point(1085, 54);
            this.lbl_Time.Name = "lbl_Time";
            this.lbl_Time.Size = new System.Drawing.Size(189, 20);
            this.lbl_Time.TabIndex = 0;
            this.lbl_Time.Text = "2000-08-03 00:00:00 星期五";
            this.lbl_Time.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btn_Report
            // 
            this.btn_Report.BackgroundImage = global::OEM.PressurizationStationPro.Properties.Resources.Border;
            this.btn_Report.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btn_Report.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btn_Report.FlatAppearance.BorderSize = 0;
            this.btn_Report.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Report.ForeColor = System.Drawing.Color.White;
            this.btn_Report.Location = new System.Drawing.Point(1089, 14);
            this.btn_Report.Name = "btn_Report";
            this.btn_Report.Size = new System.Drawing.Size(77, 31);
            this.btn_Report.TabIndex = 1;
            this.btn_Report.Text = "数据报表";
            this.btn_Report.UseVisualStyleBackColor = true;
            this.btn_Report.Click += new System.EventHandler(this.btn_Report_Click);
            // 
            // btn_History
            // 
            this.btn_History.BackgroundImage = global::OEM.PressurizationStationPro.Properties.Resources.Border;
            this.btn_History.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btn_History.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btn_History.FlatAppearance.BorderSize = 0;
            this.btn_History.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_History.ForeColor = System.Drawing.Color.White;
            this.btn_History.Location = new System.Drawing.Point(123, 14);
            this.btn_History.Name = "btn_History";
            this.btn_History.Size = new System.Drawing.Size(77, 31);
            this.btn_History.TabIndex = 1;
            this.btn_History.Text = "历史记录";
            this.btn_History.UseVisualStyleBackColor = true;
            this.btn_History.Click += new System.EventHandler(this.btn_History_Click);
            // 
            // btn_ParamSet
            // 
            this.btn_ParamSet.BackgroundImage = global::OEM.PressurizationStationPro.Properties.Resources.Border;
            this.btn_ParamSet.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btn_ParamSet.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btn_ParamSet.FlatAppearance.BorderSize = 0;
            this.btn_ParamSet.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_ParamSet.ForeColor = System.Drawing.Color.White;
            this.btn_ParamSet.Location = new System.Drawing.Point(21, 14);
            this.btn_ParamSet.Name = "btn_ParamSet";
            this.btn_ParamSet.Size = new System.Drawing.Size(77, 31);
            this.btn_ParamSet.TabIndex = 1;
            this.btn_ParamSet.Text = "参数设置";
            this.btn_ParamSet.UseVisualStyleBackColor = true;
            this.btn_ParamSet.Click += new System.EventHandler(this.btn_ParamSet_Click);
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("微软雅黑", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(445, 13);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(392, 41);
            this.label1.TabIndex = 0;
            this.label1.Text = "加压站SCADA监控系统";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.label1.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Panel_MouseDown);
            this.label1.MouseMove += new System.Windows.Forms.MouseEventHandler(this.Panel_MouseMove);
            // 
            // MainPanel
            // 
            this.MainPanel.Controls.Add(this.label46);
            this.MainPanel.Controls.Add(this.label51);
            this.MainPanel.Controls.Add(this.label42);
            this.MainPanel.Controls.Add(this.label38);
            this.MainPanel.Controls.Add(this.btn_SysReset);
            this.MainPanel.Controls.Add(this.btn_Pump2);
            this.MainPanel.Controls.Add(this.btn_Pump1);
            this.MainPanel.Controls.Add(this.btn_UserLogin);
            this.MainPanel.Controls.Add(this.toggle_Pump2);
            this.MainPanel.Controls.Add(this.toggle_Pump1);
            this.MainPanel.Controls.Add(this.motor_Pump1);
            this.MainPanel.Controls.Add(this.motor_Pump2);
            this.MainPanel.Controls.Add(this.pictureBox3);
            this.MainPanel.Controls.Add(this.xbdFlowControl4);
            this.MainPanel.Controls.Add(this.xbdFlowControl7);
            this.MainPanel.Controls.Add(this.xbdFlowControl5);
            this.MainPanel.Controls.Add(this.label29);
            this.MainPanel.Controls.Add(this.label28);
            this.MainPanel.Controls.Add(this.wave_Tank2);
            this.MainPanel.Controls.Add(this.pictureBox2);
            this.MainPanel.Controls.Add(this.wave_Tank1);
            this.MainPanel.Controls.Add(this.pictureBox1);
            this.MainPanel.Controls.Add(this.label33);
            this.MainPanel.Controls.Add(this.lbl_TempOut);
            this.MainPanel.Controls.Add(this.label44);
            this.MainPanel.Controls.Add(this.lbl_PreTankOut);
            this.MainPanel.Controls.Add(this.lbl_TempIn2);
            this.MainPanel.Controls.Add(this.label48);
            this.MainPanel.Controls.Add(this.label49);
            this.MainPanel.Controls.Add(this.label47);
            this.MainPanel.Controls.Add(this.label40);
            this.MainPanel.Controls.Add(this.lbl_TempIn1);
            this.MainPanel.Controls.Add(this.label43);
            this.MainPanel.Controls.Add(this.label39);
            this.MainPanel.Controls.Add(this.label36);
            this.MainPanel.Controls.Add(this.label35);
            this.MainPanel.Controls.Add(this.label32);
            this.MainPanel.Controls.Add(this.label31);
            this.MainPanel.Controls.Add(this.label27);
            this.MainPanel.Controls.Add(this.valve_Out);
            this.MainPanel.Controls.Add(this.valve_In);
            this.MainPanel.Controls.Add(this.label30);
            this.MainPanel.Controls.Add(this.label26);
            this.MainPanel.Controls.Add(this.pump_In2);
            this.MainPanel.Controls.Add(this.pump_In1);
            this.MainPanel.Controls.Add(this.xbdFlowControl3);
            this.MainPanel.Controls.Add(this.xbdFlowControl11);
            this.MainPanel.Controls.Add(this.xbdFlowControl2);
            this.MainPanel.Controls.Add(this.xbdFlowControl9);
            this.MainPanel.Controls.Add(this.xbdFlowControl8);
            this.MainPanel.Controls.Add(this.xbdFlowControl6);
            this.MainPanel.Controls.Add(this.xbdFlowControl1);
            this.MainPanel.Controls.Add(this.panel3);
            this.MainPanel.Controls.Add(this.panel2);
            this.MainPanel.Controls.Add(this.panel5);
            this.MainPanel.Controls.Add(this.panel6);
            this.MainPanel.Controls.Add(this.panel4);
            this.MainPanel.Controls.Add(this.panel1);
            this.MainPanel.Controls.Add(this.xbdFlowControl10);
            this.MainPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.MainPanel.Location = new System.Drawing.Point(0, 77);
            this.MainPanel.Name = "MainPanel";
            this.MainPanel.Size = new System.Drawing.Size(1280, 643);
            this.MainPanel.TabIndex = 1;
            // 
            // label46
            // 
            this.label46.AutoSize = true;
            this.label46.ForeColor = System.Drawing.Color.White;
            this.label46.Location = new System.Drawing.Point(329, 369);
            this.label46.Name = "label46";
            this.label46.Size = new System.Drawing.Size(23, 20);
            this.label46.TabIndex = 6;
            this.label46.Text = "℃";
            // 
            // label51
            // 
            this.label51.AutoSize = true;
            this.label51.ForeColor = System.Drawing.Color.White;
            this.label51.Location = new System.Drawing.Point(978, 333);
            this.label51.Name = "label51";
            this.label51.Size = new System.Drawing.Size(31, 20);
            this.label51.TabIndex = 6;
            this.label51.Text = "bar";
            // 
            // label42
            // 
            this.label42.AutoSize = true;
            this.label42.ForeColor = System.Drawing.Color.White;
            this.label42.Location = new System.Drawing.Point(322, 250);
            this.label42.Name = "label42";
            this.label42.Size = new System.Drawing.Size(23, 20);
            this.label42.TabIndex = 6;
            this.label42.Text = "℃";
            // 
            // label38
            // 
            this.label38.AutoSize = true;
            this.label38.ForeColor = System.Drawing.Color.White;
            this.label38.Location = new System.Drawing.Point(313, 98);
            this.label38.Name = "label38";
            this.label38.Size = new System.Drawing.Size(23, 20);
            this.label38.TabIndex = 6;
            this.label38.Text = "℃";
            // 
            // btn_SysReset
            // 
            this.btn_SysReset.BackgroundImage = global::OEM.PressurizationStationPro.Properties.Resources.Border;
            this.btn_SysReset.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btn_SysReset.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btn_SysReset.FlatAppearance.BorderSize = 0;
            this.btn_SysReset.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_SysReset.ForeColor = System.Drawing.Color.White;
            this.btn_SysReset.Location = new System.Drawing.Point(940, 17);
            this.btn_SysReset.Name = "btn_SysReset";
            this.btn_SysReset.Size = new System.Drawing.Size(92, 39);
            this.btn_SysReset.TabIndex = 1;
            this.btn_SysReset.Text = "系统复位";
            this.btn_SysReset.UseVisualStyleBackColor = true;
            this.btn_SysReset.Click += new System.EventHandler(this.btn_SysReset_Click);
            // 
            // btn_Pump2
            // 
            this.btn_Pump2.BackgroundImage = global::OEM.PressurizationStationPro.Properties.Resources.Border;
            this.btn_Pump2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btn_Pump2.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btn_Pump2.FlatAppearance.BorderSize = 0;
            this.btn_Pump2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Pump2.ForeColor = System.Drawing.Color.White;
            this.btn_Pump2.Location = new System.Drawing.Point(761, 360);
            this.btn_Pump2.Name = "btn_Pump2";
            this.btn_Pump2.Size = new System.Drawing.Size(82, 38);
            this.btn_Pump2.TabIndex = 1;
            this.btn_Pump2.Text = "启动";
            this.btn_Pump2.UseVisualStyleBackColor = true;
            this.btn_Pump2.Click += new System.EventHandler(this.btn_Pump2_Click);
            // 
            // btn_Pump1
            // 
            this.btn_Pump1.BackgroundImage = global::OEM.PressurizationStationPro.Properties.Resources.Border;
            this.btn_Pump1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btn_Pump1.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btn_Pump1.FlatAppearance.BorderSize = 0;
            this.btn_Pump1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Pump1.ForeColor = System.Drawing.Color.White;
            this.btn_Pump1.Location = new System.Drawing.Point(559, 363);
            this.btn_Pump1.Name = "btn_Pump1";
            this.btn_Pump1.Size = new System.Drawing.Size(82, 38);
            this.btn_Pump1.TabIndex = 1;
            this.btn_Pump1.Text = "启动";
            this.btn_Pump1.UseVisualStyleBackColor = true;
            this.btn_Pump1.Click += new System.EventHandler(this.btn_Pump1_Click);
            // 
            // btn_UserLogin
            // 
            this.btn_UserLogin.BackgroundImage = global::OEM.PressurizationStationPro.Properties.Resources.Border;
            this.btn_UserLogin.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btn_UserLogin.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btn_UserLogin.FlatAppearance.BorderSize = 0;
            this.btn_UserLogin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_UserLogin.ForeColor = System.Drawing.Color.White;
            this.btn_UserLogin.Location = new System.Drawing.Point(827, 14);
            this.btn_UserLogin.Name = "btn_UserLogin";
            this.btn_UserLogin.Size = new System.Drawing.Size(92, 39);
            this.btn_UserLogin.TabIndex = 1;
            this.btn_UserLogin.Text = "用户登录";
            this.btn_UserLogin.UseVisualStyleBackColor = true;
            this.btn_UserLogin.Click += new System.EventHandler(this.btn_UserLogin_Click);
            // 
            // toggle_Pump2
            // 
            this.toggle_Pump2.Checked = false;
            this.toggle_Pump2.FalseColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.toggle_Pump2.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.toggle_Pump2.Location = new System.Drawing.Point(348, 252);
            this.toggle_Pump2.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.toggle_Pump2.Name = "toggle_Pump2";
            this.toggle_Pump2.Size = new System.Drawing.Size(77, 33);
            this.toggle_Pump2.SwitchType = xbd.ControlLib.SwitchType.Quadrilateral;
            this.toggle_Pump2.TabIndex = 12;
            this.toggle_Pump2.Texts = null;
            this.toggle_Pump2.TrueColor = System.Drawing.Color.LimeGreen;
            this.toggle_Pump2.CheckedChanged += new System.EventHandler(this.toggle_Pump2_CheckedChanged);
            // 
            // toggle_Pump1
            // 
            this.toggle_Pump1.Checked = false;
            this.toggle_Pump1.FalseColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.toggle_Pump1.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.toggle_Pump1.Location = new System.Drawing.Point(348, 101);
            this.toggle_Pump1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.toggle_Pump1.Name = "toggle_Pump1";
            this.toggle_Pump1.Size = new System.Drawing.Size(77, 33);
            this.toggle_Pump1.SwitchType = xbd.ControlLib.SwitchType.Quadrilateral;
            this.toggle_Pump1.TabIndex = 12;
            this.toggle_Pump1.Texts = null;
            this.toggle_Pump1.TrueColor = System.Drawing.Color.LimeGreen;
            this.toggle_Pump1.CheckedChanged += new System.EventHandler(this.toggle_Pump1_CheckedChanged);
            // 
            // motor_Pump1
            // 
            this.motor_Pump1.Font = new System.Drawing.Font("微软雅黑", 10.5F);
            this.motor_Pump1.Location = new System.Drawing.Point(489, 321);
            this.motor_Pump1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.motor_Pump1.Name = "motor_Pump1";
            this.motor_Pump1.PumpState = xbd.ControlLib.PumpState.停止;
            this.motor_Pump1.Size = new System.Drawing.Size(74, 113);
            this.motor_Pump1.TabIndex = 11;
            // 
            // motor_Pump2
            // 
            this.motor_Pump2.Font = new System.Drawing.Font("微软雅黑", 10.5F);
            this.motor_Pump2.Location = new System.Drawing.Point(691, 321);
            this.motor_Pump2.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.motor_Pump2.Name = "motor_Pump2";
            this.motor_Pump2.PumpState = xbd.ControlLib.PumpState.停止;
            this.motor_Pump2.Size = new System.Drawing.Size(74, 113);
            this.motor_Pump2.TabIndex = 11;
            // 
            // pictureBox3
            // 
            this.pictureBox3.Image = global::OEM.PressurizationStationPro.Properties.Resources.Sensor;
            this.pictureBox3.Location = new System.Drawing.Point(920, 373);
            this.pictureBox3.Name = "pictureBox3";
            this.pictureBox3.Size = new System.Drawing.Size(42, 48);
            this.pictureBox3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox3.TabIndex = 9;
            this.pictureBox3.TabStop = false;
            // 
            // xbdFlowControl4
            // 
            this.xbdFlowControl4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(9)))), ((int)(((byte)(45)))));
            this.xbdFlowControl4.ColorPipeLineCenter = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(135)))), ((int)(((byte)(69)))));
            this.xbdFlowControl4.EdgeColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(9)))), ((int)(((byte)(45)))));
            this.xbdFlowControl4.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.xbdFlowControl4.LineCenterColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(9)))), ((int)(((byte)(45)))));
            this.xbdFlowControl4.Location = new System.Drawing.Point(690, 228);
            this.xbdFlowControl4.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.xbdFlowControl4.MoveSpeed = 0.2F;
            this.xbdFlowControl4.Name = "xbdFlowControl4";
            this.xbdFlowControl4.PipeLineActive = true;
            this.xbdFlowControl4.PipeLineGap = 2;
            this.xbdFlowControl4.PipeLineLength = 2;
            this.xbdFlowControl4.PipeLineStyle = xbd.ControlLib.DirectionStyle.Vertical;
            this.xbdFlowControl4.PipeLineWidth = 5;
            this.xbdFlowControl4.PipeTurnLeft = xbd.ControlLib.PipeTurnDirection.Left;
            this.xbdFlowControl4.PipeTurnRight = xbd.ControlLib.PipeTurnDirection.Down;
            this.xbdFlowControl4.Size = new System.Drawing.Size(10, 53);
            this.xbdFlowControl4.TabIndex = 4;
            // 
            // xbdFlowControl7
            // 
            this.xbdFlowControl7.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(9)))), ((int)(((byte)(45)))));
            this.xbdFlowControl7.ColorPipeLineCenter = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(135)))), ((int)(((byte)(69)))));
            this.xbdFlowControl7.EdgeColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(9)))), ((int)(((byte)(45)))));
            this.xbdFlowControl7.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.xbdFlowControl7.LineCenterColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(9)))), ((int)(((byte)(45)))));
            this.xbdFlowControl7.Location = new System.Drawing.Point(1018, 295);
            this.xbdFlowControl7.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.xbdFlowControl7.MoveSpeed = 0.2F;
            this.xbdFlowControl7.Name = "xbdFlowControl7";
            this.xbdFlowControl7.PipeLineActive = true;
            this.xbdFlowControl7.PipeLineGap = 2;
            this.xbdFlowControl7.PipeLineLength = 2;
            this.xbdFlowControl7.PipeLineStyle = xbd.ControlLib.DirectionStyle.Vertical;
            this.xbdFlowControl7.PipeLineWidth = 5;
            this.xbdFlowControl7.PipeTurnLeft = xbd.ControlLib.PipeTurnDirection.Left;
            this.xbdFlowControl7.PipeTurnRight = xbd.ControlLib.PipeTurnDirection.Left;
            this.xbdFlowControl7.Size = new System.Drawing.Size(10, 122);
            this.xbdFlowControl7.TabIndex = 4;
            // 
            // xbdFlowControl5
            // 
            this.xbdFlowControl5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(9)))), ((int)(((byte)(45)))));
            this.xbdFlowControl5.ColorPipeLineCenter = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(135)))), ((int)(((byte)(69)))));
            this.xbdFlowControl5.EdgeColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(9)))), ((int)(((byte)(45)))));
            this.xbdFlowControl5.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.xbdFlowControl5.LineCenterColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(9)))), ((int)(((byte)(45)))));
            this.xbdFlowControl5.Location = new System.Drawing.Point(924, 228);
            this.xbdFlowControl5.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.xbdFlowControl5.MoveSpeed = 0.2F;
            this.xbdFlowControl5.Name = "xbdFlowControl5";
            this.xbdFlowControl5.PipeLineActive = true;
            this.xbdFlowControl5.PipeLineGap = 2;
            this.xbdFlowControl5.PipeLineLength = 2;
            this.xbdFlowControl5.PipeLineStyle = xbd.ControlLib.DirectionStyle.Vertical;
            this.xbdFlowControl5.PipeLineWidth = 5;
            this.xbdFlowControl5.PipeTurnLeft = xbd.ControlLib.PipeTurnDirection.Left;
            this.xbdFlowControl5.PipeTurnRight = xbd.ControlLib.PipeTurnDirection.Right;
            this.xbdFlowControl5.Size = new System.Drawing.Size(10, 72);
            this.xbdFlowControl5.TabIndex = 4;
            // 
            // label29
            // 
            this.label29.AutoSize = true;
            this.label29.ForeColor = System.Drawing.Color.White;
            this.label29.Location = new System.Drawing.Point(836, 114);
            this.label29.Name = "label29";
            this.label29.Size = new System.Drawing.Size(54, 20);
            this.label29.TabIndex = 8;
            this.label29.Text = "2#水箱";
            // 
            // label28
            // 
            this.label28.AutoSize = true;
            this.label28.ForeColor = System.Drawing.Color.White;
            this.label28.Location = new System.Drawing.Point(598, 114);
            this.label28.Name = "label28";
            this.label28.Size = new System.Drawing.Size(54, 20);
            this.label28.TabIndex = 8;
            this.label28.Text = "1#水箱";
            // 
            // wave_Tank2
            // 
            this.wave_Tank2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(123)))), ((int)(((byte)(138)))), ((int)(((byte)(214)))));
            this.wave_Tank2.ConerRadius = 10;
            this.wave_Tank2.FillColor = System.Drawing.Color.Transparent;
            this.wave_Tank2.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.wave_Tank2.ForeColor = System.Drawing.Color.White;
            this.wave_Tank2.IsRadius = true;
            this.wave_Tank2.IsRectangle = true;
            this.wave_Tank2.IsShowRect = false;
            this.wave_Tank2.Location = new System.Drawing.Point(996, 130);
            this.wave_Tank2.MaxValue = 100;
            this.wave_Tank2.Name = "wave_Tank2";
            this.wave_Tank2.RectColor = System.Drawing.Color.White;
            this.wave_Tank2.RectWidth = 4;
            this.wave_Tank2.Size = new System.Drawing.Size(56, 107);
            this.wave_Tank2.TabIndex = 10;
            this.wave_Tank2.Value = 0;
            this.wave_Tank2.ValueColor = System.Drawing.Color.Lime;
            // 
            // pictureBox2
            // 
            this.pictureBox2.Image = global::OEM.PressurizationStationPro.Properties.Resources.Tank;
            this.pictureBox2.Location = new System.Drawing.Point(827, 130);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(167, 107);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox2.TabIndex = 9;
            this.pictureBox2.TabStop = false;
            // 
            // wave_Tank1
            // 
            this.wave_Tank1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(123)))), ((int)(((byte)(138)))), ((int)(((byte)(214)))));
            this.wave_Tank1.ConerRadius = 10;
            this.wave_Tank1.FillColor = System.Drawing.Color.Transparent;
            this.wave_Tank1.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.wave_Tank1.ForeColor = System.Drawing.Color.White;
            this.wave_Tank1.IsRadius = true;
            this.wave_Tank1.IsRectangle = true;
            this.wave_Tank1.IsShowRect = false;
            this.wave_Tank1.Location = new System.Drawing.Point(761, 130);
            this.wave_Tank1.MaxValue = 100;
            this.wave_Tank1.Name = "wave_Tank1";
            this.wave_Tank1.RectColor = System.Drawing.Color.White;
            this.wave_Tank1.RectWidth = 4;
            this.wave_Tank1.Size = new System.Drawing.Size(56, 107);
            this.wave_Tank1.TabIndex = 10;
            this.wave_Tank1.Value = 0;
            this.wave_Tank1.ValueColor = System.Drawing.Color.Lime;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::OEM.PressurizationStationPro.Properties.Resources.Tank;
            this.pictureBox1.Location = new System.Drawing.Point(592, 130);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(167, 107);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 9;
            this.pictureBox1.TabStop = false;
            // 
            // label33
            // 
            this.label33.AutoSize = true;
            this.label33.ForeColor = System.Drawing.Color.White;
            this.label33.Location = new System.Drawing.Point(697, 302);
            this.label33.Name = "label33";
            this.label33.Size = new System.Drawing.Size(68, 20);
            this.label33.TabIndex = 8;
            this.label33.Text = "2#循环泵";
            // 
            // lbl_TempOut
            // 
            this.lbl_TempOut.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F);
            this.lbl_TempOut.ForeColor = System.Drawing.Color.White;
            this.lbl_TempOut.Location = new System.Drawing.Point(243, 365);
            this.lbl_TempOut.Name = "lbl_TempOut";
            this.lbl_TempOut.Size = new System.Drawing.Size(96, 38);
            this.lbl_TempOut.TabIndex = 8;
            this.lbl_TempOut.Text = "00.00";
            this.lbl_TempOut.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label44
            // 
            this.label44.AutoSize = true;
            this.label44.ForeColor = System.Drawing.Color.Lime;
            this.label44.Location = new System.Drawing.Point(252, 341);
            this.label44.Name = "label44";
            this.label44.Size = new System.Drawing.Size(65, 20);
            this.label44.TabIndex = 8;
            this.label44.Text = "出水温度";
            // 
            // lbl_PreTankOut
            // 
            this.lbl_PreTankOut.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F);
            this.lbl_PreTankOut.ForeColor = System.Drawing.Color.White;
            this.lbl_PreTankOut.Location = new System.Drawing.Point(891, 329);
            this.lbl_PreTankOut.Name = "lbl_PreTankOut";
            this.lbl_PreTankOut.Size = new System.Drawing.Size(96, 38);
            this.lbl_PreTankOut.TabIndex = 8;
            this.lbl_PreTankOut.Text = "00.00";
            this.lbl_PreTankOut.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_TempIn2
            // 
            this.lbl_TempIn2.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F);
            this.lbl_TempIn2.ForeColor = System.Drawing.Color.White;
            this.lbl_TempIn2.Location = new System.Drawing.Point(235, 246);
            this.lbl_TempIn2.Name = "lbl_TempIn2";
            this.lbl_TempIn2.Size = new System.Drawing.Size(96, 38);
            this.lbl_TempIn2.TabIndex = 8;
            this.lbl_TempIn2.Text = "00.00";
            this.lbl_TempIn2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label48
            // 
            this.label48.AutoSize = true;
            this.label48.ForeColor = System.Drawing.Color.Lime;
            this.label48.Location = new System.Drawing.Point(992, 101);
            this.label48.Name = "label48";
            this.label48.Size = new System.Drawing.Size(65, 20);
            this.label48.TabIndex = 8;
            this.label48.Text = "水箱液位";
            // 
            // label49
            // 
            this.label49.AutoSize = true;
            this.label49.ForeColor = System.Drawing.Color.Lime;
            this.label49.Location = new System.Drawing.Point(900, 309);
            this.label49.Name = "label49";
            this.label49.Size = new System.Drawing.Size(65, 20);
            this.label49.TabIndex = 8;
            this.label49.Text = "出口压力";
            // 
            // label47
            // 
            this.label47.AutoSize = true;
            this.label47.ForeColor = System.Drawing.Color.Lime;
            this.label47.Location = new System.Drawing.Point(757, 101);
            this.label47.Name = "label47";
            this.label47.Size = new System.Drawing.Size(65, 20);
            this.label47.TabIndex = 8;
            this.label47.Text = "水箱液位";
            // 
            // label40
            // 
            this.label40.AutoSize = true;
            this.label40.ForeColor = System.Drawing.Color.Lime;
            this.label40.Location = new System.Drawing.Point(244, 226);
            this.label40.Name = "label40";
            this.label40.Size = new System.Drawing.Size(65, 20);
            this.label40.TabIndex = 8;
            this.label40.Text = "进水温度";
            // 
            // lbl_TempIn1
            // 
            this.lbl_TempIn1.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F);
            this.lbl_TempIn1.ForeColor = System.Drawing.Color.White;
            this.lbl_TempIn1.Location = new System.Drawing.Point(227, 94);
            this.lbl_TempIn1.Name = "lbl_TempIn1";
            this.lbl_TempIn1.Size = new System.Drawing.Size(96, 38);
            this.lbl_TempIn1.TabIndex = 8;
            this.lbl_TempIn1.Text = "00.00";
            this.lbl_TempIn1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label43
            // 
            this.label43.AutoSize = true;
            this.label43.ForeColor = System.Drawing.Color.Lime;
            this.label43.Location = new System.Drawing.Point(249, 415);
            this.label43.Name = "label43";
            this.label43.Size = new System.Drawing.Size(65, 20);
            this.label43.TabIndex = 8;
            this.label43.Text = "总出水管";
            // 
            // label39
            // 
            this.label39.AutoSize = true;
            this.label39.ForeColor = System.Drawing.Color.Lime;
            this.label39.Location = new System.Drawing.Point(244, 193);
            this.label39.Name = "label39";
            this.label39.Size = new System.Drawing.Size(68, 20);
            this.label39.TabIndex = 8;
            this.label39.Text = "2#进水管";
            // 
            // label36
            // 
            this.label36.AutoSize = true;
            this.label36.ForeColor = System.Drawing.Color.Lime;
            this.label36.Location = new System.Drawing.Point(236, 73);
            this.label36.Name = "label36";
            this.label36.Size = new System.Drawing.Size(65, 20);
            this.label36.TabIndex = 8;
            this.label36.Text = "进水温度";
            // 
            // label35
            // 
            this.label35.AutoSize = true;
            this.label35.ForeColor = System.Drawing.Color.Lime;
            this.label35.Location = new System.Drawing.Point(236, 36);
            this.label35.Name = "label35";
            this.label35.Size = new System.Drawing.Size(68, 20);
            this.label35.TabIndex = 8;
            this.label35.Text = "1#进水管";
            // 
            // label32
            // 
            this.label32.AutoSize = true;
            this.label32.ForeColor = System.Drawing.Color.White;
            this.label32.Location = new System.Drawing.Point(495, 300);
            this.label32.Name = "label32";
            this.label32.Size = new System.Drawing.Size(68, 20);
            this.label32.TabIndex = 8;
            this.label32.Text = "1#循环泵";
            // 
            // label31
            // 
            this.label31.AutoSize = true;
            this.label31.ForeColor = System.Drawing.Color.White;
            this.label31.Location = new System.Drawing.Point(375, 346);
            this.label31.Name = "label31";
            this.label31.Size = new System.Drawing.Size(51, 20);
            this.label31.TabIndex = 8;
            this.label31.Text = "出水阀";
            // 
            // label27
            // 
            this.label27.AutoSize = true;
            this.label27.ForeColor = System.Drawing.Color.White;
            this.label27.Location = new System.Drawing.Point(517, 6);
            this.label27.Name = "label27";
            this.label27.Size = new System.Drawing.Size(51, 20);
            this.label27.TabIndex = 8;
            this.label27.Text = "进水阀";
            // 
            // valve_Out
            // 
            this.valve_Out.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("valve_Out.BackgroundImage")));
            this.valve_Out.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.valve_Out.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.valve_Out.IsVertical = false;
            this.valve_Out.Location = new System.Drawing.Point(376, 375);
            this.valve_Out.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.valve_Out.Name = "valve_Out";
            this.valve_Out.Size = new System.Drawing.Size(44, 44);
            this.valve_Out.State = false;
            this.valve_Out.TabIndex = 7;
            this.valve_Out.ValveName = "出水阀";
            this.valve_Out.DoubleClick += new System.EventHandler(this.CommonValve_DoubleClick);
            // 
            // valve_In
            // 
            this.valve_In.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("valve_In.BackgroundImage")));
            this.valve_In.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.valve_In.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.valve_In.IsVertical = false;
            this.valve_In.Location = new System.Drawing.Point(519, 32);
            this.valve_In.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.valve_In.Name = "valve_In";
            this.valve_In.Size = new System.Drawing.Size(44, 44);
            this.valve_In.State = false;
            this.valve_In.TabIndex = 7;
            this.valve_In.ValveName = "进水阀";
            this.valve_In.DoubleClick += new System.EventHandler(this.CommonValve_DoubleClick);
            // 
            // label30
            // 
            this.label30.AutoSize = true;
            this.label30.ForeColor = System.Drawing.Color.White;
            this.label30.Location = new System.Drawing.Point(352, 148);
            this.label30.Name = "label30";
            this.label30.Size = new System.Drawing.Size(68, 20);
            this.label30.TabIndex = 6;
            this.label30.Text = "2#进水泵";
            // 
            // label26
            // 
            this.label26.AutoSize = true;
            this.label26.ForeColor = System.Drawing.Color.White;
            this.label26.Location = new System.Drawing.Point(352, 3);
            this.label26.Name = "label26";
            this.label26.Size = new System.Drawing.Size(68, 20);
            this.label26.TabIndex = 6;
            this.label26.Text = "1#进水泵";
            // 
            // pump_In2
            // 
            this.pump_In2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(9)))), ((int)(((byte)(45)))));
            this.pump_In2.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(209)))), ((int)(((byte)(218)))), ((int)(((byte)(227)))));
            this.pump_In2.Color2 = System.Drawing.Color.LightGray;
            this.pump_In2.Color3 = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(135)))), ((int)(((byte)(69)))));
            this.pump_In2.Color4 = System.Drawing.Color.FromArgb(((int)(((byte)(204)))), ((int)(((byte)(208)))), ((int)(((byte)(214)))));
            this.pump_In2.Color5 = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(213)))), ((int)(((byte)(220)))));
            this.pump_In2.Color6 = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(160)))), ((int)(((byte)(169)))));
            this.pump_In2.Color7 = System.Drawing.Color.FromArgb(((int)(((byte)(92)))), ((int)(((byte)(100)))), ((int)(((byte)(111)))));
            this.pump_In2.Export = 6;
            this.pump_In2.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.pump_In2.IsRun = true;
            this.pump_In2.Location = new System.Drawing.Point(340, 158);
            this.pump_In2.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.pump_In2.MoveSpeed = 1F;
            this.pump_In2.Name = "pump_In2";
            this.pump_In2.Size = new System.Drawing.Size(92, 89);
            this.pump_In2.TabIndex = 5;
            this.pump_In2.Text = "xbdPump1";
            // 
            // pump_In1
            // 
            this.pump_In1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(9)))), ((int)(((byte)(45)))));
            this.pump_In1.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(209)))), ((int)(((byte)(218)))), ((int)(((byte)(227)))));
            this.pump_In1.Color2 = System.Drawing.Color.LightGray;
            this.pump_In1.Color3 = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(135)))), ((int)(((byte)(69)))));
            this.pump_In1.Color4 = System.Drawing.Color.FromArgb(((int)(((byte)(204)))), ((int)(((byte)(208)))), ((int)(((byte)(214)))));
            this.pump_In1.Color5 = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(213)))), ((int)(((byte)(220)))));
            this.pump_In1.Color6 = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(160)))), ((int)(((byte)(169)))));
            this.pump_In1.Color7 = System.Drawing.Color.FromArgb(((int)(((byte)(92)))), ((int)(((byte)(100)))), ((int)(((byte)(111)))));
            this.pump_In1.Export = 6;
            this.pump_In1.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.pump_In1.IsRun = true;
            this.pump_In1.Location = new System.Drawing.Point(340, 6);
            this.pump_In1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.pump_In1.MoveSpeed = 1F;
            this.pump_In1.Name = "pump_In1";
            this.pump_In1.Size = new System.Drawing.Size(92, 89);
            this.pump_In1.TabIndex = 5;
            this.pump_In1.Text = "xbdPump1";
            // 
            // xbdFlowControl3
            // 
            this.xbdFlowControl3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(9)))), ((int)(((byte)(45)))));
            this.xbdFlowControl3.ColorPipeLineCenter = System.Drawing.Color.Yellow;
            this.xbdFlowControl3.EdgeColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(9)))), ((int)(((byte)(45)))));
            this.xbdFlowControl3.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.xbdFlowControl3.LineCenterColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(9)))), ((int)(((byte)(45)))));
            this.xbdFlowControl3.Location = new System.Drawing.Point(906, 61);
            this.xbdFlowControl3.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.xbdFlowControl3.MoveSpeed = 0.2F;
            this.xbdFlowControl3.Name = "xbdFlowControl3";
            this.xbdFlowControl3.PipeLineActive = true;
            this.xbdFlowControl3.PipeLineGap = 2;
            this.xbdFlowControl3.PipeLineLength = 2;
            this.xbdFlowControl3.PipeLineStyle = xbd.ControlLib.DirectionStyle.Vertical;
            this.xbdFlowControl3.PipeLineWidth = 5;
            this.xbdFlowControl3.PipeTurnLeft = xbd.ControlLib.PipeTurnDirection.Left;
            this.xbdFlowControl3.PipeTurnRight = xbd.ControlLib.PipeTurnDirection.Down;
            this.xbdFlowControl3.Size = new System.Drawing.Size(10, 71);
            this.xbdFlowControl3.TabIndex = 4;
            // 
            // xbdFlowControl11
            // 
            this.xbdFlowControl11.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(9)))), ((int)(((byte)(45)))));
            this.xbdFlowControl11.ColorPipeLineCenter = System.Drawing.Color.Yellow;
            this.xbdFlowControl11.EdgeColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(9)))), ((int)(((byte)(45)))));
            this.xbdFlowControl11.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.xbdFlowControl11.LineCenterColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(9)))), ((int)(((byte)(45)))));
            this.xbdFlowControl11.Location = new System.Drawing.Point(469, 61);
            this.xbdFlowControl11.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.xbdFlowControl11.MoveSpeed = -0.2F;
            this.xbdFlowControl11.Name = "xbdFlowControl11";
            this.xbdFlowControl11.PipeLineActive = true;
            this.xbdFlowControl11.PipeLineGap = 2;
            this.xbdFlowControl11.PipeLineLength = 2;
            this.xbdFlowControl11.PipeLineStyle = xbd.ControlLib.DirectionStyle.Vertical;
            this.xbdFlowControl11.PipeLineWidth = 5;
            this.xbdFlowControl11.PipeTurnLeft = xbd.ControlLib.PipeTurnDirection.Right;
            this.xbdFlowControl11.PipeTurnRight = xbd.ControlLib.PipeTurnDirection.None;
            this.xbdFlowControl11.Size = new System.Drawing.Size(10, 153);
            this.xbdFlowControl11.TabIndex = 4;
            // 
            // xbdFlowControl2
            // 
            this.xbdFlowControl2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(9)))), ((int)(((byte)(45)))));
            this.xbdFlowControl2.ColorPipeLineCenter = System.Drawing.Color.Yellow;
            this.xbdFlowControl2.EdgeColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(9)))), ((int)(((byte)(45)))));
            this.xbdFlowControl2.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.xbdFlowControl2.LineCenterColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(9)))), ((int)(((byte)(45)))));
            this.xbdFlowControl2.Location = new System.Drawing.Point(673, 61);
            this.xbdFlowControl2.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.xbdFlowControl2.MoveSpeed = 0.2F;
            this.xbdFlowControl2.Name = "xbdFlowControl2";
            this.xbdFlowControl2.PipeLineActive = true;
            this.xbdFlowControl2.PipeLineGap = 2;
            this.xbdFlowControl2.PipeLineLength = 2;
            this.xbdFlowControl2.PipeLineStyle = xbd.ControlLib.DirectionStyle.Vertical;
            this.xbdFlowControl2.PipeLineWidth = 5;
            this.xbdFlowControl2.PipeTurnLeft = xbd.ControlLib.PipeTurnDirection.Left;
            this.xbdFlowControl2.PipeTurnRight = xbd.ControlLib.PipeTurnDirection.Down;
            this.xbdFlowControl2.Size = new System.Drawing.Size(10, 71);
            this.xbdFlowControl2.TabIndex = 4;
            // 
            // xbdFlowControl9
            // 
            this.xbdFlowControl9.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(9)))), ((int)(((byte)(45)))));
            this.xbdFlowControl9.ColorPipeLineCenter = System.Drawing.Color.White;
            this.xbdFlowControl9.EdgeColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(9)))), ((int)(((byte)(45)))));
            this.xbdFlowControl9.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.xbdFlowControl9.LineCenterColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(9)))), ((int)(((byte)(45)))));
            this.xbdFlowControl9.Location = new System.Drawing.Point(240, 406);
            this.xbdFlowControl9.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.xbdFlowControl9.MoveSpeed = -0.2F;
            this.xbdFlowControl9.Name = "xbdFlowControl9";
            this.xbdFlowControl9.PipeLineActive = true;
            this.xbdFlowControl9.PipeLineGap = 2;
            this.xbdFlowControl9.PipeLineLength = 2;
            this.xbdFlowControl9.PipeLineStyle = xbd.ControlLib.DirectionStyle.Horizontal;
            this.xbdFlowControl9.PipeLineWidth = 5;
            this.xbdFlowControl9.PipeTurnLeft = xbd.ControlLib.PipeTurnDirection.None;
            this.xbdFlowControl9.PipeTurnRight = xbd.ControlLib.PipeTurnDirection.None;
            this.xbdFlowControl9.Size = new System.Drawing.Size(460, 10);
            this.xbdFlowControl9.TabIndex = 4;
            // 
            // xbdFlowControl8
            // 
            this.xbdFlowControl8.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(9)))), ((int)(((byte)(45)))));
            this.xbdFlowControl8.ColorPipeLineCenter = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(135)))), ((int)(((byte)(69)))));
            this.xbdFlowControl8.EdgeColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(9)))), ((int)(((byte)(45)))));
            this.xbdFlowControl8.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.xbdFlowControl8.LineCenterColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(9)))), ((int)(((byte)(45)))));
            this.xbdFlowControl8.Location = new System.Drawing.Point(761, 407);
            this.xbdFlowControl8.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.xbdFlowControl8.MoveSpeed = -0.2F;
            this.xbdFlowControl8.Name = "xbdFlowControl8";
            this.xbdFlowControl8.PipeLineActive = true;
            this.xbdFlowControl8.PipeLineGap = 2;
            this.xbdFlowControl8.PipeLineLength = 2;
            this.xbdFlowControl8.PipeLineStyle = xbd.ControlLib.DirectionStyle.Horizontal;
            this.xbdFlowControl8.PipeLineWidth = 5;
            this.xbdFlowControl8.PipeTurnLeft = xbd.ControlLib.PipeTurnDirection.None;
            this.xbdFlowControl8.PipeTurnRight = xbd.ControlLib.PipeTurnDirection.None;
            this.xbdFlowControl8.Size = new System.Drawing.Size(253, 10);
            this.xbdFlowControl8.TabIndex = 4;
            // 
            // xbdFlowControl6
            // 
            this.xbdFlowControl6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(9)))), ((int)(((byte)(45)))));
            this.xbdFlowControl6.ColorPipeLineCenter = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(135)))), ((int)(((byte)(69)))));
            this.xbdFlowControl6.EdgeColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(9)))), ((int)(((byte)(45)))));
            this.xbdFlowControl6.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.xbdFlowControl6.LineCenterColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(9)))), ((int)(((byte)(45)))));
            this.xbdFlowControl6.Location = new System.Drawing.Point(690, 290);
            this.xbdFlowControl6.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.xbdFlowControl6.MoveSpeed = 0.2F;
            this.xbdFlowControl6.Name = "xbdFlowControl6";
            this.xbdFlowControl6.PipeLineActive = true;
            this.xbdFlowControl6.PipeLineGap = 2;
            this.xbdFlowControl6.PipeLineLength = 2;
            this.xbdFlowControl6.PipeLineStyle = xbd.ControlLib.DirectionStyle.Horizontal;
            this.xbdFlowControl6.PipeLineWidth = 5;
            this.xbdFlowControl6.PipeTurnLeft = xbd.ControlLib.PipeTurnDirection.Up;
            this.xbdFlowControl6.PipeTurnRight = xbd.ControlLib.PipeTurnDirection.None;
            this.xbdFlowControl6.Size = new System.Drawing.Size(323, 10);
            this.xbdFlowControl6.TabIndex = 4;
            // 
            // xbdFlowControl1
            // 
            this.xbdFlowControl1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(9)))), ((int)(((byte)(45)))));
            this.xbdFlowControl1.ColorPipeLineCenter = System.Drawing.Color.Yellow;
            this.xbdFlowControl1.EdgeColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(9)))), ((int)(((byte)(45)))));
            this.xbdFlowControl1.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.xbdFlowControl1.LineCenterColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(9)))), ((int)(((byte)(45)))));
            this.xbdFlowControl1.Location = new System.Drawing.Point(240, 61);
            this.xbdFlowControl1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.xbdFlowControl1.MoveSpeed = 0.2F;
            this.xbdFlowControl1.Name = "xbdFlowControl1";
            this.xbdFlowControl1.PipeLineActive = true;
            this.xbdFlowControl1.PipeLineGap = 2;
            this.xbdFlowControl1.PipeLineLength = 2;
            this.xbdFlowControl1.PipeLineStyle = xbd.ControlLib.DirectionStyle.Horizontal;
            this.xbdFlowControl1.PipeLineWidth = 5;
            this.xbdFlowControl1.PipeTurnLeft = xbd.ControlLib.PipeTurnDirection.None;
            this.xbdFlowControl1.PipeTurnRight = xbd.ControlLib.PipeTurnDirection.Down;
            this.xbdFlowControl1.Size = new System.Drawing.Size(673, 10);
            this.xbdFlowControl1.TabIndex = 4;
            // 
            // panel3
            // 
            this.panel3.BackgroundImage = global::OEM.PressurizationStationPro.Properties.Resources.DataPanel;
            this.panel3.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.panel3.Controls.Add(this.ms_TempOut);
            this.panel3.Controls.Add(this.ms_PressureTank2);
            this.panel3.Controls.Add(this.ms_PressureTank1);
            this.panel3.Controls.Add(this.ms_PressureTankOut);
            this.panel3.Controls.Add(this.ms_TempIn2);
            this.panel3.Controls.Add(this.ms_TempIn1);
            this.panel3.Location = new System.Drawing.Point(13, 438);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(990, 188);
            this.panel3.TabIndex = 3;
            // 
            // panel2
            // 
            this.panel2.BackgroundImage = global::OEM.PressurizationStationPro.Properties.Resources.ParamPanel;
            this.panel2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.panel2.Controls.Add(this.lbl_PressureOut);
            this.panel2.Controls.Add(this.label5);
            this.panel2.Controls.Add(this.meter_PressureOut);
            this.panel2.Location = new System.Drawing.Point(13, 223);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(210, 200);
            this.panel2.TabIndex = 2;
            // 
            // lbl_PressureOut
            // 
            this.lbl_PressureOut.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.lbl_PressureOut.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lbl_PressureOut.Location = new System.Drawing.Point(39, 160);
            this.lbl_PressureOut.Name = "lbl_PressureOut";
            this.lbl_PressureOut.Size = new System.Drawing.Size(125, 28);
            this.lbl_PressureOut.TabIndex = 4;
            this.lbl_PressureOut.Text = "0.00 bar";
            this.lbl_PressureOut.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.ForeColor = System.Drawing.Color.Lime;
            this.label5.Location = new System.Drawing.Point(18, 9);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(65, 20);
            this.label5.TabIndex = 3;
            this.label5.Text = "出水压力";
            // 
            // meter_PressureOut
            // 
            this.meter_PressureOut.BodyColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(9)))), ((int)(((byte)(45)))));
            this.meter_PressureOut.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.meter_PressureOut.Location = new System.Drawing.Point(10, 9);
            this.meter_PressureOut.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.meter_PressureOut.MaxValue = 10D;
            this.meter_PressureOut.MinValue = 0D;
            this.meter_PressureOut.Name = "meter_PressureOut";
            this.meter_PressureOut.NeedleColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.meter_PressureOut.Renderer = null;
            this.meter_PressureOut.ScaleColor = System.Drawing.Color.White;
            this.meter_PressureOut.ScaleDivisions = 11;
            this.meter_PressureOut.ScaleSubDivisions = 4;
            this.meter_PressureOut.Size = new System.Drawing.Size(186, 179);
            this.meter_PressureOut.TabIndex = 3;
            this.meter_PressureOut.Value = 0D;
            this.meter_PressureOut.ViewGlass = false;
            // 
            // panel5
            // 
            this.panel5.BackgroundImage = global::OEM.PressurizationStationPro.Properties.Resources.ParamPanel;
            this.panel5.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.panel5.Controls.Add(this.label10);
            this.panel5.Controls.Add(this.label22);
            this.panel5.Controls.Add(this.label25);
            this.panel5.Controls.Add(this.lbl_PressureTankOut);
            this.panel5.Controls.Add(this.label19);
            this.panel5.Controls.Add(this.lbl_LevelTank2);
            this.panel5.Controls.Add(this.label16);
            this.panel5.Controls.Add(this.lbl_PressureTank2);
            this.panel5.Controls.Add(this.lbl_LevelTank1);
            this.panel5.Controls.Add(this.lbl_PressureTank1);
            this.panel5.Controls.Add(this.label23);
            this.panel5.Controls.Add(this.label20);
            this.panel5.Controls.Add(this.label12);
            this.panel5.Controls.Add(this.label17);
            this.panel5.Controls.Add(this.label14);
            this.panel5.Controls.Add(this.label13);
            this.panel5.Location = new System.Drawing.Point(1058, 185);
            this.panel5.Name = "panel5";
            this.panel5.Size = new System.Drawing.Size(210, 238);
            this.panel5.TabIndex = 2;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.ForeColor = System.Drawing.Color.Lime;
            this.label10.Location = new System.Drawing.Point(18, 9);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(65, 20);
            this.label10.TabIndex = 3;
            this.label10.Text = "系统参数";
            // 
            // label22
            // 
            this.label22.BackColor = System.Drawing.Color.Transparent;
            this.label22.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label22.ForeColor = System.Drawing.Color.White;
            this.label22.Location = new System.Drawing.Point(156, 152);
            this.label22.Name = "label22";
            this.label22.Size = new System.Drawing.Size(41, 25);
            this.label22.TabIndex = 0;
            this.label22.Text = "m";
            this.label22.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label25
            // 
            this.label25.BackColor = System.Drawing.Color.Transparent;
            this.label25.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label25.ForeColor = System.Drawing.Color.White;
            this.label25.Location = new System.Drawing.Point(156, 191);
            this.label25.Name = "label25";
            this.label25.Size = new System.Drawing.Size(41, 25);
            this.label25.TabIndex = 0;
            this.label25.Text = "bar";
            this.label25.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_PressureTankOut
            // 
            this.lbl_PressureTankOut.BackColor = System.Drawing.Color.Transparent;
            this.lbl_PressureTankOut.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lbl_PressureTankOut.ForeColor = System.Drawing.Color.White;
            this.lbl_PressureTankOut.Location = new System.Drawing.Point(105, 189);
            this.lbl_PressureTankOut.Name = "lbl_PressureTankOut";
            this.lbl_PressureTankOut.Size = new System.Drawing.Size(54, 29);
            this.lbl_PressureTankOut.TabIndex = 0;
            this.lbl_PressureTankOut.Text = "0.00";
            this.lbl_PressureTankOut.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label19
            // 
            this.label19.BackColor = System.Drawing.Color.Transparent;
            this.label19.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label19.ForeColor = System.Drawing.Color.White;
            this.label19.Location = new System.Drawing.Point(156, 113);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(41, 25);
            this.label19.TabIndex = 0;
            this.label19.Text = "bar";
            this.label19.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_LevelTank2
            // 
            this.lbl_LevelTank2.BackColor = System.Drawing.Color.Transparent;
            this.lbl_LevelTank2.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lbl_LevelTank2.ForeColor = System.Drawing.Color.White;
            this.lbl_LevelTank2.Location = new System.Drawing.Point(105, 150);
            this.lbl_LevelTank2.Name = "lbl_LevelTank2";
            this.lbl_LevelTank2.Size = new System.Drawing.Size(54, 29);
            this.lbl_LevelTank2.TabIndex = 0;
            this.lbl_LevelTank2.Text = "0.00";
            this.lbl_LevelTank2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label16
            // 
            this.label16.BackColor = System.Drawing.Color.Transparent;
            this.label16.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label16.ForeColor = System.Drawing.Color.White;
            this.label16.Location = new System.Drawing.Point(156, 74);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(41, 25);
            this.label16.TabIndex = 0;
            this.label16.Text = "m";
            this.label16.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_PressureTank2
            // 
            this.lbl_PressureTank2.BackColor = System.Drawing.Color.Transparent;
            this.lbl_PressureTank2.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lbl_PressureTank2.ForeColor = System.Drawing.Color.White;
            this.lbl_PressureTank2.Location = new System.Drawing.Point(105, 111);
            this.lbl_PressureTank2.Name = "lbl_PressureTank2";
            this.lbl_PressureTank2.Size = new System.Drawing.Size(54, 29);
            this.lbl_PressureTank2.TabIndex = 0;
            this.lbl_PressureTank2.Text = "0.00";
            this.lbl_PressureTank2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_LevelTank1
            // 
            this.lbl_LevelTank1.BackColor = System.Drawing.Color.Transparent;
            this.lbl_LevelTank1.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lbl_LevelTank1.ForeColor = System.Drawing.Color.White;
            this.lbl_LevelTank1.Location = new System.Drawing.Point(105, 72);
            this.lbl_LevelTank1.Name = "lbl_LevelTank1";
            this.lbl_LevelTank1.Size = new System.Drawing.Size(54, 29);
            this.lbl_LevelTank1.TabIndex = 0;
            this.lbl_LevelTank1.Text = "0.00";
            this.lbl_LevelTank1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_PressureTank1
            // 
            this.lbl_PressureTank1.BackColor = System.Drawing.Color.Transparent;
            this.lbl_PressureTank1.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lbl_PressureTank1.ForeColor = System.Drawing.Color.White;
            this.lbl_PressureTank1.Location = new System.Drawing.Point(105, 33);
            this.lbl_PressureTank1.Name = "lbl_PressureTank1";
            this.lbl_PressureTank1.Size = new System.Drawing.Size(54, 29);
            this.lbl_PressureTank1.TabIndex = 0;
            this.lbl_PressureTank1.Text = "0.00";
            this.lbl_PressureTank1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label23
            // 
            this.label23.AutoSize = true;
            this.label23.BackColor = System.Drawing.Color.Transparent;
            this.label23.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label23.ForeColor = System.Drawing.Color.White;
            this.label23.Location = new System.Drawing.Point(18, 193);
            this.label23.Name = "label23";
            this.label23.Size = new System.Drawing.Size(93, 20);
            this.label23.TabIndex = 0;
            this.label23.Text = "出水管压力：";
            this.label23.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label20
            // 
            this.label20.AutoSize = true;
            this.label20.BackColor = System.Drawing.Color.Transparent;
            this.label20.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label20.ForeColor = System.Drawing.Color.White;
            this.label20.Location = new System.Drawing.Point(18, 154);
            this.label20.Name = "label20";
            this.label20.Size = new System.Drawing.Size(96, 20);
            this.label20.TabIndex = 0;
            this.label20.Text = "2#水箱液位：";
            this.label20.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label12
            // 
            this.label12.BackColor = System.Drawing.Color.Transparent;
            this.label12.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label12.ForeColor = System.Drawing.Color.White;
            this.label12.Location = new System.Drawing.Point(156, 35);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(41, 25);
            this.label12.TabIndex = 0;
            this.label12.Text = "bar";
            this.label12.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.BackColor = System.Drawing.Color.Transparent;
            this.label17.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label17.ForeColor = System.Drawing.Color.White;
            this.label17.Location = new System.Drawing.Point(18, 115);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(96, 20);
            this.label17.TabIndex = 0;
            this.label17.Text = "2#水箱压力：";
            this.label17.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.BackColor = System.Drawing.Color.Transparent;
            this.label14.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label14.ForeColor = System.Drawing.Color.White;
            this.label14.Location = new System.Drawing.Point(18, 76);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(96, 20);
            this.label14.TabIndex = 0;
            this.label14.Text = "1#水箱液位：";
            this.label14.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.BackColor = System.Drawing.Color.Transparent;
            this.label13.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label13.ForeColor = System.Drawing.Color.White;
            this.label13.Location = new System.Drawing.Point(18, 37);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(96, 20);
            this.label13.TabIndex = 0;
            this.label13.Text = "1#水箱压力：";
            this.label13.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panel6
            // 
            this.panel6.BackgroundImage = global::OEM.PressurizationStationPro.Properties.Resources.ParamPanel;
            this.panel6.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.panel6.Controls.Add(this.vsp_Panel);
            this.panel6.Location = new System.Drawing.Point(1018, 438);
            this.panel6.Name = "panel6";
            this.panel6.Size = new System.Drawing.Size(250, 188);
            this.panel6.TabIndex = 2;
            // 
            // vsp_Panel
            // 
            this.vsp_Panel.Location = new System.Drawing.Point(17, 7);
            this.vsp_Panel.Name = "vsp_Panel";
            this.vsp_Panel.Size = new System.Drawing.Size(220, 168);
            this.vsp_Panel.TabIndex = 0;
            this.vsp_Panel.Text = "videoSourcePlayer1";
            this.vsp_Panel.VideoSource = null;
            // 
            // panel4
            // 
            this.panel4.BackgroundImage = global::OEM.PressurizationStationPro.Properties.Resources.ParamPanel;
            this.panel4.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.panel4.Controls.Add(this.led_SysAlarmState);
            this.panel4.Controls.Add(this.led_RunState);
            this.panel4.Controls.Add(this.led_PLCState);
            this.panel4.Controls.Add(this.label7);
            this.panel4.Controls.Add(this.label9);
            this.panel4.Controls.Add(this.label8);
            this.panel4.Controls.Add(this.label6);
            this.panel4.Location = new System.Drawing.Point(1058, 8);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(210, 160);
            this.panel4.TabIndex = 2;
            // 
            // led_SysAlarmState
            // 
            this.led_SysAlarmState.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("led_SysAlarmState.BackgroundImage")));
            this.led_SysAlarmState.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.led_SysAlarmState.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.led_SysAlarmState.Location = new System.Drawing.Point(136, 117);
            this.led_SysAlarmState.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.led_SysAlarmState.Name = "led_SysAlarmState";
            this.led_SysAlarmState.Size = new System.Drawing.Size(24, 24);
            this.led_SysAlarmState.State = false;
            this.led_SysAlarmState.TabIndex = 4;
            // 
            // led_RunState
            // 
            this.led_RunState.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("led_RunState.BackgroundImage")));
            this.led_RunState.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.led_RunState.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.led_RunState.Location = new System.Drawing.Point(136, 76);
            this.led_RunState.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.led_RunState.Name = "led_RunState";
            this.led_RunState.Size = new System.Drawing.Size(24, 24);
            this.led_RunState.State = false;
            this.led_RunState.TabIndex = 4;
            // 
            // led_PLCState
            // 
            this.led_PLCState.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("led_PLCState.BackgroundImage")));
            this.led_PLCState.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.led_PLCState.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.led_PLCState.Location = new System.Drawing.Point(136, 35);
            this.led_PLCState.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.led_PLCState.Name = "led_PLCState";
            this.led_PLCState.Size = new System.Drawing.Size(24, 24);
            this.led_PLCState.State = false;
            this.led_PLCState.TabIndex = 4;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.ForeColor = System.Drawing.Color.Lime;
            this.label7.Location = new System.Drawing.Point(18, 9);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(65, 20);
            this.label7.TabIndex = 3;
            this.label7.Text = "系统状态";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.BackColor = System.Drawing.Color.Transparent;
            this.label9.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label9.ForeColor = System.Drawing.Color.White;
            this.label9.Location = new System.Drawing.Point(35, 117);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(107, 20);
            this.label9.TabIndex = 0;
            this.label9.Text = "系统报警状态：";
            this.label9.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.BackColor = System.Drawing.Color.Transparent;
            this.label8.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label8.ForeColor = System.Drawing.Color.White;
            this.label8.Location = new System.Drawing.Point(35, 76);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(107, 20);
            this.label8.TabIndex = 0;
            this.label8.Text = "系统运行状态：";
            this.label8.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.BackColor = System.Drawing.Color.Transparent;
            this.label6.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label6.ForeColor = System.Drawing.Color.White;
            this.label6.Location = new System.Drawing.Point(35, 35);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(104, 20);
            this.label6.TabIndex = 0;
            this.label6.Text = "PLC连接状态：";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panel1
            // 
            this.panel1.BackgroundImage = global::OEM.PressurizationStationPro.Properties.Resources.ParamPanel;
            this.panel1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.panel1.Controls.Add(this.lbl_PressureIn);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.meter_PressureIn);
            this.panel1.Location = new System.Drawing.Point(13, 8);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(210, 200);
            this.panel1.TabIndex = 2;
            // 
            // lbl_PressureIn
            // 
            this.lbl_PressureIn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.lbl_PressureIn.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lbl_PressureIn.Location = new System.Drawing.Point(39, 160);
            this.lbl_PressureIn.Name = "lbl_PressureIn";
            this.lbl_PressureIn.Size = new System.Drawing.Size(125, 28);
            this.lbl_PressureIn.TabIndex = 4;
            this.lbl_PressureIn.Text = "0.00 bar";
            this.lbl_PressureIn.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.ForeColor = System.Drawing.Color.Lime;
            this.label3.Location = new System.Drawing.Point(18, 9);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(65, 20);
            this.label3.TabIndex = 3;
            this.label3.Text = "进水压力";
            // 
            // meter_PressureIn
            // 
            this.meter_PressureIn.BodyColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(9)))), ((int)(((byte)(45)))));
            this.meter_PressureIn.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.meter_PressureIn.Location = new System.Drawing.Point(10, 9);
            this.meter_PressureIn.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.meter_PressureIn.MaxValue = 10D;
            this.meter_PressureIn.MinValue = 0D;
            this.meter_PressureIn.Name = "meter_PressureIn";
            this.meter_PressureIn.NeedleColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.meter_PressureIn.Renderer = null;
            this.meter_PressureIn.ScaleColor = System.Drawing.Color.White;
            this.meter_PressureIn.ScaleDivisions = 11;
            this.meter_PressureIn.ScaleSubDivisions = 4;
            this.meter_PressureIn.Size = new System.Drawing.Size(186, 179);
            this.meter_PressureIn.TabIndex = 3;
            this.meter_PressureIn.Value = 0D;
            this.meter_PressureIn.ViewGlass = false;
            // 
            // xbdFlowControl10
            // 
            this.xbdFlowControl10.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(9)))), ((int)(((byte)(45)))));
            this.xbdFlowControl10.ColorPipeLineCenter = System.Drawing.Color.Yellow;
            this.xbdFlowControl10.EdgeColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(9)))), ((int)(((byte)(45)))));
            this.xbdFlowControl10.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.xbdFlowControl10.LineCenterColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(9)))), ((int)(((byte)(45)))));
            this.xbdFlowControl10.Location = new System.Drawing.Point(240, 214);
            this.xbdFlowControl10.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.xbdFlowControl10.MoveSpeed = 0.2F;
            this.xbdFlowControl10.Name = "xbdFlowControl10";
            this.xbdFlowControl10.PipeLineActive = true;
            this.xbdFlowControl10.PipeLineGap = 2;
            this.xbdFlowControl10.PipeLineLength = 2;
            this.xbdFlowControl10.PipeLineStyle = xbd.ControlLib.DirectionStyle.Horizontal;
            this.xbdFlowControl10.PipeLineWidth = 5;
            this.xbdFlowControl10.PipeTurnLeft = xbd.ControlLib.PipeTurnDirection.None;
            this.xbdFlowControl10.PipeTurnRight = xbd.ControlLib.PipeTurnDirection.Up;
            this.xbdFlowControl10.Size = new System.Drawing.Size(239, 10);
            this.xbdFlowControl10.TabIndex = 4;
            // 
            // ms_TempOut
            // 
            this.ms_TempOut.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(9)))), ((int)(((byte)(45)))));
            this.ms_TempOut.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.ms_TempOut.Location = new System.Drawing.Point(336, 7);
            this.ms_TempOut.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.ms_TempOut.MeterMax = 100F;
            this.ms_TempOut.MeterMin = 0F;
            this.ms_TempOut.Name = "ms_TempOut";
            this.ms_TempOut.ParamName = "出水管温度";
            this.ms_TempOut.ParamValue = 0F;
            this.ms_TempOut.Size = new System.Drawing.Size(147, 168);
            this.ms_TempOut.TabIndex = 0;
            this.ms_TempOut.Unit = "℃";
            // 
            // ms_PressureTank2
            // 
            this.ms_PressureTank2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(9)))), ((int)(((byte)(45)))));
            this.ms_PressureTank2.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.ms_PressureTank2.Location = new System.Drawing.Point(664, 7);
            this.ms_PressureTank2.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.ms_PressureTank2.MeterMax = 100F;
            this.ms_PressureTank2.MeterMin = 0F;
            this.ms_PressureTank2.Name = "ms_PressureTank2";
            this.ms_PressureTank2.ParamName = "2#水箱压力";
            this.ms_PressureTank2.ParamValue = 0F;
            this.ms_PressureTank2.Size = new System.Drawing.Size(147, 168);
            this.ms_PressureTank2.TabIndex = 0;
            this.ms_PressureTank2.Unit = "bar";
            // 
            // ms_PressureTank1
            // 
            this.ms_PressureTank1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(9)))), ((int)(((byte)(45)))));
            this.ms_PressureTank1.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.ms_PressureTank1.Location = new System.Drawing.Point(500, 7);
            this.ms_PressureTank1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.ms_PressureTank1.MeterMax = 100F;
            this.ms_PressureTank1.MeterMin = 0F;
            this.ms_PressureTank1.Name = "ms_PressureTank1";
            this.ms_PressureTank1.ParamName = "1#水箱压力";
            this.ms_PressureTank1.ParamValue = 0F;
            this.ms_PressureTank1.Size = new System.Drawing.Size(147, 168);
            this.ms_PressureTank1.TabIndex = 0;
            this.ms_PressureTank1.Unit = "bar";
            // 
            // ms_PressureTankOut
            // 
            this.ms_PressureTankOut.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(9)))), ((int)(((byte)(45)))));
            this.ms_PressureTankOut.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.ms_PressureTankOut.Location = new System.Drawing.Point(828, 7);
            this.ms_PressureTankOut.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.ms_PressureTankOut.MeterMax = 100F;
            this.ms_PressureTankOut.MeterMin = 0F;
            this.ms_PressureTankOut.Name = "ms_PressureTankOut";
            this.ms_PressureTankOut.ParamName = "水箱出口压力";
            this.ms_PressureTankOut.ParamValue = 0F;
            this.ms_PressureTankOut.Size = new System.Drawing.Size(147, 168);
            this.ms_PressureTankOut.TabIndex = 0;
            this.ms_PressureTankOut.Unit = "℃";
            // 
            // ms_TempIn2
            // 
            this.ms_TempIn2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(9)))), ((int)(((byte)(45)))));
            this.ms_TempIn2.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.ms_TempIn2.Location = new System.Drawing.Point(172, 7);
            this.ms_TempIn2.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.ms_TempIn2.MeterMax = 100F;
            this.ms_TempIn2.MeterMin = 0F;
            this.ms_TempIn2.Name = "ms_TempIn2";
            this.ms_TempIn2.ParamName = "2#进水管温度";
            this.ms_TempIn2.ParamValue = 0F;
            this.ms_TempIn2.Size = new System.Drawing.Size(147, 168);
            this.ms_TempIn2.TabIndex = 0;
            this.ms_TempIn2.Unit = "℃";
            // 
            // ms_TempIn1
            // 
            this.ms_TempIn1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(9)))), ((int)(((byte)(45)))));
            this.ms_TempIn1.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.ms_TempIn1.Location = new System.Drawing.Point(8, 7);
            this.ms_TempIn1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.ms_TempIn1.MeterMax = 100F;
            this.ms_TempIn1.MeterMin = 0F;
            this.ms_TempIn1.Name = "ms_TempIn1";
            this.ms_TempIn1.ParamName = "1#进水管温度";
            this.ms_TempIn1.ParamValue = 0F;
            this.ms_TempIn1.Size = new System.Drawing.Size(147, 168);
            this.ms_TempIn1.TabIndex = 0;
            this.ms_TempIn1.Unit = "℃";
            // 
            // FrmMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(9)))), ((int)(((byte)(45)))));
            this.ClientSize = new System.Drawing.Size(1280, 720);
            this.Controls.Add(this.MainPanel);
            this.Controls.Add(this.TopPanel);
            this.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "FrmMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "智慧加压站SCADA监控系统";
            this.TopPanel.ResumeLayout(false);
            this.TopPanel.PerformLayout();
            this.MainPanel.ResumeLayout(false);
            this.MainPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.panel3.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panel5.ResumeLayout(false);
            this.panel5.PerformLayout();
            this.panel6.ResumeLayout(false);
            this.panel4.ResumeLayout(false);
            this.panel4.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel TopPanel;
        private System.Windows.Forms.Panel MainPanel;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btn_ParamSet;
        private System.Windows.Forms.Button btn_History;
        private System.Windows.Forms.Button btn_Exit;
        private System.Windows.Forms.Button btn_Report;
        private System.Windows.Forms.Label lbl_Time;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label3;
        private xbd.ControlLib.xbdAnalogMeter meter_PressureIn;
        private System.Windows.Forms.Label lbl_PressureIn;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label lbl_PressureOut;
        private System.Windows.Forms.Label label5;
        private xbd.ControlLib.xbdAnalogMeter meter_PressureOut;
        private System.Windows.Forms.Panel panel3;
        private MeterShow ms_TempOut;
        private MeterShow ms_PressureTank2;
        private MeterShow ms_PressureTank1;
        private MeterShow ms_PressureTankOut;
        private MeterShow ms_TempIn2;
        private MeterShow ms_TempIn1;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private xbd.ControlLib.xbdState led_PLCState;
        private xbd.ControlLib.xbdState led_SysAlarmState;
        private xbd.ControlLib.xbdState led_RunState;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Panel panel5;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label lbl_PressureTank1;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label25;
        private System.Windows.Forms.Label label22;
        private System.Windows.Forms.Label label19;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.Label lbl_PressureTankOut;
        private System.Windows.Forms.Label lbl_LevelTank2;
        private System.Windows.Forms.Label lbl_PressureTank2;
        private System.Windows.Forms.Label lbl_LevelTank1;
        private System.Windows.Forms.Label label23;
        private System.Windows.Forms.Label label20;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Panel panel6;
        private xbd.ControlLib.xbdFlowControl xbdFlowControl1;
        private xbd.ControlLib.xbdPump pump_In1;
        private System.Windows.Forms.Label label26;
        private xbd.ControlLib.xbdValve valve_In;
        private System.Windows.Forms.Label label27;
        private System.Windows.Forms.PictureBox pictureBox1;
        private xbd.ControlLib.xbdWave wave_Tank1;
        private System.Windows.Forms.Label label28;
        private System.Windows.Forms.Label label29;
        private xbd.ControlLib.xbdWave wave_Tank2;
        private System.Windows.Forms.PictureBox pictureBox2;
        private xbd.ControlLib.xbdFlowControl xbdFlowControl2;
        private xbd.ControlLib.xbdFlowControl xbdFlowControl3;
        private xbd.ControlLib.xbdFlowControl xbdFlowControl4;
        private xbd.ControlLib.xbdFlowControl xbdFlowControl5;
        private xbd.ControlLib.xbdFlowControl xbdFlowControl6;
        private xbd.ControlLib.xbdFlowControl xbdFlowControl7;
        private xbd.ControlLib.xbdFlowControl xbdFlowControl8;
        private System.Windows.Forms.PictureBox pictureBox3;
        private xbd.ControlLib.xbdMotor motor_Pump2;
        private xbd.ControlLib.xbdMotor motor_Pump1;
        private xbd.ControlLib.xbdValve valve_Out;
        private xbd.ControlLib.xbdFlowControl xbdFlowControl9;
        private xbd.ControlLib.xbdPump pump_In2;
        private xbd.ControlLib.xbdFlowControl xbdFlowControl11;
        private xbd.ControlLib.xbdFlowControl xbdFlowControl10;
        private System.Windows.Forms.Label label30;
        private xbd.ControlLib.xbdToggle toggle_Pump1;
        private xbd.ControlLib.xbdToggle toggle_Pump2;
        private System.Windows.Forms.Label label31;
        private System.Windows.Forms.Label label32;
        private System.Windows.Forms.Label label33;
        private System.Windows.Forms.Label label35;
        private System.Windows.Forms.Label lbl_TempIn1;
        private System.Windows.Forms.Label label36;
        private System.Windows.Forms.Label label38;
        private System.Windows.Forms.Label label42;
        private System.Windows.Forms.Label lbl_TempIn2;
        private System.Windows.Forms.Label label40;
        private System.Windows.Forms.Label label39;
        private System.Windows.Forms.Label label46;
        private System.Windows.Forms.Label lbl_TempOut;
        private System.Windows.Forms.Label label44;
        private System.Windows.Forms.Label label43;
        private System.Windows.Forms.Label label48;
        private System.Windows.Forms.Label label47;
        private System.Windows.Forms.Button btn_UserLogin;
        private System.Windows.Forms.Button btn_SysReset;
        private System.Windows.Forms.Label label51;
        private System.Windows.Forms.Label lbl_PreTankOut;
        private System.Windows.Forms.Label label49;
        private System.Windows.Forms.Button btn_Pump1;
        private System.Windows.Forms.Button btn_Pump2;
        private AForge.Controls.VideoSourcePlayer vsp_Panel;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lbl_User;
    }
}

