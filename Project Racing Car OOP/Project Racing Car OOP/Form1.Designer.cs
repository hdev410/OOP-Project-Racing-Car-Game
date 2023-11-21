using System.Windows.Forms;

namespace Project_Racing_Car_OOP
{
    partial class CarRacing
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CarRacing));
            this.A2 = new System.Windows.Forms.PictureBox();
            this.A1 = new System.Windows.Forms.PictureBox();
            this.A4 = new System.Windows.Forms.PictureBox();
            this.Track4 = new System.Windows.Forms.PictureBox();
            this.Track3 = new System.Windows.Forms.PictureBox();
            this.Track2 = new System.Windows.Forms.PictureBox();
            this.Track1 = new System.Windows.Forms.PictureBox();
            this.A3 = new System.Windows.Forms.PictureBox();
            this.Title = new System.Windows.Forms.Label();
            this.Startbutton = new System.Windows.Forms.Button();
            this.GameEvent = new System.Windows.Forms.Timer(this.components);
            this.Object1 = new System.Windows.Forms.PictureBox();
            this.Object2 = new System.Windows.Forms.PictureBox();
            this.Object3 = new System.Windows.Forms.PictureBox();
            this.ScoreCount = new System.Windows.Forms.Label();
            this.Exitbutton = new System.Windows.Forms.Button();
            this.tableofresult = new System.Windows.Forms.Panel();
            this.ScorePrint = new System.Windows.Forms.Label();
            this.TitlegameOver = new System.Windows.Forms.Label();
            this.Energy = new System.Windows.Forms.Label();
            this.PowerTime = new System.Windows.Forms.Label();
            this.Luckybox = new System.Windows.Forms.PictureBox();
            this.Luckybox2 = new System.Windows.Forms.PictureBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.Resumebutton = new System.Windows.Forms.Button();
            this.ResumeTable = new System.Windows.Forms.Panel();
            this.Continuebutton = new System.Windows.Forms.Button();
            this.Explosion = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.A2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.A1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.A4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Track4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Track3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Track2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Track1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.A3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Object1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Object2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Object3)).BeginInit();
            this.tableofresult.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.Luckybox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Luckybox2)).BeginInit();
            this.panel1.SuspendLayout();
            this.ResumeTable.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.Explosion)).BeginInit();
            this.SuspendLayout();
            // 
            // A2
            // 
            this.A2.Image = ((System.Drawing.Image)(resources.GetObject("A2.Image")));
            this.A2.Location = new System.Drawing.Point(234, 300);
            this.A2.Name = "A2";
            this.A2.Size = new System.Drawing.Size(46, 99);
            this.A2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.A2.TabIndex = 7;
            this.A2.TabStop = false;
            this.A2.Click += new System.EventHandler(this.A2_Click);
            // 
            // A1
            // 
            this.A1.BackgroundImage = global::Project_Racing_Car_OOP.Properties.Resources.car1;
            this.A1.Location = new System.Drawing.Point(134, 300);
            this.A1.Name = "A1";
            this.A1.Size = new System.Drawing.Size(46, 99);
            this.A1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.A1.TabIndex = 6;
            this.A1.TabStop = false;
            this.A1.Click += new System.EventHandler(this.A1_Click);
            // 
            // A4
            // 
            this.A4.Image = ((System.Drawing.Image)(resources.GetObject("A4.Image")));
            this.A4.Location = new System.Drawing.Point(446, 300);
            this.A4.Name = "A4";
            this.A4.Size = new System.Drawing.Size(46, 99);
            this.A4.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.A4.TabIndex = 4;
            this.A4.TabStop = false;
            this.A4.Click += new System.EventHandler(this.A4_Click);
            // 
            // Track4
            // 
            this.Track4.BackColor = System.Drawing.Color.White;
            this.Track4.Location = new System.Drawing.Point(290, -200);
            this.Track4.Name = "Track4";
            this.Track4.Size = new System.Drawing.Size(33, 70);
            this.Track4.TabIndex = 3;
            this.Track4.TabStop = false;
            // 
            // Track3
            // 
            this.Track3.BackColor = System.Drawing.Color.White;
            this.Track3.Location = new System.Drawing.Point(290, -500);
            this.Track3.Name = "Track3";
            this.Track3.Size = new System.Drawing.Size(33, 70);
            this.Track3.TabIndex = 2;
            this.Track3.TabStop = false;
            // 
            // Track2
            // 
            this.Track2.BackColor = System.Drawing.Color.White;
            this.Track2.Location = new System.Drawing.Point(290, -800);
            this.Track2.Name = "Track2";
            this.Track2.Size = new System.Drawing.Size(33, 70);
            this.Track2.TabIndex = 1;
            this.Track2.TabStop = false;
            // 
            // Track1
            // 
            this.Track1.BackColor = System.Drawing.Color.White;
            this.Track1.Location = new System.Drawing.Point(290, -1100);
            this.Track1.Name = "Track1";
            this.Track1.Size = new System.Drawing.Size(33, 70);
            this.Track1.TabIndex = 0;
            this.Track1.TabStop = false;
            // 
            // A3
            // 
            this.A3.Image = ((System.Drawing.Image)(resources.GetObject("A3.Image")));
            this.A3.Location = new System.Drawing.Point(341, 300);
            this.A3.Name = "A3";
            this.A3.Size = new System.Drawing.Size(46, 99);
            this.A3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.A3.TabIndex = 8;
            this.A3.TabStop = false;
            this.A3.Click += new System.EventHandler(this.A3_Click);
            // 
            // Title
            // 
            this.Title.AutoSize = true;
            this.Title.Font = new System.Drawing.Font("Niagara Engraved", 36F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Title.Location = new System.Drawing.Point(216, 153);
            this.Title.Name = "Title";
            this.Title.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.Title.Size = new System.Drawing.Size(404, 103);
            this.Title.TabIndex = 9;
            this.Title.Text = "Choose your car";
            // 
            // Startbutton
            // 
            this.Startbutton.BackColor = System.Drawing.SystemColors.Desktop;
            this.Startbutton.Font = new System.Drawing.Font("Niagara Engraved", 16.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Startbutton.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.Startbutton.Location = new System.Drawing.Point(234, 457);
            this.Startbutton.Name = "Startbutton";
            this.Startbutton.Size = new System.Drawing.Size(166, 92);
            this.Startbutton.TabIndex = 10;
            this.Startbutton.Text = "START\r\n";
            this.Startbutton.UseVisualStyleBackColor = false;
            this.Startbutton.Visible = false;
            this.Startbutton.Click += new System.EventHandler(this.Startbutton_Click);
            // 
            // GameEvent
            // 
            this.GameEvent.Interval = 10;
            this.GameEvent.Tick += new System.EventHandler(this.GameEvent_Tick);
            // 
            // Object1
            // 
            this.Object1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.Object1.BackColor = System.Drawing.Color.IndianRed;
            this.Object1.Location = new System.Drawing.Point(58, -400);
            this.Object1.Name = "Object1";
            this.Object1.Size = new System.Drawing.Size(73, 83);
            this.Object1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.Object1.TabIndex = 11;
            this.Object1.TabStop = false;
            // 
            // Object2
            // 
            this.Object2.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.Object2.BackColor = System.Drawing.Color.IndianRed;
            this.Object2.Location = new System.Drawing.Point(393, -500);
            this.Object2.Name = "Object2";
            this.Object2.Size = new System.Drawing.Size(73, 83);
            this.Object2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.Object2.TabIndex = 12;
            this.Object2.TabStop = false;
            // 
            // Object3
            // 
            this.Object3.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.Object3.BackColor = System.Drawing.Color.LightCoral;
            this.Object3.Location = new System.Drawing.Point(468, -320);
            this.Object3.Name = "Object3";
            this.Object3.Size = new System.Drawing.Size(73, 83);
            this.Object3.TabIndex = 13;
            this.Object3.TabStop = false;
            // 
            // ScoreCount
            // 
            this.ScoreCount.AutoSize = true;
            this.ScoreCount.Enabled = false;
            this.ScoreCount.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ScoreCount.Location = new System.Drawing.Point(423, 9);
            this.ScoreCount.Name = "ScoreCount";
            this.ScoreCount.Size = new System.Drawing.Size(157, 42);
            this.ScoreCount.TabIndex = 14;
            this.ScoreCount.Text = "Score: 0";
            // 
            // Exitbutton
            // 
            this.Exitbutton.BackColor = System.Drawing.Color.Black;
            this.Exitbutton.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Exitbutton.Location = new System.Drawing.Point(291, 231);
            this.Exitbutton.Name = "Exitbutton";
            this.Exitbutton.Size = new System.Drawing.Size(158, 92);
            this.Exitbutton.TabIndex = 16;
            this.Exitbutton.Text = "Exit";
            this.Exitbutton.UseVisualStyleBackColor = false;
            this.Exitbutton.Click += new System.EventHandler(this.Exitbutton_Click);
            // 
            // tableofresult
            // 
            this.tableofresult.BackColor = System.Drawing.SystemColors.Info;
            this.tableofresult.Controls.Add(this.ScorePrint);
            this.tableofresult.Controls.Add(this.TitlegameOver);
            this.tableofresult.Location = new System.Drawing.Point(38, 174);
            this.tableofresult.Name = "tableofresult";
            this.tableofresult.Size = new System.Drawing.Size(555, 318);
            this.tableofresult.TabIndex = 17;
            this.tableofresult.Visible = false;
            // 
            // ScorePrint
            // 
            this.ScorePrint.AutoSize = true;
            this.ScorePrint.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ScorePrint.ForeColor = System.Drawing.Color.Black;
            this.ScorePrint.Location = new System.Drawing.Point(194, 139);
            this.ScorePrint.Name = "ScorePrint";
            this.ScorePrint.Size = new System.Drawing.Size(237, 51);
            this.ScorePrint.TabIndex = 1;
            this.ScorePrint.Text = "Your Score";
            // 
            // TitlegameOver
            // 
            this.TitlegameOver.AutoSize = true;
            this.TitlegameOver.Font = new System.Drawing.Font("Microsoft Sans Serif", 28.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TitlegameOver.ForeColor = System.Drawing.Color.Black;
            this.TitlegameOver.Location = new System.Drawing.Point(194, 38);
            this.TitlegameOver.Name = "TitlegameOver";
            this.TitlegameOver.Size = new System.Drawing.Size(330, 85);
            this.TitlegameOver.TabIndex = 0;
            this.TitlegameOver.Text = "You lose";
            // 
            // Energy
            // 
            this.Energy.AutoSize = true;
            this.Energy.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Energy.Location = new System.Drawing.Point(423, 60);
            this.Energy.Name = "Energy";
            this.Energy.Size = new System.Drawing.Size(193, 42);
            this.Energy.TabIndex = 18;
            this.Energy.Text = "Powertime";
            this.Energy.Visible = false;
            // 
            // PowerTime
            // 
            this.PowerTime.AutoSize = true;
            this.PowerTime.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.PowerTime.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PowerTime.Location = new System.Drawing.Point(423, 111);
            this.PowerTime.Name = "PowerTime";
            this.PowerTime.Size = new System.Drawing.Size(78, 42);
            this.PowerTime.TabIndex = 19;
            this.PowerTime.Text = "fuel";
            this.PowerTime.Visible = false;
            // 
            // Luckybox
            // 
            this.Luckybox.BackColor = System.Drawing.Color.Cyan;
            this.Luckybox.Location = new System.Drawing.Point(465, -200);
            this.Luckybox.Name = "Luckybox";
            this.Luckybox.Size = new System.Drawing.Size(40, 40);
            this.Luckybox.TabIndex = 20;
            this.Luckybox.TabStop = false;
            // 
            // Luckybox2
            // 
            this.Luckybox2.BackColor = System.Drawing.Color.Red;
            this.Luckybox2.Location = new System.Drawing.Point(134, -200);
            this.Luckybox2.Name = "Luckybox2";
            this.Luckybox2.Size = new System.Drawing.Size(40, 40);
            this.Luckybox2.TabIndex = 21;
            this.Luckybox2.TabStop = false;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Black;
            this.panel1.Controls.Add(this.Resumebutton);
            this.panel1.Location = new System.Drawing.Point(5, 9);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(161, 93);
            this.panel1.TabIndex = 22;
            // 
            // Resumebutton
            // 
            this.Resumebutton.BackColor = System.Drawing.SystemColors.Desktop;
            this.Resumebutton.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Resumebutton.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.Resumebutton.Location = new System.Drawing.Point(0, 3);
            this.Resumebutton.Name = "Resumebutton";
            this.Resumebutton.Size = new System.Drawing.Size(143, 53);
            this.Resumebutton.TabIndex = 23;
            this.Resumebutton.Text = "Resume";
            this.Resumebutton.UseVisualStyleBackColor = false;
            this.Resumebutton.Visible = false;
            this.Resumebutton.Click += new System.EventHandler(this.Resumebutton_Click);
            // 
            // ResumeTable
            // 
            this.ResumeTable.BackColor = System.Drawing.SystemColors.Info;
            this.ResumeTable.Controls.Add(this.Continuebutton);
            this.ResumeTable.Controls.Add(this.Exitbutton);
            this.ResumeTable.Location = new System.Drawing.Point(74, 174);
            this.ResumeTable.Name = "ResumeTable";
            this.ResumeTable.Size = new System.Drawing.Size(489, 352);
            this.ResumeTable.TabIndex = 23;
            this.ResumeTable.Visible = false;
            // 
            // Continuebutton
            // 
            this.Continuebutton.BackColor = System.Drawing.SystemColors.ControlText;
            this.Continuebutton.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Continuebutton.Location = new System.Drawing.Point(38, 231);
            this.Continuebutton.Name = "Continuebutton";
            this.Continuebutton.Size = new System.Drawing.Size(155, 92);
            this.Continuebutton.TabIndex = 17;
            this.Continuebutton.Text = "Continue";
            this.Continuebutton.UseVisualStyleBackColor = false;
            this.Continuebutton.Click += new System.EventHandler(this.Continuebutton_Click);
            // 
            // Explosion
            // 
            this.Explosion.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.Explosion.BackColor = System.Drawing.Color.Red;
            this.Explosion.Location = new System.Drawing.Point(283, 60);
            this.Explosion.Name = "Explosion";
            this.Explosion.Size = new System.Drawing.Size(50, 50);
            this.Explosion.TabIndex = 24;
            this.Explosion.TabStop = false;
            this.Explosion.Visible = false;
            // 
            // CarRacing
            // 
            this.BackColor = System.Drawing.SystemColors.InfoText;
            this.ClientSize = new System.Drawing.Size(624, 779);
            this.Controls.Add(this.Explosion);
            this.Controls.Add(this.ResumeTable);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.Luckybox2);
            this.Controls.Add(this.Luckybox);
            this.Controls.Add(this.Object2);
            this.Controls.Add(this.Object1);
            this.Controls.Add(this.PowerTime);
            this.Controls.Add(this.Energy);
            this.Controls.Add(this.tableofresult);
            this.Controls.Add(this.ScoreCount);
            this.Controls.Add(this.Object3);
            this.Controls.Add(this.Startbutton);
            this.Controls.Add(this.Title);
            this.Controls.Add(this.A3);
            this.Controls.Add(this.A2);
            this.Controls.Add(this.A1);
            this.Controls.Add(this.A4);
            this.Controls.Add(this.Track4);
            this.Controls.Add(this.Track3);
            this.Controls.Add(this.Track2);
            this.Controls.Add(this.Track1);
            this.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.KeyPreview = true;
            this.Name = "CarRacing";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.CarRacing_KeyDown);
            this.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.CarRacing_KeyPress);
            this.KeyUp += new System.Windows.Forms.KeyEventHandler(this.CarRacing_KeyUp);
            ((System.ComponentModel.ISupportInitialize)(this.A2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.A1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.A4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Track4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Track3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Track2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Track1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.A3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Object1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Object2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Object3)).EndInit();
            this.tableofresult.ResumeLayout(false);
            this.tableofresult.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.Luckybox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Luckybox2)).EndInit();
            this.panel1.ResumeLayout(false);
            this.ResumeTable.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.Explosion)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.PictureBox pictureBox4;
        private System.Windows.Forms.PictureBox Line1;
        private System.Windows.Forms.PictureBox pictureBox3;
        private System.Windows.Forms.PictureBox pictureBox6;
        private Button buttonStart;
        private PictureBox Track1;
        private PictureBox Track2;
        private PictureBox Track3;
        private PictureBox Track4;
        private PictureBox A4;
        private PictureBox A1;
        private PictureBox A2;
        private PictureBox A3;
        private Label Title;
        private Button Startbutton;
        private Timer GameEvent;
        private PictureBox Object1;
        private PictureBox Object2;
        private PictureBox Object3;
        private Label ScoreCount;
        private Button Exitbutton;
        private Panel tableofresult;
        private Label TitlegameOver;
        private Label ScorePrint;
        private Label Energy;
        private Label PowerTime;
        private PictureBox Luckybox;
        private PictureBox Luckybox2;
        private Panel panel1;
        private Button Resumebutton;
        private Panel ResumeTable;
        private Button Continuebutton;
        private PictureBox Explosion;
    }
}

