namespace WindowsFormsApp2
{
    partial class ProductionCalculationForm
    {
        internal System.ComponentModel.IContainer components = null;
        internal System.Windows.Forms.Panel panelMain;
        internal System.Windows.Forms.Button btnBack;
        internal System.Windows.Forms.Label lblTitle;
        internal System.Windows.Forms.Panel panelInput;
        internal System.Windows.Forms.Label lblProductType;
        internal System.Windows.Forms.ComboBox cmbProductType;
        internal System.Windows.Forms.Label lblMaterialType;
        internal System.Windows.Forms.ComboBox cmbMaterialType;
        internal System.Windows.Forms.Label lblRawMaterialAmount;
        internal System.Windows.Forms.TextBox txtRawMaterialAmount;
        internal System.Windows.Forms.Label lblLength;
        internal System.Windows.Forms.TextBox txtLength;
        internal System.Windows.Forms.Label lblWidth;
        internal System.Windows.Forms.TextBox txtWidth;
        internal System.Windows.Forms.Button btnCalculate;
        internal System.Windows.Forms.Button btnClear;
        internal System.Windows.Forms.Label lblResult;
        internal System.Windows.Forms.Label lblResultDetails;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ProductionCalculationForm));
            this.panelMain = new System.Windows.Forms.Panel();
            this.lblResultDetails = new System.Windows.Forms.Label();
            this.lblResult = new System.Windows.Forms.Label();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnCalculate = new System.Windows.Forms.Button();
            this.panelInput = new System.Windows.Forms.Panel();
            this.txtWidth = new System.Windows.Forms.TextBox();
            this.lblWidth = new System.Windows.Forms.Label();
            this.txtLength = new System.Windows.Forms.TextBox();
            this.lblLength = new System.Windows.Forms.Label();
            this.txtRawMaterialAmount = new System.Windows.Forms.TextBox();
            this.lblRawMaterialAmount = new System.Windows.Forms.Label();
            this.cmbMaterialType = new System.Windows.Forms.ComboBox();
            this.lblMaterialType = new System.Windows.Forms.Label();
            this.cmbProductType = new System.Windows.Forms.ComboBox();
            this.lblProductType = new System.Windows.Forms.Label();
            this.btnBack = new System.Windows.Forms.Button();
            this.lblTitle = new System.Windows.Forms.Label();
            this.panelMain.SuspendLayout();
            this.panelInput.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelMain
            // 
            this.panelMain.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(171)))), ((int)(((byte)(207)))), ((int)(((byte)(206)))));
            this.panelMain.Controls.Add(this.lblResultDetails);
            this.panelMain.Controls.Add(this.lblResult);
            this.panelMain.Controls.Add(this.btnClear);
            this.panelMain.Controls.Add(this.btnCalculate);
            this.panelMain.Controls.Add(this.panelInput);
            this.panelMain.Controls.Add(this.btnBack);
            this.panelMain.Controls.Add(this.lblTitle);
            this.panelMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelMain.Location = new System.Drawing.Point(0, 0);
            this.panelMain.Name = "panelMain";
            this.panelMain.Size = new System.Drawing.Size(1133, 600);
            this.panelMain.TabIndex = 0;
            // 
            // lblResultDetails
            // 
            this.lblResultDetails.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(245)))), ((int)(((byte)(250)))));
            this.lblResultDetails.Font = new System.Drawing.Font("Comic Sans MS", 9F);
            this.lblResultDetails.Location = new System.Drawing.Point(777, 161);
            this.lblResultDetails.Name = "lblResultDetails";
            this.lblResultDetails.Size = new System.Drawing.Size(300, 220);
            this.lblResultDetails.TabIndex = 9;
            // 
            // lblResult
            // 
            this.lblResult.AutoSize = true;
            this.lblResult.Font = new System.Drawing.Font("Comic Sans MS", 14F, System.Drawing.FontStyle.Bold);
            this.lblResult.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(84)))), ((int)(((byte)(111)))), ((int)(((byte)(148)))));
            this.lblResult.Location = new System.Drawing.Point(785, 100);
            this.lblResult.Name = "lblResult";
            this.lblResult.Size = new System.Drawing.Size(128, 35);
            this.lblResult.TabIndex = 8;
            this.lblResult.Text = "Результат";
            // 
            // btnClear
            // 
            this.btnClear.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(84)))), ((int)(((byte)(111)))), ((int)(((byte)(148)))));
            this.btnClear.FlatAppearance.BorderSize = 0;
            this.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClear.Font = new System.Drawing.Font("Comic Sans MS", 10F);
            this.btnClear.ForeColor = System.Drawing.Color.White;
            this.btnClear.Location = new System.Drawing.Point(257, 500);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(150, 35);
            this.btnClear.TabIndex = 7;
            this.btnClear.Text = "Очистить";
            this.btnClear.UseVisualStyleBackColor = false;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // btnCalculate
            // 
            this.btnCalculate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(84)))), ((int)(((byte)(111)))), ((int)(((byte)(148)))));
            this.btnCalculate.FlatAppearance.BorderSize = 0;
            this.btnCalculate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCalculate.Font = new System.Drawing.Font("Comic Sans MS", 10F);
            this.btnCalculate.ForeColor = System.Drawing.Color.White;
            this.btnCalculate.Location = new System.Drawing.Point(50, 500);
            this.btnCalculate.Name = "btnCalculate";
            this.btnCalculate.Size = new System.Drawing.Size(150, 35);
            this.btnCalculate.TabIndex = 6;
            this.btnCalculate.Text = "Рассчитать";
            this.btnCalculate.UseVisualStyleBackColor = false;
            this.btnCalculate.Click += new System.EventHandler(this.btnCalculate_Click);
            // 
            // panelInput
            // 
            this.panelInput.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(245)))), ((int)(((byte)(250)))));
            this.panelInput.Controls.Add(this.txtWidth);
            this.panelInput.Controls.Add(this.lblWidth);
            this.panelInput.Controls.Add(this.txtLength);
            this.panelInput.Controls.Add(this.lblLength);
            this.panelInput.Controls.Add(this.txtRawMaterialAmount);
            this.panelInput.Controls.Add(this.lblRawMaterialAmount);
            this.panelInput.Controls.Add(this.cmbMaterialType);
            this.panelInput.Controls.Add(this.lblMaterialType);
            this.panelInput.Controls.Add(this.cmbProductType);
            this.panelInput.Controls.Add(this.lblProductType);
            this.panelInput.Location = new System.Drawing.Point(50, 100);
            this.panelInput.Name = "panelInput";
            this.panelInput.Size = new System.Drawing.Size(700, 350);
            this.panelInput.TabIndex = 5;
            // 
            // txtWidth
            // 
            this.txtWidth.BackColor = System.Drawing.Color.White;
            this.txtWidth.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtWidth.Font = new System.Drawing.Font("Comic Sans MS", 10F);
            this.txtWidth.Location = new System.Drawing.Point(200, 250);
            this.txtWidth.Name = "txtWidth";
            this.txtWidth.Size = new System.Drawing.Size(200, 31);
            this.txtWidth.TabIndex = 5;
            this.txtWidth.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtWidth_KeyPress);
            // 
            // lblWidth
            // 
            this.lblWidth.AutoSize = true;
            this.lblWidth.Font = new System.Drawing.Font("Comic Sans MS", 10F);
            this.lblWidth.Location = new System.Drawing.Point(50, 253);
            this.lblWidth.Name = "lblWidth";
            this.lblWidth.Size = new System.Drawing.Size(109, 24);
            this.lblWidth.TabIndex = 10;
            this.lblWidth.Text = "Ширина (м):";
            // 
            // txtLength
            // 
            this.txtLength.BackColor = System.Drawing.Color.White;
            this.txtLength.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtLength.Font = new System.Drawing.Font("Comic Sans MS", 10F);
            this.txtLength.Location = new System.Drawing.Point(200, 200);
            this.txtLength.Name = "txtLength";
            this.txtLength.Size = new System.Drawing.Size(200, 31);
            this.txtLength.TabIndex = 4;
            this.txtLength.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtLength_KeyPress);
            // 
            // lblLength
            // 
            this.lblLength.AutoSize = true;
            this.lblLength.Font = new System.Drawing.Font("Comic Sans MS", 10F);
            this.lblLength.Location = new System.Drawing.Point(50, 203);
            this.lblLength.Name = "lblLength";
            this.lblLength.Size = new System.Drawing.Size(98, 24);
            this.lblLength.TabIndex = 8;
            this.lblLength.Text = "Длина (м):";
            // 
            // txtRawMaterialAmount
            // 
            this.txtRawMaterialAmount.BackColor = System.Drawing.Color.White;
            this.txtRawMaterialAmount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtRawMaterialAmount.Font = new System.Drawing.Font("Comic Sans MS", 10F);
            this.txtRawMaterialAmount.Location = new System.Drawing.Point(200, 151);
            this.txtRawMaterialAmount.Name = "txtRawMaterialAmount";
            this.txtRawMaterialAmount.Size = new System.Drawing.Size(200, 31);
            this.txtRawMaterialAmount.TabIndex = 3;
            this.txtRawMaterialAmount.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtRawMaterialAmount_KeyPress);
            // 
            // lblRawMaterialAmount
            // 
            this.lblRawMaterialAmount.AutoSize = true;
            this.lblRawMaterialAmount.Font = new System.Drawing.Font("Comic Sans MS", 10F);
            this.lblRawMaterialAmount.Location = new System.Drawing.Point(50, 153);
            this.lblRawMaterialAmount.Name = "lblRawMaterialAmount";
            this.lblRawMaterialAmount.Size = new System.Drawing.Size(166, 24);
            this.lblRawMaterialAmount.TabIndex = 6;
            this.lblRawMaterialAmount.Text = "Количество сырья:";
            // 
            // cmbMaterialType
            // 
            this.cmbMaterialType.BackColor = System.Drawing.Color.White;
            this.cmbMaterialType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMaterialType.Font = new System.Drawing.Font("Comic Sans MS", 10F);
            this.cmbMaterialType.FormattingEnabled = true;
            this.cmbMaterialType.Location = new System.Drawing.Point(200, 100);
            this.cmbMaterialType.Name = "cmbMaterialType";
            this.cmbMaterialType.Size = new System.Drawing.Size(450, 32);
            this.cmbMaterialType.TabIndex = 2;
            // 
            // lblMaterialType
            // 
            this.lblMaterialType.AutoSize = true;
            this.lblMaterialType.Font = new System.Drawing.Font("Comic Sans MS", 10F);
            this.lblMaterialType.Location = new System.Drawing.Point(50, 103);
            this.lblMaterialType.Name = "lblMaterialType";
            this.lblMaterialType.Size = new System.Drawing.Size(142, 24);
            this.lblMaterialType.TabIndex = 4;
            this.lblMaterialType.Text = "Тип материала:";
            // 
            // cmbProductType
            // 
            this.cmbProductType.BackColor = System.Drawing.Color.White;
            this.cmbProductType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbProductType.Font = new System.Drawing.Font("Comic Sans MS", 10F);
            this.cmbProductType.FormattingEnabled = true;
            this.cmbProductType.Location = new System.Drawing.Point(200, 50);
            this.cmbProductType.Name = "cmbProductType";
            this.cmbProductType.Size = new System.Drawing.Size(450, 32);
            this.cmbProductType.TabIndex = 1;
            // 
            // lblProductType
            // 
            this.lblProductType.AutoSize = true;
            this.lblProductType.Font = new System.Drawing.Font("Comic Sans MS", 10F);
            this.lblProductType.Location = new System.Drawing.Point(50, 53);
            this.lblProductType.Name = "lblProductType";
            this.lblProductType.Size = new System.Drawing.Size(144, 24);
            this.lblProductType.TabIndex = 2;
            this.lblProductType.Text = "Тип продукции:";
            // 
            // btnBack
            // 
            this.btnBack.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(84)))), ((int)(((byte)(111)))), ((int)(((byte)(148)))));
            this.btnBack.FlatAppearance.BorderSize = 0;
            this.btnBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBack.Font = new System.Drawing.Font("Comic Sans MS", 10F);
            this.btnBack.ForeColor = System.Drawing.Color.White;
            this.btnBack.Location = new System.Drawing.Point(50, 30);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(100, 35);
            this.btnBack.TabIndex = 4;
            this.btnBack.Text = "Назад";
            this.btnBack.UseVisualStyleBackColor = false;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Comic Sans MS", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(84)))), ((int)(((byte)(111)))), ((int)(((byte)(148)))));
            this.lblTitle.Location = new System.Drawing.Point(250, 35);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(385, 38);
            this.lblTitle.TabIndex = 3;
            this.lblTitle.Text = "Расчет продукции из сырья";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // ProductionCalculationForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 19F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1133, 600);
            this.Controls.Add(this.panelMain);
            this.Font = new System.Drawing.Font("Comic Sans MS", 8.25F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "ProductionCalculationForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Мозаика - Расчет продукции";
            this.Load += new System.EventHandler(this.ProductionCalculationForm_Load);
            this.panelMain.ResumeLayout(false);
            this.panelMain.PerformLayout();
            this.panelInput.ResumeLayout(false);
            this.panelInput.PerformLayout();
            this.ResumeLayout(false);

        }
    }
}