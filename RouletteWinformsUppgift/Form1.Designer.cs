namespace RouletteWinformsUppgift
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            RouletteHjul = new PictureBox();
            button1 = new Button();
            pictureBox1 = new PictureBox();
            ekonomiText = new Label();
            label1 = new Label();
            tableLayoutPanel1 = new TableLayoutPanel();
            talButton = new Button();
            färgButton = new Button();
            högtLågtButton = new Button();
            jämntUddaButton = new Button();
            satsaTextBox = new TextBox();
            label2 = new Label();
            talTextBox = new TextBox();
            TalPanel = new Panel();
            LockInTal = new Button();
            label3 = new Label();
            RöttSvartPanel = new Panel();
            greenButton = new Button();
            label4 = new Label();
            blackButton = new Button();
            redButton = new Button();
            JämntUddaPanel = new Panel();
            label5 = new Label();
            uddaButton = new Button();
            jämntButton = new Button();
            HögtLågtPanel = new Panel();
            label6 = new Label();
            button2 = new Button();
            button3 = new Button();
            label7 = new Label();
            VinstSumma = new Label();
            SatsningProcent = new Label();
            LockInButton = new Button();
            ((System.ComponentModel.ISupportInitialize)RouletteHjul).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            tableLayoutPanel1.SuspendLayout();
            TalPanel.SuspendLayout();
            RöttSvartPanel.SuspendLayout();
            JämntUddaPanel.SuspendLayout();
            HögtLågtPanel.SuspendLayout();
            SuspendLayout();
            // 
            // RouletteHjul
            // 
            RouletteHjul.BackColor = Color.Transparent;
            RouletteHjul.Image = Properties.Resources._01__RouletteHjul_0;
            RouletteHjul.Location = new Point(381, 12);
            RouletteHjul.Name = "RouletteHjul";
            RouletteHjul.Size = new Size(452, 348);
            RouletteHjul.SizeMode = PictureBoxSizeMode.StretchImage;
            RouletteHjul.TabIndex = 0;
            RouletteHjul.TabStop = false;
            // 
            // button1
            // 
            button1.BackColor = Color.Transparent;
            button1.Image = (Image)resources.GetObject("button1.Image");
            button1.Location = new Point(477, 366);
            button1.Name = "button1";
            button1.Size = new Size(240, 70);
            button1.TabIndex = 1;
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.Transparent;
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(775, 170);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(21, 39);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 4;
            pictureBox1.TabStop = false;
            // 
            // ekonomiText
            // 
            ekonomiText.AutoSize = true;
            ekonomiText.BackColor = Color.Maroon;
            ekonomiText.Font = new Font("Segoe UI", 9F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            ekonomiText.ForeColor = Color.White;
            ekonomiText.Location = new Point(10, 12);
            ekonomiText.Name = "ekonomiText";
            ekonomiText.Size = new Size(108, 20);
            ekonomiText.TabIndex = 5;
            ekonomiText.Text = "Pengar: 100kr";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Orange;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.Location = new Point(10, 42);
            label1.Name = "label1";
            label1.Size = new Size(114, 20);
            label1.TabIndex = 6;
            label1.Text = "Spelalternativ:";
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.BackColor = Color.Transparent;
            tableLayoutPanel1.ColumnCount = 2;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Controls.Add(talButton, 0, 0);
            tableLayoutPanel1.Controls.Add(färgButton, 1, 0);
            tableLayoutPanel1.Controls.Add(högtLågtButton, 0, 1);
            tableLayoutPanel1.Controls.Add(jämntUddaButton, 1, 1);
            tableLayoutPanel1.Location = new Point(12, 65);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 2;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Size = new Size(250, 125);
            tableLayoutPanel1.TabIndex = 7;
            // 
            // talButton
            // 
            talButton.BackColor = Color.Orange;
            talButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            talButton.Location = new Point(3, 3);
            talButton.Name = "talButton";
            talButton.Size = new Size(119, 56);
            talButton.TabIndex = 0;
            talButton.Text = "Tal";
            talButton.UseVisualStyleBackColor = false;
            talButton.Click += talButton_Click;
            // 
            // färgButton
            // 
            färgButton.BackColor = Color.Orange;
            färgButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            färgButton.Location = new Point(128, 3);
            färgButton.Name = "färgButton";
            färgButton.Size = new Size(119, 56);
            färgButton.TabIndex = 1;
            färgButton.Text = "Rött / Svart";
            färgButton.UseVisualStyleBackColor = false;
            färgButton.Click += färgButton_Click;
            // 
            // högtLågtButton
            // 
            högtLågtButton.BackColor = Color.Orange;
            högtLågtButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            högtLågtButton.Location = new Point(3, 65);
            högtLågtButton.Name = "högtLågtButton";
            högtLågtButton.Size = new Size(119, 57);
            högtLågtButton.TabIndex = 2;
            högtLågtButton.Text = "Högt / Lågt";
            högtLågtButton.UseVisualStyleBackColor = false;
            högtLågtButton.Click += högtLågtButton_Click;
            // 
            // jämntUddaButton
            // 
            jämntUddaButton.BackColor = Color.Orange;
            jämntUddaButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            jämntUddaButton.Location = new Point(128, 65);
            jämntUddaButton.Name = "jämntUddaButton";
            jämntUddaButton.Size = new Size(119, 57);
            jämntUddaButton.TabIndex = 3;
            jämntUddaButton.Text = "Jämnt / Udda";
            jämntUddaButton.UseVisualStyleBackColor = false;
            jämntUddaButton.Click += jämntUddaButton_Click;
            // 
            // satsaTextBox
            // 
            satsaTextBox.Location = new Point(15, 322);
            satsaTextBox.Name = "satsaTextBox";
            satsaTextBox.Size = new Size(172, 27);
            satsaTextBox.TabIndex = 8;
            satsaTextBox.KeyDown += satsaTextBox_KeyDown;
            satsaTextBox.KeyPress += satsaTextBox_KeyPress;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.White;
            label2.Location = new Point(15, 299);
            label2.Name = "label2";
            label2.Size = new Size(52, 20);
            label2.TabIndex = 9;
            label2.Text = "Satsa:";
            // 
            // talTextBox
            // 
            talTextBox.Location = new Point(3, 42);
            talTextBox.Name = "talTextBox";
            talTextBox.Size = new Size(166, 27);
            talTextBox.TabIndex = 10;
            talTextBox.KeyDown += satsaTextBox_KeyDown;
            talTextBox.KeyPress += satsaTextBox_KeyPress;
            // 
            // TalPanel
            // 
            TalPanel.Controls.Add(LockInTal);
            TalPanel.Controls.Add(label3);
            TalPanel.Controls.Add(talTextBox);
            TalPanel.Location = new Point(18, 211);
            TalPanel.Name = "TalPanel";
            TalPanel.Size = new Size(244, 72);
            TalPanel.TabIndex = 11;
            TalPanel.Visible = false;
            // 
            // LockInTal
            // 
            LockInTal.Font = new Font("Segoe UI", 9F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            LockInTal.Location = new Point(166, 40);
            LockInTal.Name = "LockInTal";
            LockInTal.Size = new Size(75, 29);
            LockInTal.TabIndex = 19;
            LockInTal.Text = "Lock in";
            LockInTal.UseVisualStyleBackColor = true;
            LockInTal.Click += LockInTal_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label3.Location = new Point(13, 19);
            label3.Name = "label3";
            label3.Size = new Size(210, 20);
            label3.TabIndex = 12;
            label3.Text = "Skriv ett tal mellan 0 och 36";
            // 
            // RöttSvartPanel
            // 
            RöttSvartPanel.Controls.Add(greenButton);
            RöttSvartPanel.Controls.Add(label4);
            RöttSvartPanel.Controls.Add(blackButton);
            RöttSvartPanel.Controls.Add(redButton);
            RöttSvartPanel.Location = new Point(18, 211);
            RöttSvartPanel.Name = "RöttSvartPanel";
            RöttSvartPanel.Size = new Size(244, 72);
            RöttSvartPanel.TabIndex = 12;
            RöttSvartPanel.Visible = false;
            // 
            // greenButton
            // 
            greenButton.BackColor = Color.LimeGreen;
            greenButton.Location = new Point(101, 40);
            greenButton.Name = "greenButton";
            greenButton.Size = new Size(39, 29);
            greenButton.TabIndex = 3;
            greenButton.Tag = "green";
            greenButton.UseVisualStyleBackColor = false;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label4.Location = new Point(77, 17);
            label4.Name = "label4";
            label4.Size = new Size(92, 20);
            label4.TabIndex = 2;
            label4.Text = "Välj en färg";
            // 
            // blackButton
            // 
            blackButton.BackColor = SystemColors.MenuText;
            blackButton.Location = new Point(146, 40);
            blackButton.Name = "blackButton";
            blackButton.Size = new Size(95, 29);
            blackButton.TabIndex = 1;
            blackButton.Tag = "black";
            blackButton.UseVisualStyleBackColor = false;
            blackButton.Click += ChooseColor;
            // 
            // redButton
            // 
            redButton.BackColor = Color.Red;
            redButton.Location = new Point(3, 40);
            redButton.Name = "redButton";
            redButton.Size = new Size(92, 29);
            redButton.TabIndex = 0;
            redButton.Tag = "red";
            redButton.UseVisualStyleBackColor = false;
            redButton.Click += ChooseColor;
            // 
            // JämntUddaPanel
            // 
            JämntUddaPanel.Controls.Add(label5);
            JämntUddaPanel.Controls.Add(uddaButton);
            JämntUddaPanel.Controls.Add(jämntButton);
            JämntUddaPanel.Location = new Point(18, 211);
            JämntUddaPanel.Name = "JämntUddaPanel";
            JämntUddaPanel.Size = new Size(244, 72);
            JämntUddaPanel.TabIndex = 13;
            JämntUddaPanel.Visible = false;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 9F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label5.Location = new Point(42, 17);
            label5.Name = "label5";
            label5.Size = new Size(174, 20);
            label5.TabIndex = 2;
            label5.Text = "Välj ett av alternativen";
            // 
            // uddaButton
            // 
            uddaButton.BackColor = SystemColors.ControlLight;
            uddaButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            uddaButton.Location = new Point(122, 40);
            uddaButton.Name = "uddaButton";
            uddaButton.Size = new Size(119, 29);
            uddaButton.TabIndex = 1;
            uddaButton.Tag = "udda";
            uddaButton.Text = "Udda";
            uddaButton.UseVisualStyleBackColor = false;
            uddaButton.Click += ChooseJämntUdda;
            // 
            // jämntButton
            // 
            jämntButton.BackColor = SystemColors.ControlLight;
            jämntButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            jämntButton.Location = new Point(3, 40);
            jämntButton.Name = "jämntButton";
            jämntButton.Size = new Size(113, 29);
            jämntButton.TabIndex = 0;
            jämntButton.Tag = "jämnt";
            jämntButton.Text = "Jämnt";
            jämntButton.UseVisualStyleBackColor = false;
            jämntButton.Click += ChooseJämntUdda;
            // 
            // HögtLågtPanel
            // 
            HögtLågtPanel.BackColor = Color.Transparent;
            HögtLågtPanel.Controls.Add(label6);
            HögtLågtPanel.Controls.Add(button2);
            HögtLågtPanel.Controls.Add(button3);
            HögtLågtPanel.Location = new Point(18, 211);
            HögtLågtPanel.Name = "HögtLågtPanel";
            HögtLågtPanel.Size = new Size(244, 72);
            HögtLågtPanel.TabIndex = 14;
            HögtLågtPanel.Visible = false;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 9F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.White;
            label6.Location = new Point(42, 17);
            label6.Name = "label6";
            label6.Size = new Size(174, 20);
            label6.TabIndex = 2;
            label6.Text = "Välj ett av alternativen";
            // 
            // button2
            // 
            button2.BackColor = SystemColors.ControlLight;
            button2.Font = new Font("Segoe UI", 9F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            button2.Location = new Point(122, 40);
            button2.Name = "button2";
            button2.Size = new Size(119, 29);
            button2.TabIndex = 1;
            button2.Tag = "lågt";
            button2.Text = "Lågt";
            button2.UseVisualStyleBackColor = false;
            button2.Click += ChooseHögtLågt;
            // 
            // button3
            // 
            button3.BackColor = SystemColors.ControlLight;
            button3.Font = new Font("Segoe UI", 9F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            button3.Location = new Point(3, 40);
            button3.Name = "button3";
            button3.Size = new Size(113, 29);
            button3.TabIndex = 0;
            button3.Tag = "högt";
            button3.Text = "Högt";
            button3.UseVisualStyleBackColor = false;
            button3.Click += ChooseHögtLågt;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.BackColor = Color.Transparent;
            label7.Font = new Font("Segoe UI", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label7.ForeColor = Color.White;
            label7.Location = new Point(18, 356);
            label7.Name = "label7";
            label7.Size = new Size(65, 28);
            label7.TabIndex = 15;
            label7.Text = "Vinst:";
            // 
            // VinstSumma
            // 
            VinstSumma.AutoSize = true;
            VinstSumma.BackColor = Color.Transparent;
            VinstSumma.Font = new Font("Segoe UI", 9F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            VinstSumma.ForeColor = Color.White;
            VinstSumma.Location = new Point(21, 391);
            VinstSumma.Name = "VinstSumma";
            VinstSumma.Size = new Size(63, 20);
            VinstSumma.TabIndex = 16;
            VinstSumma.Text = "Summa";
            // 
            // SatsningProcent
            // 
            SatsningProcent.AutoSize = true;
            SatsningProcent.BackColor = Color.Transparent;
            SatsningProcent.Font = new Font("Segoe UI", 9F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            SatsningProcent.ForeColor = Color.White;
            SatsningProcent.Location = new Point(21, 416);
            SatsningProcent.Name = "SatsningProcent";
            SatsningProcent.Size = new Size(158, 20);
            SatsningProcent.TabIndex = 17;
            SatsningProcent.Text = "Multiplier x Satsning";
            // 
            // LockInButton
            // 
            LockInButton.BackColor = Color.ForestGreen;
            LockInButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            LockInButton.ForeColor = Color.White;
            LockInButton.Location = new Point(183, 321);
            LockInButton.Name = "LockInButton";
            LockInButton.Size = new Size(94, 29);
            LockInButton.TabIndex = 18;
            LockInButton.Text = "Lock in";
            LockInButton.UseVisualStyleBackColor = false;
            LockInButton.Click += LockInButton_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(800, 450);
            Controls.Add(LockInButton);
            Controls.Add(SatsningProcent);
            Controls.Add(VinstSumma);
            Controls.Add(HögtLågtPanel);
            Controls.Add(label7);
            Controls.Add(JämntUddaPanel);
            Controls.Add(RöttSvartPanel);
            Controls.Add(TalPanel);
            Controls.Add(label2);
            Controls.Add(satsaTextBox);
            Controls.Add(tableLayoutPanel1);
            Controls.Add(label1);
            Controls.Add(ekonomiText);
            Controls.Add(pictureBox1);
            Controls.Add(button1);
            Controls.Add(RouletteHjul);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)RouletteHjul).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            tableLayoutPanel1.ResumeLayout(false);
            TalPanel.ResumeLayout(false);
            TalPanel.PerformLayout();
            RöttSvartPanel.ResumeLayout(false);
            RöttSvartPanel.PerformLayout();
            JämntUddaPanel.ResumeLayout(false);
            JämntUddaPanel.PerformLayout();
            HögtLågtPanel.ResumeLayout(false);
            HögtLågtPanel.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox RouletteHjul;
        private Button button1;
        private PictureBox pictureBox1;
        private Label ekonomiText;
        private Label label1;
        private TableLayoutPanel tableLayoutPanel1;
        private Button talButton;
        private Button färgButton;
        private Button högtLågtButton;
        private Button jämntUddaButton;
        private TextBox satsaTextBox;
        private Label label2;
        private TextBox talTextBox;
        private Panel TalPanel;
        private Label label3;
        private Panel RöttSvartPanel;
        private Label label4;
        private Button blackButton;
        private Button redButton;
        private Panel JämntUddaPanel;
        private Label label5;
        private Button uddaButton;
        private Button jämntButton;
        private Panel HögtLågtPanel;
        private Label label6;
        private Button button2;
        private Button button3;
        private Label label7;
        private Label VinstSumma;
        private Label SatsningProcent;
        private Button LockInButton;
        private Button LockInTal;
        private Button greenButton;
    }
}
