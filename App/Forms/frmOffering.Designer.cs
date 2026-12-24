namespace MOM.Forms
{
	partial class frmOffering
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmOffering));
			tbEnvelopeNumber = new TextBox();
			cmbHousehold = new ComboBox();
			tableLayoutPanel2 = new TableLayoutPanel();
			groupBox1 = new GroupBox();
			groupBox2 = new GroupBox();
			tableLayoutPanel1 = new TableLayoutPanel();
			button1 = new Button();
			label3 = new Label();
			cmbAccount = new ComboBox();
			label2 = new Label();
			tbAmount = new TextBox();
			label1 = new Label();
			label4 = new Label();
			tbCheck = new TextBox();
			cmbType = new ComboBox();
			tableLayoutPanel2.SuspendLayout();
			groupBox1.SuspendLayout();
			groupBox2.SuspendLayout();
			tableLayoutPanel1.SuspendLayout();
			SuspendLayout();
			// 
			// tbEnvelopeNumber
			// 
			tbEnvelopeNumber.Location = new Point(6, 26);
			tbEnvelopeNumber.Name = "tbEnvelopeNumber";
			tbEnvelopeNumber.PlaceholderText = "Envelope #";
			tbEnvelopeNumber.Size = new Size(156, 27);
			tbEnvelopeNumber.TabIndex = 0;
			tbEnvelopeNumber.KeyUp += tbEnvelopeNumber_KeyUp;
			tbEnvelopeNumber.Leave += tbEnvelopeNumber_Leave;
			// 
			// cmbHousehold
			// 
			cmbHousehold.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
			cmbHousehold.FormattingEnabled = true;
			cmbHousehold.Location = new Point(168, 26);
			cmbHousehold.Name = "cmbHousehold";
			cmbHousehold.Size = new Size(456, 28);
			cmbHousehold.TabIndex = 2;
			cmbHousehold.SelectedIndexChanged += cmbHousehold_SelectedIndexChanged;
			// 
			// tableLayoutPanel2
			// 
			tableLayoutPanel2.ColumnCount = 1;
			tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
			tableLayoutPanel2.Controls.Add(groupBox1, 0, 0);
			tableLayoutPanel2.Controls.Add(groupBox2, 0, 1);
			tableLayoutPanel2.Dock = DockStyle.Fill;
			tableLayoutPanel2.Location = new Point(6, 4);
			tableLayoutPanel2.Name = "tableLayoutPanel2";
			tableLayoutPanel2.RowCount = 2;
			tableLayoutPanel2.RowStyles.Add(new RowStyle());
			tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
			tableLayoutPanel2.Size = new Size(636, 284);
			tableLayoutPanel2.TabIndex = 5;
			// 
			// groupBox1
			// 
			groupBox1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
			groupBox1.Controls.Add(cmbHousehold);
			groupBox1.Controls.Add(tbEnvelopeNumber);
			groupBox1.Location = new Point(3, 3);
			groupBox1.Name = "groupBox1";
			groupBox1.Size = new Size(630, 64);
			groupBox1.TabIndex = 0;
			groupBox1.TabStop = false;
			groupBox1.Text = "Household";
			// 
			// groupBox2
			// 
			groupBox2.Controls.Add(tableLayoutPanel1);
			groupBox2.Dock = DockStyle.Fill;
			groupBox2.Enabled = false;
			groupBox2.Location = new Point(3, 73);
			groupBox2.Name = "groupBox2";
			groupBox2.Size = new Size(630, 208);
			groupBox2.TabIndex = 4;
			groupBox2.TabStop = false;
			groupBox2.Text = "Contribution";
			// 
			// tableLayoutPanel1
			// 
			tableLayoutPanel1.ColumnCount = 2;
			tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
			tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
			tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 20F));
			tableLayoutPanel1.Controls.Add(button1, 0, 5);
			tableLayoutPanel1.Controls.Add(label3, 1, 3);
			tableLayoutPanel1.Controls.Add(cmbAccount, 1, 4);
			tableLayoutPanel1.Controls.Add(label2, 0, 1);
			tableLayoutPanel1.Controls.Add(tbAmount, 0, 2);
			tableLayoutPanel1.Controls.Add(label1, 1, 1);
			tableLayoutPanel1.Controls.Add(label4, 0, 3);
			tableLayoutPanel1.Controls.Add(tbCheck, 1, 2);
			tableLayoutPanel1.Controls.Add(cmbType, 0, 4);
			tableLayoutPanel1.Dock = DockStyle.Fill;
			tableLayoutPanel1.Location = new Point(3, 23);
			tableLayoutPanel1.Name = "tableLayoutPanel1";
			tableLayoutPanel1.RowCount = 7;
			tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
			tableLayoutPanel1.RowStyles.Add(new RowStyle());
			tableLayoutPanel1.RowStyles.Add(new RowStyle());
			tableLayoutPanel1.RowStyles.Add(new RowStyle());
			tableLayoutPanel1.RowStyles.Add(new RowStyle());
			tableLayoutPanel1.RowStyles.Add(new RowStyle());
			tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
			tableLayoutPanel1.Size = new Size(624, 182);
			tableLayoutPanel1.TabIndex = 8;
			// 
			// button1
			// 
			button1.Anchor = AnchorStyles.Top | AnchorStyles.Right;
			button1.AutoSize = true;
			button1.AutoSizeMode = AutoSizeMode.GrowAndShrink;
			tableLayoutPanel1.SetColumnSpan(button1, 2);
			button1.Location = new Point(483, 127);
			button1.Name = "button1";
			button1.Padding = new Padding(36, 0, 36, 0);
			button1.Size = new Size(138, 30);
			button1.TabIndex = 12;
			button1.Text = "Submit";
			button1.UseVisualStyleBackColor = true;
			// 
			// label3
			// 
			label3.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
			label3.AutoEllipsis = true;
			label3.Location = new Point(315, 75);
			label3.Name = "label3";
			label3.Size = new Size(306, 20);
			label3.TabIndex = 10;
			label3.Text = "Account";
			// 
			// cmbAccount
			// 
			cmbAccount.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
			cmbAccount.FormattingEnabled = true;
			cmbAccount.Location = new Point(315, 98);
			cmbAccount.Name = "cmbAccount";
			cmbAccount.Size = new Size(306, 28);
			cmbAccount.TabIndex = 13;
			// 
			// label2
			// 
			label2.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
			label2.AutoEllipsis = true;
			label2.Location = new Point(3, 22);
			label2.Name = "label2";
			label2.Size = new Size(306, 20);
			label2.TabIndex = 8;
			label2.Text = "Amount";
			// 
			// tbAmount
			// 
			tbAmount.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
			tbAmount.Location = new Point(3, 45);
			tbAmount.Name = "tbAmount";
			tbAmount.Size = new Size(306, 27);
			tbAmount.TabIndex = 9;
			tbAmount.KeyUp += tbAmount_KeyUp;
			tbAmount.Leave += tbAmount_Leave;
			// 
			// label1
			// 
			label1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
			label1.AutoEllipsis = true;
			label1.Location = new Point(315, 22);
			label1.Name = "label1";
			label1.Size = new Size(306, 20);
			label1.TabIndex = 7;
			label1.Text = "Check #";
			// 
			// label4
			// 
			label4.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
			label4.AutoEllipsis = true;
			label4.Location = new Point(3, 75);
			label4.Name = "label4";
			label4.Size = new Size(306, 20);
			label4.TabIndex = 14;
			label4.Text = "Type";
			// 
			// tbCheck
			// 
			tbCheck.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
			tbCheck.Location = new Point(315, 45);
			tbCheck.Name = "tbCheck";
			tbCheck.Size = new Size(306, 27);
			tbCheck.TabIndex = 6;
			tbCheck.TextChanged += tbCheck_TextChanged;
			// 
			// cmbType
			// 
			cmbType.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
			cmbType.FormattingEnabled = true;
			cmbType.Location = new Point(3, 98);
			cmbType.Name = "cmbType";
			cmbType.Size = new Size(306, 28);
			cmbType.TabIndex = 15;
			// 
			// frmOffering
			// 
			AutoScaleDimensions = new SizeF(8F, 20F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(648, 294);
			Controls.Add(tableLayoutPanel2);
			DoubleBuffered = true;
			Font = new Font("Segoe UI", 11F);
			Icon = (Icon)resources.GetObject("$this.Icon");
			Margin = new Padding(3, 4, 3, 4);
			MinimumSize = new Size(400, 294);
			Name = "frmOffering";
			Padding = new Padding(6, 4, 6, 6);
			Text = "Offering";
			Load += frmOffering_Load;
			tableLayoutPanel2.ResumeLayout(false);
			groupBox1.ResumeLayout(false);
			groupBox1.PerformLayout();
			groupBox2.ResumeLayout(false);
			tableLayoutPanel1.ResumeLayout(false);
			tableLayoutPanel1.PerformLayout();
			ResumeLayout(false);
		}

		#endregion

		private TextBox tbEnvelopeNumber;
		private ComboBox cmbHousehold;
		private TableLayoutPanel tableLayoutPanel2;
		private GroupBox groupBox1;
		private GroupBox groupBox2;
		private TextBox tbCheck;
		private Label label1;
		private TableLayoutPanel tableLayoutPanel1;
		private Label label2;
		private TextBox tbAmount;
		private Button button1;
		private Label label3;
		private ComboBox cmbAccount;
		private Label label4;
		private ComboBox cmbType;
	}
}