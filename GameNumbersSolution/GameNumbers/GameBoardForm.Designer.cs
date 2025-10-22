namespace GameNumbers
{
    public partial class GameBoardForm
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
            this.components = new System.ComponentModel.Container();
            this.button_1 = new System.Windows.Forms.Button();
            this.button_2 = new System.Windows.Forms.Button();
            this.button_3 = new System.Windows.Forms.Button();
            this.button_4 = new System.Windows.Forms.Button();
            this.button_5 = new System.Windows.Forms.Button();
            this.button_6 = new System.Windows.Forms.Button();
            this.button_7 = new System.Windows.Forms.Button();
            this.button_8 = new System.Windows.Forms.Button();
            this.button_9 = new System.Windows.Forms.Button();
            this.startButton = new System.Windows.Forms.Button();
            this.finalResultLabel = new System.Windows.Forms.Label();
            this.gameTimer = new System.Windows.Forms.Timer(this.components);
            this.gameTime = new System.Windows.Forms.NumericUpDown();
            this.label1 = new System.Windows.Forms.Label();
            this.timeRemainder = new System.Windows.Forms.Label();
            this.userRadio = new System.Windows.Forms.RadioButton();
            this.dfsRadio = new System.Windows.Forms.RadioButton();
            this.bfsRadio = new System.Windows.Forms.RadioButton();
            this.updateLabelTimer = new System.Windows.Forms.Timer(this.components);
            this.countLabel = new System.Windows.Forms.Label();
            this.astarRadio = new System.Windows.Forms.RadioButton();
            this.button1 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.gameTime)).BeginInit();
            this.SuspendLayout();
            // 
            // button_1
            // 
            this.button_1.AccessibleName = "00";
            this.button_1.BackColor = System.Drawing.Color.Gray;
            this.button_1.Enabled = false;
            this.button_1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button_1.Location = new System.Drawing.Point(21, 23);
            this.button_1.Name = "button_1";
            this.button_1.Size = new System.Drawing.Size(82, 63);
            this.button_1.TabIndex = 0;
            this.button_1.UseVisualStyleBackColor = false;
            this.button_1.Click += new System.EventHandler(this.game_buttons_Click);
            // 
            // button_2
            // 
            this.button_2.AccessibleName = "01";
            this.button_2.BackColor = System.Drawing.Color.Gray;
            this.button_2.Enabled = false;
            this.button_2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button_2.Location = new System.Drawing.Point(109, 23);
            this.button_2.Name = "button_2";
            this.button_2.Size = new System.Drawing.Size(82, 63);
            this.button_2.TabIndex = 0;
            this.button_2.UseVisualStyleBackColor = false;
            this.button_2.Click += new System.EventHandler(this.game_buttons_Click);
            // 
            // button_3
            // 
            this.button_3.AccessibleName = "02";
            this.button_3.BackColor = System.Drawing.Color.Gray;
            this.button_3.Enabled = false;
            this.button_3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button_3.Location = new System.Drawing.Point(197, 23);
            this.button_3.Name = "button_3";
            this.button_3.Size = new System.Drawing.Size(82, 63);
            this.button_3.TabIndex = 0;
            this.button_3.UseVisualStyleBackColor = false;
            this.button_3.Click += new System.EventHandler(this.game_buttons_Click);
            // 
            // button_4
            // 
            this.button_4.AccessibleName = "10";
            this.button_4.BackColor = System.Drawing.Color.Gray;
            this.button_4.Enabled = false;
            this.button_4.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button_4.Location = new System.Drawing.Point(21, 92);
            this.button_4.Name = "button_4";
            this.button_4.Size = new System.Drawing.Size(82, 63);
            this.button_4.TabIndex = 0;
            this.button_4.UseVisualStyleBackColor = false;
            this.button_4.Click += new System.EventHandler(this.game_buttons_Click);
            // 
            // button_5
            // 
            this.button_5.AccessibleName = "11";
            this.button_5.BackColor = System.Drawing.Color.Gray;
            this.button_5.Enabled = false;
            this.button_5.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button_5.Location = new System.Drawing.Point(109, 92);
            this.button_5.Name = "button_5";
            this.button_5.Size = new System.Drawing.Size(82, 63);
            this.button_5.TabIndex = 0;
            this.button_5.UseVisualStyleBackColor = false;
            this.button_5.Click += new System.EventHandler(this.game_buttons_Click);
            // 
            // button_6
            // 
            this.button_6.AccessibleName = "12";
            this.button_6.BackColor = System.Drawing.Color.Gray;
            this.button_6.Enabled = false;
            this.button_6.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button_6.Location = new System.Drawing.Point(197, 92);
            this.button_6.Name = "button_6";
            this.button_6.Size = new System.Drawing.Size(82, 63);
            this.button_6.TabIndex = 0;
            this.button_6.UseVisualStyleBackColor = false;
            this.button_6.Click += new System.EventHandler(this.game_buttons_Click);
            // 
            // button_7
            // 
            this.button_7.AccessibleName = "20";
            this.button_7.BackColor = System.Drawing.Color.Gray;
            this.button_7.Enabled = false;
            this.button_7.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button_7.Location = new System.Drawing.Point(21, 161);
            this.button_7.Name = "button_7";
            this.button_7.Size = new System.Drawing.Size(82, 63);
            this.button_7.TabIndex = 0;
            this.button_7.UseVisualStyleBackColor = false;
            this.button_7.Click += new System.EventHandler(this.game_buttons_Click);
            // 
            // button_8
            // 
            this.button_8.AccessibleName = "21";
            this.button_8.BackColor = System.Drawing.Color.Gray;
            this.button_8.Enabled = false;
            this.button_8.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button_8.Location = new System.Drawing.Point(109, 161);
            this.button_8.Name = "button_8";
            this.button_8.Size = new System.Drawing.Size(82, 63);
            this.button_8.TabIndex = 0;
            this.button_8.UseVisualStyleBackColor = false;
            this.button_8.Click += new System.EventHandler(this.game_buttons_Click);
            // 
            // button_9
            // 
            this.button_9.AccessibleName = "22";
            this.button_9.BackColor = System.Drawing.Color.Gray;
            this.button_9.Enabled = false;
            this.button_9.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button_9.Location = new System.Drawing.Point(197, 161);
            this.button_9.Name = "button_9";
            this.button_9.Size = new System.Drawing.Size(82, 63);
            this.button_9.TabIndex = 0;
            this.button_9.UseVisualStyleBackColor = false;
            this.button_9.Click += new System.EventHandler(this.game_buttons_Click);
            // 
            // startButton
            // 
            this.startButton.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.startButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.startButton.Location = new System.Drawing.Point(22, 344);
            this.startButton.Name = "startButton";
            this.startButton.Size = new System.Drawing.Size(153, 33);
            this.startButton.TabIndex = 0;
            this.startButton.Text = "Start";
            this.startButton.UseVisualStyleBackColor = false;
            this.startButton.Click += new System.EventHandler(this.startButton_Click);
            // 
            // finalResultLabel
            // 
            this.finalResultLabel.Location = new System.Drawing.Point(194, 235);
            this.finalResultLabel.Name = "finalResultLabel";
            this.finalResultLabel.Size = new System.Drawing.Size(85, 76);
            this.finalResultLabel.TabIndex = 3;
            this.finalResultLabel.Text = "label1";
            // 
            // gameTimer
            // 
            this.gameTimer.Interval = 1000;
            this.gameTimer.Tick += new System.EventHandler(this.gameTimer_Tick);
            // 
            // gameTime
            // 
            this.gameTime.Location = new System.Drawing.Point(120, 235);
            this.gameTime.Maximum = new decimal(new int[] {
            500,
            0,
            0,
            0});
            this.gameTime.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.gameTime.Name = "gameTime";
            this.gameTime.Size = new System.Drawing.Size(55, 37);
            this.gameTime.TabIndex = 4;
            this.gameTime.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.gameTime.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(18, 240);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(113, 23);
            this.label1.TabIndex = 3;
            this.label1.Text = "Timer(Min):";
            // 
            // timeRemainder
            // 
            this.timeRemainder.Location = new System.Drawing.Point(19, 380);
            this.timeRemainder.Name = "timeRemainder";
            this.timeRemainder.Size = new System.Drawing.Size(261, 25);
            this.timeRemainder.TabIndex = 3;
            this.timeRemainder.Text = "Remain:";
            // 
            // userRadio
            // 
            this.userRadio.AutoSize = true;
            this.userRadio.Checked = true;
            this.userRadio.Location = new System.Drawing.Point(21, 275);
            this.userRadio.Name = "userRadio";
            this.userRadio.Size = new System.Drawing.Size(67, 27);
            this.userRadio.TabIndex = 5;
            this.userRadio.TabStop = true;
            this.userRadio.Text = "User";
            this.userRadio.UseVisualStyleBackColor = true;
            // 
            // dfsRadio
            // 
            this.dfsRadio.AutoSize = true;
            this.dfsRadio.Location = new System.Drawing.Point(87, 311);
            this.dfsRadio.Name = "dfsRadio";
            this.dfsRadio.Size = new System.Drawing.Size(64, 27);
            this.dfsRadio.TabIndex = 5;
            this.dfsRadio.Text = "DFS";
            this.dfsRadio.UseVisualStyleBackColor = true;
            this.dfsRadio.CheckedChanged += new System.EventHandler(this.dfsRadio_CheckedChanged);
            // 
            // bfsRadio
            // 
            this.bfsRadio.AutoSize = true;
            this.bfsRadio.Location = new System.Drawing.Point(21, 311);
            this.bfsRadio.Name = "bfsRadio";
            this.bfsRadio.Size = new System.Drawing.Size(60, 27);
            this.bfsRadio.TabIndex = 5;
            this.bfsRadio.Text = "BFS";
            this.bfsRadio.UseVisualStyleBackColor = true;
            this.bfsRadio.CheckedChanged += new System.EventHandler(this.bfsRadio_CheckedChanged);
            // 
            // updateLabelTimer
            // 
            this.updateLabelTimer.Interval = 10;
            this.updateLabelTimer.Tick += new System.EventHandler(this.updateLabelTimer_Tick);
            // 
            // countLabel
            // 
            this.countLabel.Location = new System.Drawing.Point(195, 351);
            this.countLabel.Name = "countLabel";
            this.countLabel.Size = new System.Drawing.Size(85, 27);
            this.countLabel.TabIndex = 3;
            this.countLabel.Text = "#:";
            // 
            // astarRadio
            // 
            this.astarRadio.AutoSize = true;
            this.astarRadio.Location = new System.Drawing.Point(87, 275);
            this.astarRadio.Name = "astarRadio";
            this.astarRadio.Size = new System.Drawing.Size(53, 27);
            this.astarRadio.TabIndex = 5;
            this.astarRadio.Text = "A*";
            this.astarRadio.UseVisualStyleBackColor = true;
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.Location = new System.Drawing.Point(21, 412);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(153, 33);
            this.button1.TabIndex = 0;
            this.button1.Text = "About";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // GameBoardForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(11F, 23F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(292, 456);
            this.Controls.Add(this.bfsRadio);
            this.Controls.Add(this.astarRadio);
            this.Controls.Add(this.dfsRadio);
            this.Controls.Add(this.userRadio);
            this.Controls.Add(this.gameTime);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.timeRemainder);
            this.Controls.Add(this.countLabel);
            this.Controls.Add(this.finalResultLabel);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.startButton);
            this.Controls.Add(this.button_9);
            this.Controls.Add(this.button_8);
            this.Controls.Add(this.button_6);
            this.Controls.Add(this.button_5);
            this.Controls.Add(this.button_7);
            this.Controls.Add(this.button_3);
            this.Controls.Add(this.button_4);
            this.Controls.Add(this.button_2);
            this.Controls.Add(this.button_1);
            this.Font = new System.Drawing.Font("Bauhaus 93", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MaximizeBox = false;
            this.Name = "GameBoardForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "GameForm";
            this.Load += new System.EventHandler(this.GameBoardForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.gameTime)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button button_1;
        private System.Windows.Forms.Button button_2;
        private System.Windows.Forms.Button button_3;
        private System.Windows.Forms.Button button_4;
        private System.Windows.Forms.Button button_5;
        private System.Windows.Forms.Button button_6;
        private System.Windows.Forms.Button button_7;
        private System.Windows.Forms.Button button_8;
        private System.Windows.Forms.Button button_9;
        private System.Windows.Forms.Button startButton;
        private System.Windows.Forms.Label finalResultLabel;
        private System.Windows.Forms.Timer gameTimer;
        private System.Windows.Forms.NumericUpDown gameTime;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label timeRemainder;
        private System.Windows.Forms.RadioButton userRadio;
        private System.Windows.Forms.RadioButton dfsRadio;
        private System.Windows.Forms.RadioButton bfsRadio;
        private System.Windows.Forms.Timer updateLabelTimer;
        private System.Windows.Forms.Label countLabel;
        private System.Windows.Forms.RadioButton astarRadio;
        private System.Windows.Forms.Button button1;
    }
}

