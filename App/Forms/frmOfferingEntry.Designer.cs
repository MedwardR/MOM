namespace MOM.Forms
{
	partial class frmOfferingEntry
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
			components = new System.ComponentModel.Container();
			DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
			DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
			DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmOfferingEntry));
			tbEnvelopeNumber = new TextBox();
			cmbHousehold = new ComboBox();
			tableLayoutPanel2 = new TableLayoutPanel();
			groupBox1 = new GroupBox();
			groupBox2 = new GroupBox();
			tableLayoutPanel1 = new TableLayoutPanel();
			btnSubmit = new Button();
			label3 = new Label();
			cmbAccount = new ComboBox();
			label2 = new Label();
			tbAmount = new TextBox();
			label1 = new Label();
			label4 = new Label();
			tbCheck = new TextBox();
			cmbType = new ComboBox();
			groupBox3 = new GroupBox();
			dataGridView1 = new DataGridView();
			colHousehold = new DataGridViewTextBoxColumn();
			colAmount = new DataGridViewTextBoxColumn();
			colCheckNumber = new DataGridViewTextBoxColumn();
			colType = new DataGridViewTextBoxColumn();
			colAccount = new DataGridViewTextBoxColumn();
			colActive = new DataGridViewCheckBoxColumn();
			contextMenuStrip1 = new ContextMenuStrip(components);
			btnVoid = new ToolStripMenuItem();
			bsContributions = new BindingSource(components);
			tableLayoutPanel2.SuspendLayout();
			groupBox1.SuspendLayout();
			groupBox2.SuspendLayout();
			tableLayoutPanel1.SuspendLayout();
			groupBox3.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
			contextMenuStrip1.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)bsContributions).BeginInit();
			SuspendLayout();
			// 
			// tbEnvelopeNumber
			// 
			tbEnvelopeNumber.Location = new Point(6, 26);
			tbEnvelopeNumber.Name = "tbEnvelopeNumber";
			tbEnvelopeNumber.PlaceholderText = "Envelope #";
			tbEnvelopeNumber.Size = new Size(156, 27);
			tbEnvelopeNumber.TabIndex = 10;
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
			cmbHousehold.TabIndex = 20;
			cmbHousehold.TextChanged += cmbHousehold_TextChanged;
			// 
			// tableLayoutPanel2
			// 
			tableLayoutPanel2.ColumnCount = 1;
			tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
			tableLayoutPanel2.Controls.Add(groupBox1, 0, 0);
			tableLayoutPanel2.Controls.Add(groupBox2, 0, 1);
			tableLayoutPanel2.Controls.Add(groupBox3, 0, 2);
			tableLayoutPanel2.Dock = DockStyle.Fill;
			tableLayoutPanel2.Location = new Point(6, 4);
			tableLayoutPanel2.Name = "tableLayoutPanel2";
			tableLayoutPanel2.RowCount = 3;
			tableLayoutPanel2.RowStyles.Add(new RowStyle());
			tableLayoutPanel2.RowStyles.Add(new RowStyle());
			tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
			tableLayoutPanel2.Size = new Size(636, 478);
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
			groupBox1.TabIndex = 10;
			groupBox1.TabStop = false;
			groupBox1.Text = "Household";
			// 
			// groupBox2
			// 
			groupBox2.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
			groupBox2.Controls.Add(tableLayoutPanel1);
			groupBox2.Enabled = false;
			groupBox2.Location = new Point(3, 73);
			groupBox2.Name = "groupBox2";
			groupBox2.Size = new Size(630, 170);
			groupBox2.TabIndex = 20;
			groupBox2.TabStop = false;
			groupBox2.Text = "Contribution";
			// 
			// tableLayoutPanel1
			// 
			tableLayoutPanel1.ColumnCount = 2;
			tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
			tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
			tableLayoutPanel1.Controls.Add(btnSubmit, 0, 4);
			tableLayoutPanel1.Controls.Add(label3, 1, 2);
			tableLayoutPanel1.Controls.Add(cmbAccount, 1, 3);
			tableLayoutPanel1.Controls.Add(label2, 0, 0);
			tableLayoutPanel1.Controls.Add(tbAmount, 0, 1);
			tableLayoutPanel1.Controls.Add(label1, 1, 0);
			tableLayoutPanel1.Controls.Add(label4, 0, 2);
			tableLayoutPanel1.Controls.Add(tbCheck, 1, 1);
			tableLayoutPanel1.Controls.Add(cmbType, 0, 3);
			tableLayoutPanel1.Dock = DockStyle.Fill;
			tableLayoutPanel1.Location = new Point(3, 23);
			tableLayoutPanel1.Name = "tableLayoutPanel1";
			tableLayoutPanel1.RowCount = 6;
			tableLayoutPanel1.RowStyles.Add(new RowStyle());
			tableLayoutPanel1.RowStyles.Add(new RowStyle());
			tableLayoutPanel1.RowStyles.Add(new RowStyle());
			tableLayoutPanel1.RowStyles.Add(new RowStyle());
			tableLayoutPanel1.RowStyles.Add(new RowStyle());
			tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
			tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
			tableLayoutPanel1.Size = new Size(624, 144);
			tableLayoutPanel1.TabIndex = 8;
			// 
			// btnSubmit
			// 
			btnSubmit.Anchor = AnchorStyles.Top | AnchorStyles.Right;
			btnSubmit.AutoSize = true;
			btnSubmit.AutoSizeMode = AutoSizeMode.GrowAndShrink;
			tableLayoutPanel1.SetColumnSpan(btnSubmit, 2);
			btnSubmit.Location = new Point(483, 110);
			btnSubmit.Name = "btnSubmit";
			btnSubmit.Padding = new Padding(36, 0, 36, 0);
			btnSubmit.Size = new Size(138, 30);
			btnSubmit.TabIndex = 50;
			btnSubmit.Text = "Submit";
			btnSubmit.UseVisualStyleBackColor = true;
			btnSubmit.Click += btnSubmit_Click;
			// 
			// label3
			// 
			label3.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
			label3.AutoEllipsis = true;
			label3.Location = new Point(315, 53);
			label3.Name = "label3";
			label3.Size = new Size(306, 20);
			label3.TabIndex = 10;
			label3.Text = "Account";
			// 
			// cmbAccount
			// 
			cmbAccount.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
			cmbAccount.FormattingEnabled = true;
			cmbAccount.Location = new Point(315, 76);
			cmbAccount.Name = "cmbAccount";
			cmbAccount.Size = new Size(306, 28);
			cmbAccount.TabIndex = 40;
			// 
			// label2
			// 
			label2.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
			label2.AutoEllipsis = true;
			label2.Location = new Point(3, 0);
			label2.Name = "label2";
			label2.Size = new Size(306, 20);
			label2.TabIndex = 8;
			label2.Text = "Amount";
			// 
			// tbAmount
			// 
			tbAmount.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
			tbAmount.Location = new Point(3, 23);
			tbAmount.Name = "tbAmount";
			tbAmount.Size = new Size(306, 27);
			tbAmount.TabIndex = 10;
			tbAmount.KeyUp += tbAmount_KeyUp;
			tbAmount.Leave += tbAmount_Leave;
			// 
			// label1
			// 
			label1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
			label1.AutoEllipsis = true;
			label1.Location = new Point(315, 0);
			label1.Name = "label1";
			label1.Size = new Size(306, 20);
			label1.TabIndex = 7;
			label1.Text = "Check #";
			// 
			// label4
			// 
			label4.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
			label4.AutoEllipsis = true;
			label4.Location = new Point(3, 53);
			label4.Name = "label4";
			label4.Size = new Size(306, 20);
			label4.TabIndex = 14;
			label4.Text = "Type";
			// 
			// tbCheck
			// 
			tbCheck.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
			tbCheck.Location = new Point(315, 23);
			tbCheck.Name = "tbCheck";
			tbCheck.PlaceholderText = "N/A";
			tbCheck.Size = new Size(306, 27);
			tbCheck.TabIndex = 20;
			tbCheck.TextChanged += tbCheck_TextChanged;
			tbCheck.KeyUp += tbCheck_KeyUp;
			// 
			// cmbType
			// 
			cmbType.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
			cmbType.FormattingEnabled = true;
			cmbType.Location = new Point(3, 76);
			cmbType.Name = "cmbType";
			cmbType.Size = new Size(306, 28);
			cmbType.TabIndex = 30;
			// 
			// groupBox3
			// 
			groupBox3.Controls.Add(dataGridView1);
			groupBox3.Dock = DockStyle.Fill;
			groupBox3.Location = new Point(3, 249);
			groupBox3.Name = "groupBox3";
			groupBox3.Size = new Size(630, 226);
			groupBox3.TabIndex = 21;
			groupBox3.TabStop = false;
			groupBox3.Text = "Record";
			// 
			// dataGridView1
			// 
			dataGridView1.AllowUserToAddRows = false;
			dataGridView1.AllowUserToDeleteRows = false;
			dataGridView1.AllowUserToResizeRows = false;
			dataGridViewCellStyle1.BackColor = SystemColors.Control;
			dataGridViewCellStyle1.ForeColor = SystemColors.ControlText;
			dataGridViewCellStyle1.SelectionBackColor = SystemColors.Control;
			dataGridViewCellStyle1.SelectionForeColor = SystemColors.ControlText;
			dataGridView1.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
			dataGridView1.AutoGenerateColumns = false;
			dataGridView1.BackgroundColor = Color.FromArgb(243, 243, 243);
			dataGridView1.BorderStyle = BorderStyle.None;
			dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
			dataGridViewCellStyle2.BackColor = SystemColors.Control;
			dataGridViewCellStyle2.Font = new Font("Segoe UI", 11F);
			dataGridViewCellStyle2.ForeColor = SystemColors.ControlText;
			dataGridViewCellStyle2.SelectionBackColor = SystemColors.Control;
			dataGridViewCellStyle2.SelectionForeColor = SystemColors.ControlText;
			dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
			dataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
			dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			dataGridView1.Columns.AddRange(new DataGridViewColumn[] { colHousehold, colAmount, colCheckNumber, colType, colAccount, colActive });
			dataGridView1.ContextMenuStrip = contextMenuStrip1;
			dataGridView1.DataSource = bsContributions;
			dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
			dataGridViewCellStyle3.BackColor = SystemColors.Window;
			dataGridViewCellStyle3.Font = new Font("Segoe UI", 11F);
			dataGridViewCellStyle3.ForeColor = SystemColors.WindowText;
			dataGridViewCellStyle3.SelectionBackColor = SystemColors.Window;
			dataGridViewCellStyle3.SelectionForeColor = SystemColors.WindowText;
			dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
			dataGridView1.DefaultCellStyle = dataGridViewCellStyle3;
			dataGridView1.Dock = DockStyle.Fill;
			dataGridView1.EnableHeadersVisualStyles = false;
			dataGridView1.Location = new Point(3, 23);
			dataGridView1.MultiSelect = false;
			dataGridView1.Name = "dataGridView1";
			dataGridView1.ReadOnly = true;
			dataGridView1.RowHeadersVisible = false;
			dataGridView1.ScrollBars = ScrollBars.Vertical;
			dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
			dataGridView1.Size = new Size(624, 200);
			dataGridView1.TabIndex = 22;
			// 
			// colHousehold
			// 
			colHousehold.AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells;
			colHousehold.DataPropertyName = "Household";
			colHousehold.HeaderText = "Household";
			colHousehold.Name = "colHousehold";
			colHousehold.ReadOnly = true;
			colHousehold.Width = 106;
			// 
			// colAmount
			// 
			colAmount.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
			colAmount.DataPropertyName = "FormattedAmount";
			colAmount.HeaderText = "Amount";
			colAmount.Name = "colAmount";
			colAmount.ReadOnly = true;
			// 
			// colCheckNumber
			// 
			colCheckNumber.AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells;
			colCheckNumber.DataPropertyName = "CheckNumber";
			colCheckNumber.HeaderText = "Check #";
			colCheckNumber.Name = "colCheckNumber";
			colCheckNumber.ReadOnly = true;
			colCheckNumber.Width = 86;
			// 
			// colType
			// 
			colType.AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells;
			colType.DataPropertyName = "Type";
			colType.HeaderText = "Type";
			colType.Name = "colType";
			colType.ReadOnly = true;
			colType.Width = 65;
			// 
			// colAccount
			// 
			colAccount.AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells;
			colAccount.DataPropertyName = "Account";
			colAccount.HeaderText = "Account";
			colAccount.Name = "colAccount";
			colAccount.ReadOnly = true;
			colAccount.Width = 88;
			// 
			// colActive
			// 
			colActive.AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells;
			colActive.DataPropertyName = "Active";
			colActive.HeaderText = "Active";
			colActive.Name = "colActive";
			colActive.ReadOnly = true;
			colActive.SortMode = DataGridViewColumnSortMode.Automatic;
			colActive.Width = 75;
			// 
			// contextMenuStrip1
			// 
			contextMenuStrip1.Items.AddRange(new ToolStripItem[] { btnVoid });
			contextMenuStrip1.Name = "contextMenuStrip1";
			contextMenuStrip1.Size = new Size(98, 26);
			contextMenuStrip1.Opening += contextMenuStrip1_Opening;
			// 
			// btnVoid
			// 
			btnVoid.Name = "btnVoid";
			btnVoid.Size = new Size(97, 22);
			btnVoid.Text = "Void";
			btnVoid.Click += btnVoid_Click;
			// 
			// bsContributions
			// 
			bsContributions.DataSource = typeof(DataCommon.Models.Contribution);
			// 
			// frmOfferingEntry
			// 
			AutoScaleDimensions = new SizeF(8F, 20F);
			AutoScaleMode = AutoScaleMode.Font;
			BackColor = Color.FromArgb(243, 243, 243);
			ClientSize = new Size(648, 488);
			Controls.Add(tableLayoutPanel2);
			DoubleBuffered = true;
			Font = new Font("Segoe UI", 11F);
			Icon = (Icon)resources.GetObject("$this.Icon");
			Margin = new Padding(3, 4, 3, 4);
			Name = "frmOfferingEntry";
			Padding = new Padding(6, 4, 6, 6);
			StartPosition = FormStartPosition.CenterScreen;
			Text = "MOM ~ Offering";
			Load += frmOffering_Load;
			tableLayoutPanel2.ResumeLayout(false);
			groupBox1.ResumeLayout(false);
			groupBox1.PerformLayout();
			groupBox2.ResumeLayout(false);
			tableLayoutPanel1.ResumeLayout(false);
			tableLayoutPanel1.PerformLayout();
			groupBox3.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
			contextMenuStrip1.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)bsContributions).EndInit();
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
		private Button btnSubmit;
		private Label label3;
		private ComboBox cmbAccount;
		private Label label4;
		private ComboBox cmbType;
		private BindingSource bsContributions;
		private ContextMenuStrip contextMenuStrip1;
		private ToolStripMenuItem btnVoid;
		private GroupBox groupBox3;
		private DataGridView dataGridView1;
		private DataGridViewTextBoxColumn colHousehold;
		private DataGridViewTextBoxColumn colAmount;
		private DataGridViewTextBoxColumn colCheckNumber;
		private DataGridViewTextBoxColumn colType;
		private DataGridViewTextBoxColumn colAccount;
		private DataGridViewCheckBoxColumn colActive;
	}
}