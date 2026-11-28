namespace Lab4
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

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
            this.groupNew = new System.Windows.Forms.GroupBox();
            this.labelKind = new System.Windows.Forms.Label();
            this.comboKind = new System.Windows.Forms.ComboBox();
            this.labelName = new System.Windows.Forms.Label();
            this.textName = new System.Windows.Forms.TextBox();
            this.labelFirst = new System.Windows.Forms.Label();
            this.numericFirst = new System.Windows.Forms.NumericUpDown();
            this.labelSecond = new System.Windows.Forms.Label();
            this.numericSecond = new System.Windows.Forms.NumericUpDown();
            this.buttonAdd = new System.Windows.Forms.Button();
            this.groupStaff = new System.Windows.Forms.GroupBox();
            this.listEmployees = new System.Windows.Forms.ListBox();
            this.buttonRemove = new System.Windows.Forms.Button();
            this.buttonSort = new System.Windows.Forms.Button();
            this.labelSummary = new System.Windows.Forms.Label();
            this.groupNew.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericFirst)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericSecond)).BeginInit();
            this.groupStaff.SuspendLayout();
            this.SuspendLayout();
            this.groupNew.Controls.Add(this.labelKind);
            this.groupNew.Controls.Add(this.comboKind);
            this.groupNew.Controls.Add(this.labelName);
            this.groupNew.Controls.Add(this.textName);
            this.groupNew.Controls.Add(this.labelFirst);
            this.groupNew.Controls.Add(this.numericFirst);
            this.groupNew.Controls.Add(this.labelSecond);
            this.groupNew.Controls.Add(this.numericSecond);
            this.groupNew.Controls.Add(this.buttonAdd);
            this.groupNew.Location = new System.Drawing.Point(12, 12);
            this.groupNew.Name = "groupNew";
            this.groupNew.Size = new System.Drawing.Size(400, 230);
            this.groupNew.TabIndex = 0;
            this.groupNew.TabStop = false;
            this.groupNew.Text = "Новий працівник";
            this.labelKind.AutoSize = true;
            this.labelKind.Location = new System.Drawing.Point(12, 32);
            this.labelKind.Name = "labelKind";
            this.labelKind.Text = "Форма оплати:";
            this.comboKind.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboKind.Location = new System.Drawing.Point(190, 28);
            this.comboKind.Name = "comboKind";
            this.comboKind.Size = new System.Drawing.Size(195, 25);
            this.comboKind.TabIndex = 1;
            this.comboKind.SelectedIndexChanged += new System.EventHandler(this.comboKind_SelectedIndexChanged);
            this.labelName.AutoSize = true;
            this.labelName.Location = new System.Drawing.Point(12, 72);
            this.labelName.Name = "labelName";
            this.labelName.Text = "Прізвище та ініціали:";
            this.textName.Location = new System.Drawing.Point(190, 68);
            this.textName.Name = "textName";
            this.textName.Size = new System.Drawing.Size(195, 25);
            this.textName.TabIndex = 2;
            this.labelFirst.AutoSize = true;
            this.labelFirst.Location = new System.Drawing.Point(12, 112);
            this.labelFirst.Name = "labelFirst";
            this.numericFirst.DecimalPlaces = 2;
            this.numericFirst.Location = new System.Drawing.Point(190, 108);
            this.numericFirst.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            this.numericFirst.Name = "numericFirst";
            this.numericFirst.Size = new System.Drawing.Size(195, 25);
            this.numericFirst.TabIndex = 3;
            this.numericFirst.ThousandsSeparator = true;
            this.labelSecond.AutoSize = true;
            this.labelSecond.Location = new System.Drawing.Point(12, 152);
            this.labelSecond.Name = "labelSecond";
            this.numericSecond.DecimalPlaces = 2;
            this.numericSecond.Location = new System.Drawing.Point(190, 148);
            this.numericSecond.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            this.numericSecond.Name = "numericSecond";
            this.numericSecond.Size = new System.Drawing.Size(195, 25);
            this.numericSecond.TabIndex = 4;
            this.numericSecond.ThousandsSeparator = true;
            this.buttonAdd.Location = new System.Drawing.Point(190, 186);
            this.buttonAdd.Name = "buttonAdd";
            this.buttonAdd.Size = new System.Drawing.Size(195, 32);
            this.buttonAdd.TabIndex = 5;
            this.buttonAdd.Text = "Додати";
            this.buttonAdd.UseVisualStyleBackColor = true;
            this.buttonAdd.Click += new System.EventHandler(this.buttonAdd_Click);
            this.groupStaff.Controls.Add(this.listEmployees);
            this.groupStaff.Controls.Add(this.buttonRemove);
            this.groupStaff.Controls.Add(this.buttonSort);
            this.groupStaff.Controls.Add(this.labelSummary);
            this.groupStaff.Location = new System.Drawing.Point(424, 12);
            this.groupStaff.Name = "groupStaff";
            this.groupStaff.Size = new System.Drawing.Size(560, 400);
            this.groupStaff.TabIndex = 6;
            this.groupStaff.TabStop = false;
            this.groupStaff.Text = "Працівники";
            this.listEmployees.HorizontalScrollbar = true;
            this.listEmployees.ItemHeight = 17;
            this.listEmployees.Location = new System.Drawing.Point(12, 28);
            this.listEmployees.Name = "listEmployees";
            this.listEmployees.Size = new System.Drawing.Size(536, 225);
            this.listEmployees.TabIndex = 7;
            this.buttonRemove.Location = new System.Drawing.Point(12, 262);
            this.buttonRemove.Name = "buttonRemove";
            this.buttonRemove.Size = new System.Drawing.Size(200, 32);
            this.buttonRemove.TabIndex = 8;
            this.buttonRemove.Text = "Видалити вибраного";
            this.buttonRemove.UseVisualStyleBackColor = true;
            this.buttonRemove.Click += new System.EventHandler(this.buttonRemove_Click);
            this.buttonSort.Location = new System.Drawing.Point(224, 262);
            this.buttonSort.Name = "buttonSort";
            this.buttonSort.Size = new System.Drawing.Size(220, 32);
            this.buttonSort.TabIndex = 9;
            this.buttonSort.Text = "Сортувати за зарплатою";
            this.buttonSort.UseVisualStyleBackColor = true;
            this.buttonSort.Click += new System.EventHandler(this.buttonSort_Click);
            this.labelSummary.AutoSize = true;
            this.labelSummary.Location = new System.Drawing.Point(12, 306);
            this.labelSummary.Name = "labelSummary";
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(996, 424);
            this.Controls.Add(this.groupNew);
            this.Controls.Add(this.groupStaff);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Працівники та нарахування заробітної плати";
            this.groupNew.ResumeLayout(false);
            this.groupNew.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericFirst)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericSecond)).EndInit();
            this.groupStaff.ResumeLayout(false);
            this.groupStaff.PerformLayout();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.GroupBox groupNew;
        private System.Windows.Forms.Label labelKind;
        private System.Windows.Forms.ComboBox comboKind;
        private System.Windows.Forms.Label labelName;
        private System.Windows.Forms.TextBox textName;
        private System.Windows.Forms.Label labelFirst;
        private System.Windows.Forms.NumericUpDown numericFirst;
        private System.Windows.Forms.Label labelSecond;
        private System.Windows.Forms.NumericUpDown numericSecond;
        private System.Windows.Forms.Button buttonAdd;
        private System.Windows.Forms.GroupBox groupStaff;
        private System.Windows.Forms.ListBox listEmployees;
        private System.Windows.Forms.Button buttonRemove;
        private System.Windows.Forms.Button buttonSort;
        private System.Windows.Forms.Label labelSummary;
    }
}
