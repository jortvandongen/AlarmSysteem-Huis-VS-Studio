namespace Alarm
{
    partial class SmartAlarmSystem
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.sensorGrid = new System.Windows.Forms.DataGridView();
            this.labelSystemState = new System.Windows.Forms.Label();
            this.btnArm = new System.Windows.Forms.Button();
            this.btnDisarm = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.btn_AlarmKitchen = new System.Windows.Forms.Button();
            this.btn_AlarmDoor = new System.Windows.Forms.Button();
            this.btn_AlarmMotion = new System.Windows.Forms.Button();
            this.btn_AlarmBedRoom = new System.Windows.Forms.Button();
            this.sensorMotionIcon = new System.Windows.Forms.PictureBox();
            this.sensorWindowToiletIcon = new System.Windows.Forms.PictureBox();
            this.sensorWindowBedroom2Icon = new System.Windows.Forms.PictureBox();
            this.sensorWindowBedroom1Icon = new System.Windows.Forms.PictureBox();
            this.sensorWindowKitchenIcon = new System.Windows.Forms.PictureBox();
            this.sensorWindowCoatrackIcon = new System.Windows.Forms.PictureBox();
            this.sensorWindowLivingRoom2Icon = new System.Windows.Forms.PictureBox();
            this.sensorWindowLivingRoom1Icon = new System.Windows.Forms.PictureBox();
            this.sensorDoorIcon = new System.Windows.Forms.PictureBox();
            this.LayoutHouse = new System.Windows.Forms.PictureBox();
            this.btn_IamHome = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.sensorGrid)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.sensorMotionIcon)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.sensorWindowToiletIcon)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.sensorWindowBedroom2Icon)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.sensorWindowBedroom1Icon)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.sensorWindowKitchenIcon)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.sensorWindowCoatrackIcon)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.sensorWindowLivingRoom2Icon)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.sensorWindowLivingRoom1Icon)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.sensorDoorIcon)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.LayoutHouse)).BeginInit();
            this.SuspendLayout();
            // 
            // sensorGrid
            // 
            this.sensorGrid.AllowUserToDeleteRows = false;
            this.sensorGrid.AllowUserToResizeRows = false;
            this.sensorGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.sensorGrid.Location = new System.Drawing.Point(52, 12);
            this.sensorGrid.Name = "sensorGrid";
            this.sensorGrid.ReadOnly = true;
            this.sensorGrid.RowHeadersWidth = 51;
            this.sensorGrid.RowTemplate.Height = 24;
            this.sensorGrid.Size = new System.Drawing.Size(273, 683);
            this.sensorGrid.TabIndex = 0;
            this.sensorGrid.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.sensorGrid_CellContentClick);
            // 
            // labelSystemState
            // 
            this.labelSystemState.AutoSize = true;
            this.labelSystemState.Font = new System.Drawing.Font("Microsoft Sans Serif", 19.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelSystemState.Location = new System.Drawing.Point(604, 567);
            this.labelSystemState.Name = "labelSystemState";
            this.labelSystemState.Size = new System.Drawing.Size(285, 38);
            this.labelSystemState.TabIndex = 1;
            this.labelSystemState.Text = "System: Disarmed";
            // 
            // btnArm
            // 
            this.btnArm.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnArm.Location = new System.Drawing.Point(1124, 77);
            this.btnArm.Name = "btnArm";
            this.btnArm.Size = new System.Drawing.Size(290, 81);
            this.btnArm.TabIndex = 5;
            this.btnArm.Text = "Arm System";
            this.btnArm.UseVisualStyleBackColor = true;
            this.btnArm.Click += new System.EventHandler(this.btnArm_Click);
            // 
            // btnDisarm
            // 
            this.btnDisarm.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDisarm.Location = new System.Drawing.Point(1124, 195);
            this.btnDisarm.Name = "btnDisarm";
            this.btnDisarm.Size = new System.Drawing.Size(290, 81);
            this.btnDisarm.TabIndex = 6;
            this.btnDisarm.Text = "Disarm System";
            this.btnDisarm.UseVisualStyleBackColor = true;
            this.btnDisarm.Click += new System.EventHandler(this.btnDisarm_Click);
            // 
            // btnClear
            // 
            this.btnClear.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClear.Location = new System.Drawing.Point(1124, 424);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(290, 81);
            this.btnClear.TabIndex = 9;
            this.btnClear.Text = "Clear Alert";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // btn_AlarmKitchen
            // 
            this.btn_AlarmKitchen.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_AlarmKitchen.Location = new System.Drawing.Point(1292, 634);
            this.btn_AlarmKitchen.Name = "btn_AlarmKitchen";
            this.btn_AlarmKitchen.Size = new System.Drawing.Size(153, 61);
            this.btn_AlarmKitchen.TabIndex = 19;
            this.btn_AlarmKitchen.Text = "Simulate Alarm Kitchen";
            this.btn_AlarmKitchen.UseVisualStyleBackColor = true;
            this.btn_AlarmKitchen.Click += new System.EventHandler(this.btn_AlarmKitchen_Click);
            // 
            // btn_AlarmDoor
            // 
            this.btn_AlarmDoor.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_AlarmDoor.Location = new System.Drawing.Point(1292, 567);
            this.btn_AlarmDoor.Name = "btn_AlarmDoor";
            this.btn_AlarmDoor.Size = new System.Drawing.Size(153, 61);
            this.btn_AlarmDoor.TabIndex = 20;
            this.btn_AlarmDoor.Text = "Simulate Alarm Door";
            this.btn_AlarmDoor.UseVisualStyleBackColor = true;
            this.btn_AlarmDoor.Click += new System.EventHandler(this.btn_AlarmDoor_Click);
            // 
            // btn_AlarmMotion
            // 
            this.btn_AlarmMotion.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_AlarmMotion.Location = new System.Drawing.Point(1133, 634);
            this.btn_AlarmMotion.Name = "btn_AlarmMotion";
            this.btn_AlarmMotion.Size = new System.Drawing.Size(153, 61);
            this.btn_AlarmMotion.TabIndex = 22;
            this.btn_AlarmMotion.Text = "Simulate Alarm Motion";
            this.btn_AlarmMotion.UseVisualStyleBackColor = true;
            this.btn_AlarmMotion.Click += new System.EventHandler(this.btn_AlarmMotion_Click);
            // 
            // btn_AlarmBedRoom
            // 
            this.btn_AlarmBedRoom.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_AlarmBedRoom.Location = new System.Drawing.Point(1133, 567);
            this.btn_AlarmBedRoom.Name = "btn_AlarmBedRoom";
            this.btn_AlarmBedRoom.Size = new System.Drawing.Size(153, 61);
            this.btn_AlarmBedRoom.TabIndex = 23;
            this.btn_AlarmBedRoom.Text = "Simulate Alarm Bedroom";
            this.btn_AlarmBedRoom.UseVisualStyleBackColor = true;
            this.btn_AlarmBedRoom.Click += new System.EventHandler(this.btn_AlarmBedRoom_Click);
            // 
            // sensorMotionIcon
            // 
            this.sensorMotionIcon.Location = new System.Drawing.Point(653, 233);
            this.sensorMotionIcon.Name = "sensorMotionIcon";
            this.sensorMotionIcon.Size = new System.Drawing.Size(95, 95);
            this.sensorMotionIcon.TabIndex = 24;
            this.sensorMotionIcon.TabStop = false;
            // 
            // sensorWindowToiletIcon
            // 
            this.sensorWindowToiletIcon.Location = new System.Drawing.Point(686, 24);
            this.sensorWindowToiletIcon.Name = "sensorWindowToiletIcon";
            this.sensorWindowToiletIcon.Size = new System.Drawing.Size(32, 32);
            this.sensorWindowToiletIcon.TabIndex = 18;
            this.sensorWindowToiletIcon.TabStop = false;
            // 
            // sensorWindowBedroom2Icon
            // 
            this.sensorWindowBedroom2Icon.Location = new System.Drawing.Point(517, 24);
            this.sensorWindowBedroom2Icon.Name = "sensorWindowBedroom2Icon";
            this.sensorWindowBedroom2Icon.Size = new System.Drawing.Size(32, 32);
            this.sensorWindowBedroom2Icon.TabIndex = 17;
            this.sensorWindowBedroom2Icon.TabStop = false;
            // 
            // sensorWindowBedroom1Icon
            // 
            this.sensorWindowBedroom1Icon.Location = new System.Drawing.Point(857, 24);
            this.sensorWindowBedroom1Icon.Name = "sensorWindowBedroom1Icon";
            this.sensorWindowBedroom1Icon.Size = new System.Drawing.Size(32, 32);
            this.sensorWindowBedroom1Icon.TabIndex = 16;
            this.sensorWindowBedroom1Icon.TabStop = false;
            // 
            // sensorWindowKitchenIcon
            // 
            this.sensorWindowKitchenIcon.Location = new System.Drawing.Point(917, 495);
            this.sensorWindowKitchenIcon.Name = "sensorWindowKitchenIcon";
            this.sensorWindowKitchenIcon.Size = new System.Drawing.Size(32, 32);
            this.sensorWindowKitchenIcon.TabIndex = 15;
            this.sensorWindowKitchenIcon.TabStop = false;
            // 
            // sensorWindowCoatrackIcon
            // 
            this.sensorWindowCoatrackIcon.Location = new System.Drawing.Point(779, 495);
            this.sensorWindowCoatrackIcon.Name = "sensorWindowCoatrackIcon";
            this.sensorWindowCoatrackIcon.Size = new System.Drawing.Size(32, 32);
            this.sensorWindowCoatrackIcon.TabIndex = 14;
            this.sensorWindowCoatrackIcon.TabStop = false;
            // 
            // sensorWindowLivingRoom2Icon
            // 
            this.sensorWindowLivingRoom2Icon.Location = new System.Drawing.Point(499, 495);
            this.sensorWindowLivingRoom2Icon.Name = "sensorWindowLivingRoom2Icon";
            this.sensorWindowLivingRoom2Icon.Size = new System.Drawing.Size(32, 32);
            this.sensorWindowLivingRoom2Icon.TabIndex = 13;
            this.sensorWindowLivingRoom2Icon.TabStop = false;
            // 
            // sensorWindowLivingRoom1Icon
            // 
            this.sensorWindowLivingRoom1Icon.BackColor = System.Drawing.Color.Transparent;
            this.sensorWindowLivingRoom1Icon.Location = new System.Drawing.Point(405, 310);
            this.sensorWindowLivingRoom1Icon.Name = "sensorWindowLivingRoom1Icon";
            this.sensorWindowLivingRoom1Icon.Size = new System.Drawing.Size(32, 32);
            this.sensorWindowLivingRoom1Icon.TabIndex = 12;
            this.sensorWindowLivingRoom1Icon.TabStop = false;
            // 
            // sensorDoorIcon
            // 
            this.sensorDoorIcon.BackColor = System.Drawing.Color.Transparent;
            this.sensorDoorIcon.Location = new System.Drawing.Point(677, 495);
            this.sensorDoorIcon.Name = "sensorDoorIcon";
            this.sensorDoorIcon.Size = new System.Drawing.Size(32, 32);
            this.sensorDoorIcon.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.sensorDoorIcon.TabIndex = 11;
            this.sensorDoorIcon.TabStop = false;
            // 
            // LayoutHouse
            // 
            this.LayoutHouse.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.LayoutHouse.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.LayoutHouse.Image = global::Alarm.Properties.Resources.Plattegrond_van_een_woning_2;
            this.LayoutHouse.Location = new System.Drawing.Point(383, 12);
            this.LayoutHouse.Name = "LayoutHouse";
            this.LayoutHouse.Size = new System.Drawing.Size(696, 516);
            this.LayoutHouse.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.LayoutHouse.TabIndex = 10;
            this.LayoutHouse.TabStop = false;
            // 
            // btn_IamHome
            // 
            this.btn_IamHome.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_IamHome.Location = new System.Drawing.Point(1124, 310);
            this.btn_IamHome.Name = "btn_IamHome";
            this.btn_IamHome.Size = new System.Drawing.Size(290, 81);
            this.btn_IamHome.TabIndex = 25;
            this.btn_IamHome.Text = "I am Home";
            this.btn_IamHome.UseVisualStyleBackColor = true;
            this.btn_IamHome.Click += new System.EventHandler(this.btn_IamHome_Click);
            // 
            // SmartAlarmSystem
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1482, 736);
            this.Controls.Add(this.btn_IamHome);
            this.Controls.Add(this.sensorMotionIcon);
            this.Controls.Add(this.btn_AlarmBedRoom);
            this.Controls.Add(this.btn_AlarmMotion);
            this.Controls.Add(this.btn_AlarmDoor);
            this.Controls.Add(this.btn_AlarmKitchen);
            this.Controls.Add(this.sensorWindowToiletIcon);
            this.Controls.Add(this.sensorWindowBedroom2Icon);
            this.Controls.Add(this.sensorWindowBedroom1Icon);
            this.Controls.Add(this.sensorWindowKitchenIcon);
            this.Controls.Add(this.sensorWindowCoatrackIcon);
            this.Controls.Add(this.sensorWindowLivingRoom2Icon);
            this.Controls.Add(this.sensorWindowLivingRoom1Icon);
            this.Controls.Add(this.sensorDoorIcon);
            this.Controls.Add(this.LayoutHouse);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.btnDisarm);
            this.Controls.Add(this.btnArm);
            this.Controls.Add(this.labelSystemState);
            this.Controls.Add(this.sensorGrid);
            this.Cursor = System.Windows.Forms.Cursors.Hand;
            this.Name = "SmartAlarmSystem";
            this.Text = "I am Home";
            this.Load += new System.EventHandler(this.dd_Load);
            ((System.ComponentModel.ISupportInitialize)(this.sensorGrid)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.sensorMotionIcon)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.sensorWindowToiletIcon)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.sensorWindowBedroom2Icon)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.sensorWindowBedroom1Icon)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.sensorWindowKitchenIcon)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.sensorWindowCoatrackIcon)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.sensorWindowLivingRoom2Icon)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.sensorWindowLivingRoom1Icon)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.sensorDoorIcon)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.LayoutHouse)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView sensorGrid;
        private System.Windows.Forms.Label labelSystemState;
        private System.Windows.Forms.Button btnArm;
        private System.Windows.Forms.Button btnDisarm;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.PictureBox LayoutHouse;
        private System.Windows.Forms.PictureBox sensorDoorIcon;
        private System.Windows.Forms.PictureBox sensorWindowLivingRoom1Icon;
        private System.Windows.Forms.PictureBox sensorWindowLivingRoom2Icon;
        private System.Windows.Forms.PictureBox sensorWindowCoatrackIcon;
        private System.Windows.Forms.PictureBox sensorWindowKitchenIcon;
        private System.Windows.Forms.PictureBox sensorWindowBedroom1Icon;
        private System.Windows.Forms.PictureBox sensorWindowBedroom2Icon;
        private System.Windows.Forms.PictureBox sensorWindowToiletIcon;
        private System.Windows.Forms.Button btn_AlarmKitchen;
        private System.Windows.Forms.Button btn_AlarmDoor;
        private System.Windows.Forms.Button btn_AlarmMotion;
        private System.Windows.Forms.Button btn_AlarmBedRoom;
        private System.Windows.Forms.PictureBox sensorMotionIcon;
        private System.Windows.Forms.Button btn_IamHome;
    }
}

