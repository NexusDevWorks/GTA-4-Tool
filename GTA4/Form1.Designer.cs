namespace GTA4
{
    partial class Form1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.panelControl1 = new DevExpress.XtraEditors.PanelControl();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.groupControl1 = new DevExpress.XtraEditors.GroupControl();
            this.conButton = new DevExpress.XtraEditors.SimpleButton();
            this.panelControl2 = new DevExpress.XtraEditors.PanelControl();
            this.groupControl2 = new DevExpress.XtraEditors.GroupControl();
            this.togCrouchBtn = new DevExpress.XtraEditors.SimpleButton();
            this.togJumpBtn = new DevExpress.XtraEditors.SimpleButton();
            this.weaponsOnDeathBtn = new DevExpress.XtraEditors.SimpleButton();
            this.godModeBtn = new DevExpress.XtraEditors.SimpleButton();
            this.telePedBtn = new DevExpress.XtraEditors.SimpleButton();
            this.loadLocBtn = new DevExpress.XtraEditors.SimpleButton();
            this.saveLocBtn = new DevExpress.XtraEditors.SimpleButton();
            this.teleVehiclesBtn = new DevExpress.XtraEditors.SimpleButton();
            this.playerControlBtn = new DevExpress.XtraEditors.SimpleButton();
            this.gangHassleBtn = new DevExpress.XtraEditors.SimpleButton();
            this.fireProofBtn = new DevExpress.XtraEditors.SimpleButton();
            this.healthCareBtn = new DevExpress.XtraEditors.SimpleButton();
            this.driveByBtn = new DevExpress.XtraEditors.SimpleButton();
            this.fastReloadBtn = new DevExpress.XtraEditors.SimpleButton();
            this.nevaTiredBtn = new DevExpress.XtraEditors.SimpleButton();
            this.removeWantedBtn = new DevExpress.XtraEditors.SimpleButton();
            this.separatorControl2 = new DevExpress.XtraEditors.SeparatorControl();
            this.separatorControl1 = new DevExpress.XtraEditors.SeparatorControl();
            this.fullArmourBtn = new DevExpress.XtraEditors.SimpleButton();
            this.fullHealthBtn = new DevExpress.XtraEditors.SimpleButton();
            this.panelControl3 = new DevExpress.XtraEditors.PanelControl();
            this.removeCustomValue = new DevExpress.XtraEditors.SimpleButton();
            this.addCustomValue = new DevExpress.XtraEditors.SimpleButton();
            this.moneyValueText = new DevExpress.XtraEditors.TextEdit();
            this.takeMoneyButton = new DevExpress.XtraEditors.SimpleButton();
            this.addMoneyBtn = new DevExpress.XtraEditors.SimpleButton();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.panelControl1)).BeginInit();
            this.panelControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.groupControl1)).BeginInit();
            this.groupControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.panelControl2)).BeginInit();
            this.panelControl2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.groupControl2)).BeginInit();
            this.groupControl2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.separatorControl2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.separatorControl1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelControl3)).BeginInit();
            this.panelControl3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.moneyValueText.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.SuspendLayout();
            // 
            // panelControl1
            // 
            this.panelControl1.Controls.Add(this.pictureBox1);
            this.panelControl1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelControl1.Location = new System.Drawing.Point(0, 0);
            this.panelControl1.Name = "panelControl1";
            this.panelControl1.Size = new System.Drawing.Size(491, 147);
            this.panelControl1.TabIndex = 0;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(2, 2);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(487, 143);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 1;
            this.pictureBox1.TabStop = false;
            // 
            // groupControl1
            // 
            this.groupControl1.Controls.Add(this.conButton);
            this.groupControl1.Location = new System.Drawing.Point(2, 153);
            this.groupControl1.Name = "groupControl1";
            this.groupControl1.Size = new System.Drawing.Size(489, 58);
            this.groupControl1.TabIndex = 1;
            this.groupControl1.Text = "Console";
            // 
            // conButton
            // 
            this.conButton.Location = new System.Drawing.Point(10, 24);
            this.conButton.Name = "conButton";
            this.conButton.Size = new System.Drawing.Size(158, 23);
            this.conButton.TabIndex = 0;
            this.conButton.Text = "Connect to Console";
            this.conButton.Click += new System.EventHandler(this.conButton_Click);
            // 
            // panelControl2
            // 
            this.panelControl2.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.panelControl2.Controls.Add(this.groupControl2);
            this.panelControl2.Location = new System.Drawing.Point(0, 217);
            this.panelControl2.Name = "panelControl2";
            this.panelControl2.Size = new System.Drawing.Size(491, 455);
            this.panelControl2.TabIndex = 2;
            // 
            // groupControl2
            // 
            this.groupControl2.Controls.Add(this.pictureBox2);
            this.groupControl2.Controls.Add(this.togCrouchBtn);
            this.groupControl2.Controls.Add(this.togJumpBtn);
            this.groupControl2.Controls.Add(this.weaponsOnDeathBtn);
            this.groupControl2.Controls.Add(this.godModeBtn);
            this.groupControl2.Controls.Add(this.telePedBtn);
            this.groupControl2.Controls.Add(this.loadLocBtn);
            this.groupControl2.Controls.Add(this.saveLocBtn);
            this.groupControl2.Controls.Add(this.teleVehiclesBtn);
            this.groupControl2.Controls.Add(this.playerControlBtn);
            this.groupControl2.Controls.Add(this.gangHassleBtn);
            this.groupControl2.Controls.Add(this.fireProofBtn);
            this.groupControl2.Controls.Add(this.healthCareBtn);
            this.groupControl2.Controls.Add(this.driveByBtn);
            this.groupControl2.Controls.Add(this.fastReloadBtn);
            this.groupControl2.Controls.Add(this.nevaTiredBtn);
            this.groupControl2.Controls.Add(this.removeWantedBtn);
            this.groupControl2.Controls.Add(this.separatorControl2);
            this.groupControl2.Controls.Add(this.separatorControl1);
            this.groupControl2.Controls.Add(this.fullArmourBtn);
            this.groupControl2.Controls.Add(this.fullHealthBtn);
            this.groupControl2.Controls.Add(this.panelControl3);
            this.groupControl2.Controls.Add(this.takeMoneyButton);
            this.groupControl2.Controls.Add(this.addMoneyBtn);
            this.groupControl2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupControl2.Location = new System.Drawing.Point(0, 0);
            this.groupControl2.Name = "groupControl2";
            this.groupControl2.Size = new System.Drawing.Size(491, 455);
            this.groupControl2.TabIndex = 0;
            this.groupControl2.Text = "Cheats";
            // 
            // togCrouchBtn
            // 
            this.togCrouchBtn.Location = new System.Drawing.Point(9, 323);
            this.togCrouchBtn.Name = "togCrouchBtn";
            this.togCrouchBtn.Size = new System.Drawing.Size(155, 23);
            this.togCrouchBtn.TabIndex = 22;
            this.togCrouchBtn.Text = "Crouch";
            this.togCrouchBtn.Click += new System.EventHandler(this.togCrouchBtn_Click);
            // 
            // togJumpBtn
            // 
            this.togJumpBtn.Location = new System.Drawing.Point(319, 294);
            this.togJumpBtn.Name = "togJumpBtn";
            this.togJumpBtn.Size = new System.Drawing.Size(155, 23);
            this.togJumpBtn.TabIndex = 21;
            this.togJumpBtn.Text = "Jump";
            this.togJumpBtn.Click += new System.EventHandler(this.togJumpBtn_Click);
            // 
            // weaponsOnDeathBtn
            // 
            this.weaponsOnDeathBtn.Location = new System.Drawing.Point(164, 294);
            this.weaponsOnDeathBtn.Name = "weaponsOnDeathBtn";
            this.weaponsOnDeathBtn.Size = new System.Drawing.Size(155, 23);
            this.weaponsOnDeathBtn.TabIndex = 20;
            this.weaponsOnDeathBtn.Text = "Keep Weapons on Death";
            this.weaponsOnDeathBtn.Click += new System.EventHandler(this.weaponsOnDeathBtn_Click);
            // 
            // godModeBtn
            // 
            this.godModeBtn.Location = new System.Drawing.Point(9, 294);
            this.godModeBtn.Name = "godModeBtn";
            this.godModeBtn.Size = new System.Drawing.Size(155, 23);
            this.godModeBtn.TabIndex = 19;
            this.godModeBtn.Text = "God Mode";
            this.godModeBtn.Click += new System.EventHandler(this.godModeBtn_Click);
            // 
            // telePedBtn
            // 
            this.telePedBtn.Location = new System.Drawing.Point(319, 265);
            this.telePedBtn.Name = "telePedBtn";
            this.telePedBtn.Size = new System.Drawing.Size(155, 23);
            this.telePedBtn.TabIndex = 18;
            this.telePedBtn.Text = "Teleport Pedestrians";
            this.telePedBtn.Click += new System.EventHandler(this.telePedBtn_Click);
            // 
            // loadLocBtn
            // 
            this.loadLocBtn.Location = new System.Drawing.Point(164, 265);
            this.loadLocBtn.Name = "loadLocBtn";
            this.loadLocBtn.Size = new System.Drawing.Size(155, 23);
            this.loadLocBtn.TabIndex = 17;
            this.loadLocBtn.Text = "Load Location";
            this.loadLocBtn.Click += new System.EventHandler(this.loadLocBtn_Click);
            // 
            // saveLocBtn
            // 
            this.saveLocBtn.Location = new System.Drawing.Point(9, 265);
            this.saveLocBtn.Name = "saveLocBtn";
            this.saveLocBtn.Size = new System.Drawing.Size(155, 23);
            this.saveLocBtn.TabIndex = 16;
            this.saveLocBtn.Text = "Save Location";
            this.saveLocBtn.Click += new System.EventHandler(this.saveLocBtn_Click);
            // 
            // teleVehiclesBtn
            // 
            this.teleVehiclesBtn.Location = new System.Drawing.Point(319, 236);
            this.teleVehiclesBtn.Name = "teleVehiclesBtn";
            this.teleVehiclesBtn.Size = new System.Drawing.Size(155, 23);
            this.teleVehiclesBtn.TabIndex = 15;
            this.teleVehiclesBtn.Text = "Teleport Vehicles To Player";
            this.teleVehiclesBtn.Click += new System.EventHandler(this.teleVehiclesBtn_Click);
            // 
            // playerControlBtn
            // 
            this.playerControlBtn.Location = new System.Drawing.Point(164, 236);
            this.playerControlBtn.Name = "playerControlBtn";
            this.playerControlBtn.Size = new System.Drawing.Size(155, 23);
            this.playerControlBtn.TabIndex = 14;
            this.playerControlBtn.Text = "Player Control";
            this.playerControlBtn.Click += new System.EventHandler(this.playerControlBtn_Click);
            // 
            // gangHassleBtn
            // 
            this.gangHassleBtn.Location = new System.Drawing.Point(9, 236);
            this.gangHassleBtn.Name = "gangHassleBtn";
            this.gangHassleBtn.Size = new System.Drawing.Size(155, 23);
            this.gangHassleBtn.TabIndex = 13;
            this.gangHassleBtn.Text = "Gangs Can Hassle";
            this.gangHassleBtn.Click += new System.EventHandler(this.gangHassleBtn_Click);
            // 
            // fireProofBtn
            // 
            this.fireProofBtn.Location = new System.Drawing.Point(319, 207);
            this.fireProofBtn.Name = "fireProofBtn";
            this.fireProofBtn.Size = new System.Drawing.Size(155, 23);
            this.fireProofBtn.TabIndex = 12;
            this.fireProofBtn.Text = "Fire Proof";
            this.fireProofBtn.Click += new System.EventHandler(this.fireProofBtn_Click);
            // 
            // healthCareBtn
            // 
            this.healthCareBtn.Location = new System.Drawing.Point(164, 207);
            this.healthCareBtn.Name = "healthCareBtn";
            this.healthCareBtn.Size = new System.Drawing.Size(155, 23);
            this.healthCareBtn.TabIndex = 11;
            this.healthCareBtn.Text = "Free Health Care";
            this.healthCareBtn.Click += new System.EventHandler(this.healthCareBtn_Click);
            // 
            // driveByBtn
            // 
            this.driveByBtn.Location = new System.Drawing.Point(9, 207);
            this.driveByBtn.Name = "driveByBtn";
            this.driveByBtn.Size = new System.Drawing.Size(155, 23);
            this.driveByBtn.TabIndex = 10;
            this.driveByBtn.Text = "Drive By";
            this.driveByBtn.Click += new System.EventHandler(this.driveByBtn_Click);
            // 
            // fastReloadBtn
            // 
            this.fastReloadBtn.Location = new System.Drawing.Point(319, 178);
            this.fastReloadBtn.Name = "fastReloadBtn";
            this.fastReloadBtn.Size = new System.Drawing.Size(155, 23);
            this.fastReloadBtn.TabIndex = 9;
            this.fastReloadBtn.Text = "Fast Reload";
            this.fastReloadBtn.Click += new System.EventHandler(this.fastReloadBtn_Click);
            // 
            // nevaTiredBtn
            // 
            this.nevaTiredBtn.Location = new System.Drawing.Point(164, 178);
            this.nevaTiredBtn.Name = "nevaTiredBtn";
            this.nevaTiredBtn.Size = new System.Drawing.Size(155, 23);
            this.nevaTiredBtn.TabIndex = 8;
            this.nevaTiredBtn.Text = "Never Tired";
            this.nevaTiredBtn.Click += new System.EventHandler(this.nevaTiredBtn_Click);
            // 
            // removeWantedBtn
            // 
            this.removeWantedBtn.Location = new System.Drawing.Point(9, 178);
            this.removeWantedBtn.Name = "removeWantedBtn";
            this.removeWantedBtn.Size = new System.Drawing.Size(155, 23);
            this.removeWantedBtn.TabIndex = 7;
            this.removeWantedBtn.Text = "Remove Wanted";
            this.removeWantedBtn.Click += new System.EventHandler(this.removeWantedBtn_Click);
            // 
            // separatorControl2
            // 
            this.separatorControl2.Location = new System.Drawing.Point(5, 149);
            this.separatorControl2.Name = "separatorControl2";
            this.separatorControl2.Size = new System.Drawing.Size(474, 23);
            this.separatorControl2.TabIndex = 6;
            // 
            // separatorControl1
            // 
            this.separatorControl1.Location = new System.Drawing.Point(5, 91);
            this.separatorControl1.Name = "separatorControl1";
            this.separatorControl1.Size = new System.Drawing.Size(474, 23);
            this.separatorControl1.TabIndex = 5;
            // 
            // fullArmourBtn
            // 
            this.fullArmourBtn.Location = new System.Drawing.Point(176, 120);
            this.fullArmourBtn.Name = "fullArmourBtn";
            this.fullArmourBtn.Size = new System.Drawing.Size(158, 23);
            this.fullArmourBtn.TabIndex = 4;
            this.fullArmourBtn.Text = "Full Armour";
            this.fullArmourBtn.Click += new System.EventHandler(this.fullArmourBtn_Click);
            // 
            // fullHealthBtn
            // 
            this.fullHealthBtn.Location = new System.Drawing.Point(12, 120);
            this.fullHealthBtn.Name = "fullHealthBtn";
            this.fullHealthBtn.Size = new System.Drawing.Size(158, 23);
            this.fullHealthBtn.TabIndex = 3;
            this.fullHealthBtn.Text = "Full Health";
            this.fullHealthBtn.Click += new System.EventHandler(this.fullHealthBtn_Click);
            // 
            // panelControl3
            // 
            this.panelControl3.Controls.Add(this.removeCustomValue);
            this.panelControl3.Controls.Add(this.addCustomValue);
            this.panelControl3.Controls.Add(this.moneyValueText);
            this.panelControl3.Location = new System.Drawing.Point(176, 24);
            this.panelControl3.Name = "panelControl3";
            this.panelControl3.Size = new System.Drawing.Size(303, 61);
            this.panelControl3.TabIndex = 2;
            // 
            // removeCustomValue
            // 
            this.removeCustomValue.Location = new System.Drawing.Point(152, 31);
            this.removeCustomValue.Name = "removeCustomValue";
            this.removeCustomValue.Size = new System.Drawing.Size(146, 23);
            this.removeCustomValue.TabIndex = 4;
            this.removeCustomValue.Text = "Remove Custom Value";
            this.removeCustomValue.Click += new System.EventHandler(this.removeCustomValue_Click);
            // 
            // addCustomValue
            // 
            this.addCustomValue.Location = new System.Drawing.Point(5, 31);
            this.addCustomValue.Name = "addCustomValue";
            this.addCustomValue.Size = new System.Drawing.Size(146, 23);
            this.addCustomValue.TabIndex = 3;
            this.addCustomValue.Text = "Add Custom Value";
            this.addCustomValue.Click += new System.EventHandler(this.addCustomValue_Click);
            // 
            // moneyValueText
            // 
            this.moneyValueText.Location = new System.Drawing.Point(5, 5);
            this.moneyValueText.Name = "moneyValueText";
            this.moneyValueText.Size = new System.Drawing.Size(293, 20);
            this.moneyValueText.TabIndex = 0;
            // 
            // takeMoneyButton
            // 
            this.takeMoneyButton.Location = new System.Drawing.Point(12, 57);
            this.takeMoneyButton.Name = "takeMoneyButton";
            this.takeMoneyButton.Size = new System.Drawing.Size(158, 23);
            this.takeMoneyButton.TabIndex = 1;
            this.takeMoneyButton.Text = "Take $100000";
            this.takeMoneyButton.Click += new System.EventHandler(this.takeMoneyButton_Click);
            // 
            // addMoneyBtn
            // 
            this.addMoneyBtn.Location = new System.Drawing.Point(12, 28);
            this.addMoneyBtn.Name = "addMoneyBtn";
            this.addMoneyBtn.Size = new System.Drawing.Size(158, 23);
            this.addMoneyBtn.TabIndex = 0;
            this.addMoneyBtn.Text = "Add $100000";
            this.addMoneyBtn.Click += new System.EventHandler(this.addMoneyBtn_Click);
            // 
            // pictureBox2
            // 
            this.pictureBox2.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox2.Image")));
            this.pictureBox2.Location = new System.Drawing.Point(5, 352);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(481, 98);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox2.TabIndex = 23;
            this.pictureBox2.TabStop = false;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(491, 675);
            this.Controls.Add(this.panelControl2);
            this.Controls.Add(this.groupControl1);
            this.Controls.Add(this.panelControl1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.IconOptions.Image = ((System.Drawing.Image)(resources.GetObject("Form1.IconOptions.Image")));
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Grand Theft Auto 4 Tool";
            ((System.ComponentModel.ISupportInitialize)(this.panelControl1)).EndInit();
            this.panelControl1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.groupControl1)).EndInit();
            this.groupControl1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.panelControl2)).EndInit();
            this.panelControl2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.groupControl2)).EndInit();
            this.groupControl2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.separatorControl2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.separatorControl1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelControl3)).EndInit();
            this.panelControl3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.moneyValueText.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraEditors.PanelControl panelControl1;
        private System.Windows.Forms.PictureBox pictureBox1;
        private DevExpress.XtraEditors.GroupControl groupControl1;
        private DevExpress.XtraEditors.SimpleButton conButton;
        private DevExpress.XtraEditors.PanelControl panelControl2;
        private DevExpress.XtraEditors.GroupControl groupControl2;
        private DevExpress.XtraEditors.SimpleButton takeMoneyButton;
        private DevExpress.XtraEditors.SimpleButton addMoneyBtn;
        private DevExpress.XtraEditors.PanelControl panelControl3;
        private DevExpress.XtraEditors.SimpleButton addCustomValue;
        private DevExpress.XtraEditors.TextEdit moneyValueText;
        private DevExpress.XtraEditors.SimpleButton removeCustomValue;
        private DevExpress.XtraEditors.SeparatorControl separatorControl2;
        private DevExpress.XtraEditors.SeparatorControl separatorControl1;
        private DevExpress.XtraEditors.SimpleButton fullArmourBtn;
        private DevExpress.XtraEditors.SimpleButton fullHealthBtn;
        private DevExpress.XtraEditors.SimpleButton removeWantedBtn;
        private DevExpress.XtraEditors.SimpleButton nevaTiredBtn;
        private DevExpress.XtraEditors.SimpleButton fastReloadBtn;
        private DevExpress.XtraEditors.SimpleButton fireProofBtn;
        private DevExpress.XtraEditors.SimpleButton healthCareBtn;
        private DevExpress.XtraEditors.SimpleButton driveByBtn;
        private DevExpress.XtraEditors.SimpleButton teleVehiclesBtn;
        private DevExpress.XtraEditors.SimpleButton playerControlBtn;
        private DevExpress.XtraEditors.SimpleButton gangHassleBtn;
        private DevExpress.XtraEditors.SimpleButton telePedBtn;
        private DevExpress.XtraEditors.SimpleButton loadLocBtn;
        private DevExpress.XtraEditors.SimpleButton saveLocBtn;
        private DevExpress.XtraEditors.SimpleButton godModeBtn;
        private DevExpress.XtraEditors.SimpleButton weaponsOnDeathBtn;
        private DevExpress.XtraEditors.SimpleButton togJumpBtn;
        private DevExpress.XtraEditors.SimpleButton togCrouchBtn;
        private System.Windows.Forms.PictureBox pictureBox2;
    }
}

