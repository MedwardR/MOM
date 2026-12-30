namespace MOM.Forms
{
	partial class frmContributions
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmContributions));
			tableLayoutPanel1 = new TableLayoutPanel();
			dataGridView1 = new DataGridView();
			colId = new DataGridViewTextBoxColumn();
			colHousehold = new DataGridViewTextBoxColumn();
			amountDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
			colCheckNumber = new DataGridViewTextBoxColumn();
			colType = new DataGridViewTextBoxColumn();
			colAccount = new DataGridViewTextBoxColumn();
			colTimestamp = new DataGridViewTextBoxColumn();
			colActive = new DataGridViewCheckBoxColumn();
			contextMenuStrip1 = new ContextMenuStrip(components);
			btnVoid = new ToolStripMenuItem();
			bsContributions = new BindingSource(components);
			cmbYear = new ComboBox();
			cmbAccount = new ComboBox();
			label1 = new Label();
			label2 = new Label();
			llOfferingEntry = new LinkLabel();
			tableLayoutPanel1.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
			contextMenuStrip1.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)bsContributions).BeginInit();
			SuspendLayout();
			// 
			// tableLayoutPanel1
			// 
			tableLayoutPanel1.ColumnCount = 2;
			tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
			tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
			tableLayoutPanel1.Controls.Add(dataGridView1, 0, 2);
			tableLayoutPanel1.Controls.Add(cmbYear, 0, 1);
			tableLayoutPanel1.Controls.Add(cmbAccount, 1, 1);
			tableLayoutPanel1.Controls.Add(label1, 0, 0);
			tableLayoutPanel1.Controls.Add(label2, 1, 0);
			tableLayoutPanel1.Controls.Add(llOfferingEntry, 0, 3);
			tableLayoutPanel1.Dock = DockStyle.Fill;
			tableLayoutPanel1.Location = new Point(6, 4);
			tableLayoutPanel1.Name = "tableLayoutPanel1";
			tableLayoutPanel1.RowCount = 4;
			tableLayoutPanel1.RowStyles.Add(new RowStyle());
			tableLayoutPanel1.RowStyles.Add(new RowStyle());
			tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
			tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
			tableLayoutPanel1.Size = new Size(820, 505);
			tableLayoutPanel1.TabIndex = 0;
			// 
			// dataGridView1
			// 
			dataGridView1.AllowUserToAddRows = false;
			dataGridView1.AllowUserToDeleteRows = false;
			dataGridView1.AllowUserToResizeRows = false;
			dataGridViewCellStyle1.BackColor = SystemColors.Menu;
			dataGridViewCellStyle1.ForeColor = SystemColors.MenuText;
			dataGridViewCellStyle1.SelectionBackColor = SystemColors.Menu;
			dataGridViewCellStyle1.SelectionForeColor = SystemColors.MenuText;
			dataGridView1.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
			dataGridView1.AutoGenerateColumns = false;
			dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
			dataGridViewCellStyle2.BackColor = SystemColors.Control;
			dataGridViewCellStyle2.Font = new Font("Segoe UI", 11F);
			dataGridViewCellStyle2.ForeColor = SystemColors.ControlText;
			dataGridViewCellStyle2.SelectionBackColor = SystemColors.Control;
			dataGridViewCellStyle2.SelectionForeColor = SystemColors.ControlText;
			dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
			dataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
			dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			dataGridView1.Columns.AddRange(new DataGridViewColumn[] { colId, colHousehold, amountDataGridViewTextBoxColumn, colCheckNumber, colType, colAccount, colTimestamp, colActive });
			tableLayoutPanel1.SetColumnSpan(dataGridView1, 2);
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
			dataGridView1.Location = new Point(3, 57);
			dataGridView1.MultiSelect = false;
			dataGridView1.Name = "dataGridView1";
			dataGridView1.ReadOnly = true;
			dataGridView1.RowHeadersVisible = false;
			dataGridView1.ScrollBars = ScrollBars.Vertical;
			dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
			dataGridView1.Size = new Size(814, 425);
			dataGridView1.TabIndex = 21;
			// 
			// colId
			// 
			colId.AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells;
			colId.DataPropertyName = "Id";
			colId.HeaderText = "Id";
			colId.Name = "colId";
			colId.ReadOnly = true;
			colId.Width = 47;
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
			// amountDataGridViewTextBoxColumn
			// 
			amountDataGridViewTextBoxColumn.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
			amountDataGridViewTextBoxColumn.DataPropertyName = "FormattedAmount";
			amountDataGridViewTextBoxColumn.HeaderText = "Amount";
			amountDataGridViewTextBoxColumn.Name = "amountDataGridViewTextBoxColumn";
			amountDataGridViewTextBoxColumn.ReadOnly = true;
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
			// colTimestamp
			// 
			colTimestamp.AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells;
			colTimestamp.DataPropertyName = "CreatedAt";
			colTimestamp.HeaderText = "Timestamp";
			colTimestamp.Name = "colTimestamp";
			colTimestamp.ReadOnly = true;
			colTimestamp.Width = 108;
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
			// cmbYear
			// 
			cmbYear.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
			cmbYear.FormattingEnabled = true;
			cmbYear.Location = new Point(3, 23);
			cmbYear.Name = "cmbYear";
			cmbYear.Size = new Size(404, 28);
			cmbYear.TabIndex = 10;
			cmbYear.SelectedIndexChanged += cmbYear_SelectedIndexChanged;
			// 
			// cmbAccount
			// 
			cmbAccount.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
			cmbAccount.FormattingEnabled = true;
			cmbAccount.Location = new Point(413, 23);
			cmbAccount.Name = "cmbAccount";
			cmbAccount.Size = new Size(404, 28);
			cmbAccount.TabIndex = 20;
			cmbAccount.SelectedIndexChanged += cmbAccount_SelectedIndexChanged;
			// 
			// label1
			// 
			label1.AutoSize = true;
			label1.Location = new Point(3, 0);
			label1.Name = "label1";
			label1.Size = new Size(37, 20);
			label1.TabIndex = 3;
			label1.Text = "Year";
			// 
			// label2
			// 
			label2.AutoSize = true;
			label2.Location = new Point(413, 0);
			label2.Name = "label2";
			label2.Size = new Size(63, 20);
			label2.TabIndex = 4;
			label2.Text = "Account";
			// 
			// llOfferingEntry
			// 
			llOfferingEntry.AutoSize = true;
			tableLayoutPanel1.SetColumnSpan(llOfferingEntry, 2);
			llOfferingEntry.Location = new Point(3, 485);
			llOfferingEntry.Name = "llOfferingEntry";
			llOfferingEntry.Size = new Size(101, 20);
			llOfferingEntry.TabIndex = 22;
			llOfferingEntry.TabStop = true;
			llOfferingEntry.Text = "Offering entry";
			llOfferingEntry.LinkClicked += llOfferingEntry_LinkClicked;
			// 
			// frmContributions
			// 
			AutoScaleDimensions = new SizeF(8F, 20F);
			AutoScaleMode = AutoScaleMode.Font;
			BackColor = Color.FromArgb(243, 243, 243);
			ClientSize = new Size(832, 515);
			Controls.Add(tableLayoutPanel1);
			Font = new Font("Segoe UI", 11F);
			Icon = (Icon)resources.GetObject("$this.Icon");
			Margin = new Padding(3, 4, 3, 4);
			Name = "frmContributions";
			Padding = new Padding(6, 4, 6, 6);
			StartPosition = FormStartPosition.CenterScreen;
			Text = "MOM ~ Contributions";
			Activated += frmContributions_Activated;
			Load += frmContributions_Load;
			tableLayoutPanel1.ResumeLayout(false);
			tableLayoutPanel1.PerformLayout();
			((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
			contextMenuStrip1.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)bsContributions).EndInit();
			ResumeLayout(false);
		}

		#endregion

		private TableLayoutPanel tableLayoutPanel1;
		private ComboBox cmbYear;
		private ComboBox cmbAccount;
		private Label label1;
		private Label label2;
		private BindingSource bsContributions;
		private DataGridView dataGridView1;
		private LinkLabel llOfferingEntry;
		private ContextMenuStrip contextMenuStrip1;
		private ToolStripMenuItem btnVoid;
		private DataGridViewTextBoxColumn colId;
		private DataGridViewTextBoxColumn colHousehold;
		private DataGridViewTextBoxColumn amountDataGridViewTextBoxColumn;
		private DataGridViewTextBoxColumn colCheckNumber;
		private DataGridViewTextBoxColumn colType;
		private DataGridViewTextBoxColumn colAccount;
		private DataGridViewTextBoxColumn colTimestamp;
		private DataGridViewCheckBoxColumn colActive;
	}
}