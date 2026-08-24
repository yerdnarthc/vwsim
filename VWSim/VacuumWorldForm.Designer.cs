namespace VWSim
{
    partial class VacuumWorldForm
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
            this.buttonSimulate = new System.Windows.Forms.Button();
            this.labelStatus = new System.Windows.Forms.Label();
            this.buttonCancel = new System.Windows.Forms.Button();
            this.labelVWSim = new System.Windows.Forms.Label();
            this.labelSubtitle = new System.Windows.Forms.Label();
            this.labelGridSize = new System.Windows.Forms.Label();
            this.comboBoxGridSizes = new System.Windows.Forms.ComboBox();
            this.trackBarSimulationSpeed = new System.Windows.Forms.TrackBar();
            this.labelSpeedTitle = new System.Windows.Forms.Label();
            this.labelSimulationSpeed = new System.Windows.Forms.Label();
            this.agentSimulationPanelMBRA = new VWSim.AgentSimulationPanel();
            this.agentSimulationPanelRandom = new VWSim.AgentSimulationPanel();
            this.agentSimulationPanelSFA = new VWSim.AgentSimulationPanel();
            ((System.ComponentModel.ISupportInitialize)(this.trackBarSimulationSpeed)).BeginInit();
            this.SuspendLayout();
            // 
            // buttonSimulate
            // 
            this.buttonSimulate.BackColor = System.Drawing.Color.White;
            this.buttonSimulate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonSimulate.Font = new System.Drawing.Font("Inter", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonSimulate.Location = new System.Drawing.Point(35, 232);
            this.buttonSimulate.Name = "buttonSimulate";
            this.buttonSimulate.Size = new System.Drawing.Size(144, 45);
            this.buttonSimulate.TabIndex = 5;
            this.buttonSimulate.Text = "SIMULATE";
            this.buttonSimulate.UseVisualStyleBackColor = false;
            this.buttonSimulate.Click += new System.EventHandler(this.buttonSimulate_Click);
            // 
            // labelStatus
            // 
            this.labelStatus.AutoSize = true;
            this.labelStatus.Font = new System.Drawing.Font("Inter", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelStatus.ForeColor = System.Drawing.Color.White;
            this.labelStatus.Location = new System.Drawing.Point(31, 330);
            this.labelStatus.Name = "labelStatus";
            this.labelStatus.Size = new System.Drawing.Size(131, 19);
            this.labelStatus.TabIndex = 7;
            this.labelStatus.Text = "Simulation status";
            this.labelStatus.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // buttonCancel
            // 
            this.buttonCancel.BackColor = System.Drawing.Color.Red;
            this.buttonCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonCancel.Font = new System.Drawing.Font("Inter", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonCancel.ForeColor = System.Drawing.Color.White;
            this.buttonCancel.Location = new System.Drawing.Point(203, 232);
            this.buttonCancel.Name = "buttonCancel";
            this.buttonCancel.Size = new System.Drawing.Size(142, 45);
            this.buttonCancel.TabIndex = 8;
            this.buttonCancel.Text = "CANCEL";
            this.buttonCancel.UseVisualStyleBackColor = false;
            this.buttonCancel.Click += new System.EventHandler(this.buttonCancel_Click);
            // 
            // labelVWSim
            // 
            this.labelVWSim.AutoSize = true;
            this.labelVWSim.Font = new System.Drawing.Font("Unispace", 72F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelVWSim.ForeColor = System.Drawing.Color.White;
            this.labelVWSim.Location = new System.Drawing.Point(1, 61);
            this.labelVWSim.Name = "labelVWSim";
            this.labelVWSim.Size = new System.Drawing.Size(344, 115);
            this.labelVWSim.TabIndex = 9;
            this.labelVWSim.Text = "VWSim";
            // 
            // labelSubtitle
            // 
            this.labelSubtitle.AutoSize = true;
            this.labelSubtitle.Font = new System.Drawing.Font("Unispace", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelSubtitle.ForeColor = System.Drawing.Color.White;
            this.labelSubtitle.Location = new System.Drawing.Point(31, 176);
            this.labelSubtitle.Name = "labelSubtitle";
            this.labelSubtitle.Size = new System.Drawing.Size(299, 19);
            this.labelSubtitle.TabIndex = 10;
            this.labelSubtitle.Text = "Vacuum World Pocket Simulator";
            // 
            // labelGridSize
            // 
            this.labelGridSize.AutoSize = true;
            this.labelGridSize.Font = new System.Drawing.Font("Unispace", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelGridSize.ForeColor = System.Drawing.Color.White;
            this.labelGridSize.Location = new System.Drawing.Point(43, 597);
            this.labelGridSize.Name = "labelGridSize";
            this.labelGridSize.Size = new System.Drawing.Size(118, 23);
            this.labelGridSize.TabIndex = 14;
            this.labelGridSize.Text = "Grid Size";
            // 
            // comboBoxGridSizes
            // 
            this.comboBoxGridSizes.DropDownHeight = 150;
            this.comboBoxGridSizes.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxGridSizes.Font = new System.Drawing.Font("Unispace", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comboBoxGridSizes.FormattingEnabled = true;
            this.comboBoxGridSizes.IntegralHeight = false;
            this.comboBoxGridSizes.ItemHeight = 19;
            this.comboBoxGridSizes.Items.AddRange(new object[] {
            "2x2",
            "3x3",
            "4x4",
            "5x5"});
            this.comboBoxGridSizes.Location = new System.Drawing.Point(191, 593);
            this.comboBoxGridSizes.Name = "comboBoxGridSizes";
            this.comboBoxGridSizes.Size = new System.Drawing.Size(106, 27);
            this.comboBoxGridSizes.TabIndex = 15;
            this.comboBoxGridSizes.SelectedIndexChanged += new System.EventHandler(this.comboBoxGridSizes_SelectedIndexChanged);
            // 
            // trackBarSimulationSpeed
            // 
            this.trackBarSimulationSpeed.AutoSize = false;
            this.trackBarSimulationSpeed.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(49)))), ((int)(((byte)(49)))), ((int)(((byte)(49)))));
            this.trackBarSimulationSpeed.Enabled = false;
            this.trackBarSimulationSpeed.LargeChange = 100;
            this.trackBarSimulationSpeed.Location = new System.Drawing.Point(35, 461);
            this.trackBarSimulationSpeed.Maximum = 2000;
            this.trackBarSimulationSpeed.Minimum = 50;
            this.trackBarSimulationSpeed.Name = "trackBarSimulationSpeed";
            this.trackBarSimulationSpeed.Size = new System.Drawing.Size(310, 45);
            this.trackBarSimulationSpeed.SmallChange = 50;
            this.trackBarSimulationSpeed.TabIndex = 16;
            this.trackBarSimulationSpeed.TickFrequency = 50;
            this.trackBarSimulationSpeed.Value = 300;
            this.trackBarSimulationSpeed.Scroll += new System.EventHandler(this.trackBarSimulationSpeed_Scroll);
            // 
            // labelSpeedTitle
            // 
            this.labelSpeedTitle.AutoSize = true;
            this.labelSpeedTitle.Font = new System.Drawing.Font("Unispace", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelSpeedTitle.ForeColor = System.Drawing.Color.White;
            this.labelSpeedTitle.Location = new System.Drawing.Point(31, 420);
            this.labelSpeedTitle.Name = "labelSpeedTitle";
            this.labelSpeedTitle.Size = new System.Drawing.Size(190, 23);
            this.labelSpeedTitle.TabIndex = 17;
            this.labelSpeedTitle.Text = "Animation Speed";
            // 
            // labelSimulationSpeed
            // 
            this.labelSimulationSpeed.AutoSize = true;
            this.labelSimulationSpeed.Font = new System.Drawing.Font("Unispace", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelSimulationSpeed.ForeColor = System.Drawing.Color.White;
            this.labelSimulationSpeed.Location = new System.Drawing.Point(31, 513);
            this.labelSimulationSpeed.Name = "labelSimulationSpeed";
            this.labelSimulationSpeed.Size = new System.Drawing.Size(116, 18);
            this.labelSimulationSpeed.TabIndex = 18;
            this.labelSimulationSpeed.Text = "Speed: 300ms";
            // 
            // agentSimulationPanelMBRA
            // 
            this.agentSimulationPanelMBRA.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(49)))), ((int)(((byte)(49)))), ((int)(((byte)(49)))));
            this.agentSimulationPanelMBRA.Location = new System.Drawing.Point(1289, 61);
            this.agentSimulationPanelMBRA.Name = "agentSimulationPanelMBRA";
            this.agentSimulationPanelMBRA.Renderer = null;
            this.agentSimulationPanelMBRA.Size = new System.Drawing.Size(430, 861);
            this.agentSimulationPanelMBRA.TabIndex = 13;
            // 
            // agentSimulationPanelRandom
            // 
            this.agentSimulationPanelRandom.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(49)))), ((int)(((byte)(49)))), ((int)(((byte)(49)))));
            this.agentSimulationPanelRandom.Location = new System.Drawing.Point(394, 61);
            this.agentSimulationPanelRandom.Name = "agentSimulationPanelRandom";
            this.agentSimulationPanelRandom.Renderer = null;
            this.agentSimulationPanelRandom.Size = new System.Drawing.Size(430, 861);
            this.agentSimulationPanelRandom.TabIndex = 11;
            // 
            // agentSimulationPanelSFA
            // 
            this.agentSimulationPanelSFA.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(49)))), ((int)(((byte)(49)))), ((int)(((byte)(49)))));
            this.agentSimulationPanelSFA.Location = new System.Drawing.Point(841, 61);
            this.agentSimulationPanelSFA.Name = "agentSimulationPanelSFA";
            this.agentSimulationPanelSFA.Renderer = null;
            this.agentSimulationPanelSFA.Size = new System.Drawing.Size(430, 861);
            this.agentSimulationPanelSFA.TabIndex = 12;
            // 
            // VacuumWorldForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(49)))), ((int)(((byte)(49)))), ((int)(((byte)(49)))));
            this.ClientSize = new System.Drawing.Size(1784, 961);
            this.Controls.Add(this.labelSimulationSpeed);
            this.Controls.Add(this.labelSpeedTitle);
            this.Controls.Add(this.trackBarSimulationSpeed);
            this.Controls.Add(this.comboBoxGridSizes);
            this.Controls.Add(this.labelGridSize);
            this.Controls.Add(this.agentSimulationPanelMBRA);
            this.Controls.Add(this.agentSimulationPanelRandom);
            this.Controls.Add(this.agentSimulationPanelSFA);
            this.Controls.Add(this.labelSubtitle);
            this.Controls.Add(this.labelVWSim);
            this.Controls.Add(this.buttonCancel);
            this.Controls.Add(this.labelStatus);
            this.Controls.Add(this.buttonSimulate);
            this.Name = "VacuumWorldForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "VWSim | Vacuum World Simulator";
            ((System.ComponentModel.ISupportInitialize)(this.trackBarSimulationSpeed)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button buttonSimulate;
        private System.Windows.Forms.Label labelStatus;
        private System.Windows.Forms.Button buttonCancel;
        private System.Windows.Forms.Label labelVWSim;
        private System.Windows.Forms.Label labelSubtitle;
        private AgentSimulationPanel agentSimulationPanelRandom;
        private AgentSimulationPanel agentSimulationPanelSFA;
        private AgentSimulationPanel agentSimulationPanelMBRA;
        private System.Windows.Forms.Label labelGridSize;
        private System.Windows.Forms.ComboBox comboBoxGridSizes;
        private System.Windows.Forms.TrackBar trackBarSimulationSpeed;
        private System.Windows.Forms.Label labelSpeedTitle;
        private System.Windows.Forms.Label labelSimulationSpeed;
    }
}

