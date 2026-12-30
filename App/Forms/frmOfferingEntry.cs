using System.ComponentModel;
using System.Globalization;
using DataCommon.Enums;
using DataCommon.Models;
using Microsoft.EntityFrameworkCore;

namespace MOM.Forms;

public partial class frmOfferingEntry : Form
{
	private readonly AppContext _context;
	private List<Household> _households = [];
	private Dictionary<string, Household> _map = [];
	private readonly BindingList<Contribution> _contributions = [];

	public frmOfferingEntry(AppContext context)
	{
		_context = context;

		InitializeComponent();

		bsHistory.DataSource = _contributions;
	}

	private async void frmOffering_Load(object sender, EventArgs e)
	{
		_households = await _context.Households
			.Where(h => h.Active)
			.OrderBy(h => h.Name)
			.ToListAsync();

		_map = _households
			.Where(h => !string.IsNullOrWhiteSpace(h.EnvelopeNumber))
			.ToDictionary(h => h.EnvelopeNumber!.Trim());

		cmbHousehold.DataSource = _households;
		cmbHousehold.ValueMember = nameof(Household.Id);
		cmbHousehold.DisplayMember = nameof(Household.Name);
		cmbHousehold.SelectedItem = null;

		cmbType.DataSource = Enum.GetValues<ContributionType>();
		cmbType.SelectedIndex = 0;

		var accounts = new KeyValuePair<int, string>[]
		{
			new(1, "January"),
			new(2, "February"),
			new(3, "March"),
			new(4, "April"),
			new(5, "May"),
			new(6, "June"),
			new(7, "July"),
			new(8, "August"),
			new(9, "September"),
			new(10, "October"),
			new(11, "November"),
			new(12, "December"),
		};

		cmbAccount.DataSource = accounts;
		cmbAccount.ValueMember = nameof(KeyValuePair<,>.Key);
		cmbAccount.DisplayMember = nameof(KeyValuePair<,>.Value);
		cmbAccount.SelectedValue = DateTime.Now.Month;

		cmbHousehold.Focus();
	}

	private void tbEnvelopeNumber_Leave(object sender, EventArgs e) => LookupHousehold(tbEnvelopeNumber.Text);

	private void tbEnvelopeNumber_KeyUp(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Enter)
		{
			LookupHousehold(tbEnvelopeNumber.Text);
		}
	}

	private void LookupHousehold(string key)
	{
		if (!string.IsNullOrWhiteSpace(key))
		{
			if (_map.TryGetValue(key.Trim(), out var household))
			{
				cmbHousehold.SelectedItem = household;
				tbAmount.Focus();
			}
			else cmbHousehold.SelectedItem = null;
		}

		tbEnvelopeNumber.Clear();
	}

	private void cmbHousehold_TextChanged(object sender, EventArgs e)
	{
		groupBox2.Enabled = cmbHousehold.SelectedIndex >= 0;
	}

	private void tbAmount_Leave(object sender, EventArgs e) => ValidateAmount(sender as TextBox, out _);

	private async void tbAmount_KeyUp(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Enter)
		{
			bool submit;

			if (cmbType.SelectedItem is ContributionType type)
			{
				if (type == ContributionType.Check && string.IsNullOrWhiteSpace(tbCheck.Text))
				{
					tbCheck.Clear();
					tbCheck.Focus();

					submit = false;
				}
				else submit = true;
			}
			else submit = true;

			if (submit) await SubmitAsync();
		}
	}

	private static void ValidateAmount(TextBox? tb, out decimal amount)
	{
		if (tb is not null)
		{
			var provider = CultureInfo.CurrentCulture;
			const NumberStyles style = NumberStyles.Currency;

			if (decimal.TryParse(tb.Text, provider, out amount))
			{
				tb.Text = amount.ToString("C", provider);
			}
			else if (decimal.TryParse(tb.Text, style, provider, out amount))
			{
				tb.Text = amount.ToString("C", provider);
			}
			else tb.Clear();
		}
		else amount = 0;
	}

	private void tbCheck_TextChanged(object sender, EventArgs e)
	{
		if (!string.IsNullOrWhiteSpace(tbCheck.Text))
		{
			cmbType.SelectedItem = ContributionType.Check;
		}
	}

	private async void tbCheck_KeyUp(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Enter) await SubmitAsync();
	}

	private async void btnSubmit_Click(object sender, EventArgs e) => await SubmitAsync();

	private async Task SubmitAsync()
	{
		Contribution? entity = null;

		if (cmbHousehold.SelectedItem is Household h)
		{
			ValidateAmount(tbAmount, out decimal amount);

			if (amount > 0)
			{
				if (cmbType.SelectedItem is ContributionType type)
				{
					if (cmbAccount.SelectedValue is int account)
					{
						entity = new Contribution
						{
							Household = h,
							Amount = amount,
							CheckNumber = !string.IsNullOrWhiteSpace(tbCheck.Text) ? tbCheck.Text.Trim() : null,
							Type = type,
							Account = account,
						};
					}
					else cmbAccount.Focus();
				}
				else cmbType.Focus();
			}
			else tbAmount.Focus();
		}
		else tbEnvelopeNumber.Focus();

		if (entity is not null)
		{
			try
			{
				Enabled = false;

				_context.Contributions.Add(entity);
				_contributions.Add(entity);

				await _context.SaveChangesAsync();

				tbEnvelopeNumber.Clear();
				cmbHousehold.SelectedItem = null;
				tbAmount.Clear();
				tbCheck.Clear();

				tbEnvelopeNumber.Focus();
			}
			finally
			{
				Enabled = true;
			}
		}
	}

	private void contextMenuStrip1_Opening(object sender, CancelEventArgs e)
	{
		var cursor = dataGridView1.PointToClient(Cursor.Position);
		var hit = dataGridView1.HitTest(cursor.X, cursor.Y);

		if (hit.RowIndex >= 0 && hit.RowIndex < dataGridView1.Rows.Count)
		{
			dataGridView1.ClearSelection();

			var row = dataGridView1.Rows[hit.RowIndex];
			row.Selected = true;

			if (row.DataBoundItem is Contribution c)
			{
				btnVoid.Text = c.Active ? "Void" : "Re-enable";
			}
			else e.Cancel = true;
		}
		else e.Cancel = true;
	}

	private async void btnVoid_Click(object sender, EventArgs e)
	{
		if (dataGridView1.SelectedRows.Count == 1)
		{
			var row = dataGridView1.SelectedRows[0];

			if (row.DataBoundItem is Contribution c)
			{
				try
				{
					Enabled = false;

					c.Active = !c.Active;

					await _context.SaveChangesAsync();
				}
				finally
				{
					Enabled = true;
				}
			}
		}
	}
}
