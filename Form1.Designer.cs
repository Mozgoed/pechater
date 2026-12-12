namespace pechater
{
    partial class Form1
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.txtText = new System.Windows.Forms.TextBox();
            this.btnStart = new System.Windows.Forms.Button();
            this.btnCleanHTML = new System.Windows.Forms.Button();
            this.numTimeDelay = new System.Windows.Forms.NumericUpDown();
            this.lblTimeDelay = new System.Windows.Forms.Label();
            this.btnClearText = new System.Windows.Forms.Button();
            this.lblTypeDelay = new System.Windows.Forms.Label();
            this.numSpeed = new System.Windows.Forms.NumericUpDown();
            this.lblSpeed = new System.Windows.Forms.Label();
            this.numTypeDelay = new System.Windows.Forms.NumericUpDown();
            this.radSpeed = new System.Windows.Forms.RadioButton();
            this.radTypeDelay = new System.Windows.Forms.RadioButton();
            this.btnBackspace = new System.Windows.Forms.Button();
            this.chbOnTop = new System.Windows.Forms.CheckBox();
            this.btnRu2En = new System.Windows.Forms.Button();
            this.lblSlowDelay = new System.Windows.Forms.Label();
            this.numSlowDelay = new System.Windows.Forms.NumericUpDown();
            this.lblSlowLettersCount = new System.Windows.Forms.Label();
            this.numSlowLettersCount = new System.Windows.Forms.NumericUpDown();
            this.btnToBase64 = new System.Windows.Forms.Button();
            this.btnFromBase64 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.numTimeDelay)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSpeed)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numTypeDelay)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSlowDelay)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSlowLettersCount)).BeginInit();
            this.SuspendLayout();
            // 
            // txtText
            // 
            this.txtText.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtText.Location = new System.Drawing.Point(13, 13);
            this.txtText.Multiline = true;
            this.txtText.Name = "txtText";
            this.txtText.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtText.Size = new System.Drawing.Size(190, 288);
            this.txtText.TabIndex = 0;
            // 
            // btnStart
            // 
            this.btnStart.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnStart.Location = new System.Drawing.Point(209, 273);
            this.btnStart.Name = "btnStart";
            this.btnStart.Size = new System.Drawing.Size(157, 28);
            this.btnStart.TabIndex = 1;
            this.btnStart.Text = "Старт";
            this.btnStart.UseVisualStyleBackColor = true;
            this.btnStart.Click += new System.EventHandler(this.btnStart_Click);
            // 
            // btnCleanHTML
            // 
            this.btnCleanHTML.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCleanHTML.Location = new System.Drawing.Point(209, 42);
            this.btnCleanHTML.Name = "btnCleanHTML";
            this.btnCleanHTML.Size = new System.Drawing.Size(91, 23);
            this.btnCleanHTML.TabIndex = 2;
            this.btnCleanHTML.Text = "Убрать HTML";
            this.btnCleanHTML.UseVisualStyleBackColor = true;
            this.btnCleanHTML.Click += new System.EventHandler(this.btnCleanHTML_Click);
            // 
            // numTimeDelay
            // 
            this.numTimeDelay.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.numTimeDelay.Location = new System.Drawing.Point(284, 69);
            this.numTimeDelay.Maximum = new decimal(new int[] {
            2147483,
            0,
            0,
            0});
            this.numTimeDelay.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            -2147483648});
            this.numTimeDelay.Name = "numTimeDelay";
            this.numTimeDelay.Size = new System.Drawing.Size(79, 22);
            this.numTimeDelay.TabIndex = 3;
            this.numTimeDelay.Value = new decimal(new int[] {
            3,
            0,
            0,
            0});
            this.numTimeDelay.ValueChanged += new System.EventHandler(this.numTimeDelay_ValueChanged);
            // 
            // lblTimeDelay
            // 
            this.lblTimeDelay.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTimeDelay.AutoSize = true;
            this.lblTimeDelay.Location = new System.Drawing.Point(206, 71);
            this.lblTimeDelay.Name = "lblTimeDelay";
            this.lblTimeDelay.Size = new System.Drawing.Size(73, 13);
            this.lblTimeDelay.TabIndex = 4;
            this.lblTimeDelay.Text = "Ждать в сек.";
            // 
            // btnClearText
            // 
            this.btnClearText.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClearText.Location = new System.Drawing.Point(209, 13);
            this.btnClearText.Name = "btnClearText";
            this.btnClearText.Size = new System.Drawing.Size(73, 23);
            this.btnClearText.TabIndex = 5;
            this.btnClearText.Text = "Очистить";
            this.btnClearText.UseVisualStyleBackColor = true;
            this.btnClearText.Click += new System.EventHandler(this.btnClearText_Click);
            // 
            // lblTypeDelay
            // 
            this.lblTypeDelay.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTypeDelay.AutoSize = true;
            this.lblTypeDelay.Location = new System.Drawing.Point(225, 224);
            this.lblTypeDelay.Name = "lblTypeDelay";
            this.lblTypeDelay.Size = new System.Drawing.Size(66, 13);
            this.lblTypeDelay.TabIndex = 7;
            this.lblTypeDelay.Text = "Ждать в мс";
            // 
            // numSpeed
            // 
            this.numSpeed.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.numSpeed.Location = new System.Drawing.Point(306, 171);
            this.numSpeed.Maximum = new decimal(new int[] {
            2147483,
            0,
            0,
            0});
            this.numSpeed.Name = "numSpeed";
            this.numSpeed.Size = new System.Drawing.Size(60, 22);
            this.numSpeed.TabIndex = 6;
            this.numSpeed.Value = new decimal(new int[] {
            860,
            0,
            0,
            0});
            this.numSpeed.ValueChanged += new System.EventHandler(this.numSpeed_ValueChanged);
            // 
            // lblSpeed
            // 
            this.lblSpeed.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblSpeed.AutoSize = true;
            this.lblSpeed.Location = new System.Drawing.Point(209, 173);
            this.lblSpeed.Name = "lblSpeed";
            this.lblSpeed.Size = new System.Drawing.Size(91, 13);
            this.lblSpeed.TabIndex = 9;
            this.lblSpeed.Text = "Скорость смв/м";
            // 
            // numTypeDelay
            // 
            this.numTypeDelay.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.numTypeDelay.Location = new System.Drawing.Point(306, 222);
            this.numTypeDelay.Maximum = new decimal(new int[] {
            2147483,
            0,
            0,
            0});
            this.numTypeDelay.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            -2147483648});
            this.numTypeDelay.Name = "numTypeDelay";
            this.numTypeDelay.Size = new System.Drawing.Size(60, 22);
            this.numTypeDelay.TabIndex = 8;
            this.numTypeDelay.Value = new decimal(new int[] {
            70,
            0,
            0,
            0});
            this.numTypeDelay.ValueChanged += new System.EventHandler(this.numTypeDelay_ValueChanged);
            // 
            // radSpeed
            // 
            this.radSpeed.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.radSpeed.AutoSize = true;
            this.radSpeed.Checked = true;
            this.radSpeed.Location = new System.Drawing.Point(209, 148);
            this.radSpeed.Name = "radSpeed";
            this.radSpeed.Size = new System.Drawing.Size(157, 17);
            this.radSpeed.TabIndex = 10;
            this.radSpeed.TabStop = true;
            this.radSpeed.Text = "Скорость через смв/мин";
            this.radSpeed.UseVisualStyleBackColor = true;
            // 
            // radTypeDelay
            // 
            this.radTypeDelay.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.radTypeDelay.AutoSize = true;
            this.radTypeDelay.Location = new System.Drawing.Point(209, 199);
            this.radTypeDelay.Name = "radTypeDelay";
            this.radTypeDelay.Size = new System.Drawing.Size(162, 17);
            this.radTypeDelay.TabIndex = 11;
            this.radTypeDelay.Text = "Скорость через задержку";
            this.radTypeDelay.UseVisualStyleBackColor = true;
            // 
            // btnBackspace
            // 
            this.btnBackspace.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnBackspace.Location = new System.Drawing.Point(287, 13);
            this.btnBackspace.Name = "btnBackspace";
            this.btnBackspace.Size = new System.Drawing.Size(79, 23);
            this.btnBackspace.TabIndex = 12;
            this.btnBackspace.Text = "Backspace";
            this.btnBackspace.UseVisualStyleBackColor = true;
            this.btnBackspace.Click += new System.EventHandler(this.btnBackspace_Click);
            // 
            // chbOnTop
            // 
            this.chbOnTop.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.chbOnTop.AutoSize = true;
            this.chbOnTop.Location = new System.Drawing.Point(209, 250);
            this.chbOnTop.Name = "chbOnTop";
            this.chbOnTop.Size = new System.Drawing.Size(171, 17);
            this.chbOnTop.TabIndex = 13;
            this.chbOnTop.Text = "Показать поверх всех окон";
            this.chbOnTop.UseVisualStyleBackColor = true;
            this.chbOnTop.CheckedChanged += new System.EventHandler(this.chbOnTop_CheckedChanged);
            // 
            // btnRu2En
            // 
            this.btnRu2En.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnRu2En.Location = new System.Drawing.Point(306, 42);
            this.btnRu2En.Name = "btnRu2En";
            this.btnRu2En.Size = new System.Drawing.Size(60, 23);
            this.btnRu2En.TabIndex = 14;
            this.btnRu2En.Text = "ru->en";
            this.btnRu2En.UseVisualStyleBackColor = true;
            this.btnRu2En.Click += new System.EventHandler(this.btnRu2En_Click);
            // 
            // lblSlowDelay
            // 
            this.lblSlowDelay.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblSlowDelay.AutoSize = true;
            this.lblSlowDelay.Location = new System.Drawing.Point(209, 127);
            this.lblSlowDelay.Name = "lblSlowDelay";
            this.lblSlowDelay.Size = new System.Drawing.Size(95, 13);
            this.lblSlowDelay.TabIndex = 16;
            this.lblSlowDelay.Text = "С задержкой, мс";
            // 
            // numSlowDelay
            // 
            this.numSlowDelay.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.numSlowDelay.Location = new System.Drawing.Point(311, 125);
            this.numSlowDelay.Maximum = new decimal(new int[] {
            2147483,
            0,
            0,
            0});
            this.numSlowDelay.Name = "numSlowDelay";
            this.numSlowDelay.Size = new System.Drawing.Size(55, 22);
            this.numSlowDelay.TabIndex = 15;
            this.numSlowDelay.Value = new decimal(new int[] {
            200,
            0,
            0,
            0});
            // 
            // lblSlowLettersCount
            // 
            this.lblSlowLettersCount.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblSlowLettersCount.AutoSize = true;
            this.lblSlowLettersCount.Location = new System.Drawing.Point(209, 99);
            this.lblSlowLettersCount.Name = "lblSlowLettersCount";
            this.lblSlowLettersCount.Size = new System.Drawing.Size(113, 13);
            this.lblSlowLettersCount.TabIndex = 18;
            this.lblSlowLettersCount.Text = "Притормозить букв";
            // 
            // numSlowLettersCount
            // 
            this.numSlowLettersCount.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.numSlowLettersCount.Location = new System.Drawing.Point(328, 97);
            this.numSlowLettersCount.Maximum = new decimal(new int[] {
            255,
            0,
            0,
            0});
            this.numSlowLettersCount.Name = "numSlowLettersCount";
            this.numSlowLettersCount.Size = new System.Drawing.Size(38, 22);
            this.numSlowLettersCount.TabIndex = 17;
            this.numSlowLettersCount.Value = new decimal(new int[] {
            7,
            0,
            0,
            0});
            this.numSlowLettersCount.ValueChanged += new System.EventHandler(this.numSlowLettersCount_ValueChanged);
            // 
            // btnToBase64
            // 
            this.btnToBase64.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnToBase64.Location = new System.Drawing.Point(209, 307);
            this.btnToBase64.Name = "btnToBase64";
            this.btnToBase64.Size = new System.Drawing.Size(73, 23);
            this.btnToBase64.TabIndex = 19;
            this.btnToBase64.Text = "→ Base64";
            this.btnToBase64.UseVisualStyleBackColor = true;
            this.btnToBase64.Click += new System.EventHandler(this.btnToBase64_Click);
            // 
            // btnFromBase64
            // 
            this.btnFromBase64.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnFromBase64.Location = new System.Drawing.Point(287, 307);
            this.btnFromBase64.Name = "btnFromBase64";
            this.btnFromBase64.Size = new System.Drawing.Size(79, 23);
            this.btnFromBase64.TabIndex = 20;
            this.btnFromBase64.Text = "← Base64";
            this.btnFromBase64.UseVisualStyleBackColor = true;
            this.btnFromBase64.Click += new System.EventHandler(this.btnFromBase64_Click);
            // 
            // btnToBtoa
            // 
            this.btnToBtoa.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnToBtoa.Location = new System.Drawing.Point(209, 336);
            this.btnToBtoa.Name = "btnToBtoa";
            this.btnToBtoa.Size = new System.Drawing.Size(73, 23);
            this.btnToBtoa.TabIndex = 21;
            this.btnToBtoa.Text = "→ btoa (JS)";
            this.btnToBtoa.UseVisualStyleBackColor = true;
            this.btnToBtoa.Click += new System.EventHandler(this.btnToBtoa_Click);
            // 
            // btnFromBtoa
            // 
            this.btnFromBtoa.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnFromBtoa.Location = new System.Drawing.Point(287, 336);
            this.btnFromBtoa.Name = "btnFromBtoa";
            this.btnFromBtoa.Size = new System.Drawing.Size(79, 23);
            this.btnFromBtoa.TabIndex = 22;
            this.btnFromBtoa.Text = "← atob (JS)";
            this.btnFromBtoa.UseVisualStyleBackColor = true;
            this.btnFromBtoa.Click += new System.EventHandler(this.btnFromBtoa_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(378, 342);
            this.Controls.Add(this.btnFromBtoa);
            this.Controls.Add(this.btnToBtoa);
            this.Controls.Add(this.btnFromBase64);
            this.Controls.Add(this.btnToBase64);
            this.Controls.Add(this.lblSlowLettersCount);
            this.Controls.Add(this.numSlowLettersCount);
            this.Controls.Add(this.lblSlowDelay);
            this.Controls.Add(this.numSlowDelay);
            this.Controls.Add(this.btnRu2En);
            this.Controls.Add(this.chbOnTop);
            this.Controls.Add(this.btnBackspace);
            this.Controls.Add(this.radTypeDelay);
            this.Controls.Add(this.radSpeed);
            this.Controls.Add(this.lblSpeed);
            this.Controls.Add(this.numTypeDelay);
            this.Controls.Add(this.lblTypeDelay);
            this.Controls.Add(this.numSpeed);
            this.Controls.Add(this.btnClearText);
            this.Controls.Add(this.lblTimeDelay);
            this.Controls.Add(this.numTimeDelay);
            this.Controls.Add(this.btnCleanHTML);
            this.Controls.Add(this.btnStart);
            this.Controls.Add(this.txtText);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MinimumSize = new System.Drawing.Size(394, 380);
            this.Name = "Form1";
            this.Text = "Печатер .Net by Mozgoed";
            ((System.ComponentModel.ISupportInitialize)(this.numTimeDelay)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSpeed)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numTypeDelay)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSlowDelay)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSlowLettersCount)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtText;
        private System.Windows.Forms.Button btnCleanHTML;
        private System.Windows.Forms.NumericUpDown numTimeDelay;
        private System.Windows.Forms.Label lblTimeDelay;
        private System.Windows.Forms.Button btnClearText;
        private System.Windows.Forms.Label lblTypeDelay;
        private System.Windows.Forms.NumericUpDown numSpeed;
        private System.Windows.Forms.Label lblSpeed;
        private System.Windows.Forms.NumericUpDown numTypeDelay;
        private System.Windows.Forms.RadioButton radSpeed;
        private System.Windows.Forms.RadioButton radTypeDelay;
        private System.Windows.Forms.Button btnBackspace;
        private System.Windows.Forms.Button btnStart;
        private System.Windows.Forms.CheckBox chbOnTop;
        private System.Windows.Forms.Button btnRu2En;
        private System.Windows.Forms.Label lblSlowDelay;
        private System.Windows.Forms.NumericUpDown numSlowDelay;
        private System.Windows.Forms.Label lblSlowLettersCount;
        private System.Windows.Forms.NumericUpDown numSlowLettersCount;
        private System.Windows.Forms.Button btnToBase64;
        private System.Windows.Forms.Button btnFromBase64;
        private System.Windows.Forms.Button btnToBtoa;
        private System.Windows.Forms.Button btnFromBtoa;
    }
}




