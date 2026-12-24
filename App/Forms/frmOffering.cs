using System.Globalization;
using DataCommon.Enums;
using DataCommon.Models;
using Microsoft.EntityFrameworkCore;

namespace MOM.Forms;

public partial class frmOffering : Form
{
	private readonly AppContext _context;
	private List<Household> _households = [];
	private Dictionary<string, Household> _map = [];

	public frmOffering(AppContext context)
	{
		_context = context;

		InitializeComponent();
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
				tbCheck.Focus();
			}
			else cmbHousehold.SelectedItem = null;
		}

		tbEnvelopeNumber.Clear();
	}

	private void cmbHousehold_SelectedIndexChanged(object sender, EventArgs e)
	{
		groupBox2.Enabled = cmbHousehold.SelectedItem is not null;
	}

	private void tbAmount_Leave(object sender, EventArgs e) => ValidateAmount(sender as TextBox);

	private void tbAmount_KeyUp(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Enter)
		{
			ValidateAmount(sender as TextBox);
		}
	}

	private static void ValidateAmount(TextBox? tb)
	{
		if (tb is not null)
		{
			var provider = CultureInfo.CurrentCulture;
			const NumberStyles style = NumberStyles.Currency;

			if (decimal.TryParse(tb.Text, provider, out decimal amount))
			{
				tb.Text = amount.ToString("C", provider);
			}
			else if (decimal.TryParse(tb.Text, style, provider, out amount))
			{
				tb.Text = amount.ToString("C", provider);
			}
			else tb.Clear();
		}
	}

	private void tbCheck_TextChanged(object sender, EventArgs e)
	{
		if (!string.IsNullOrWhiteSpace(tbCheck.Text))
		{
			cmbType.SelectedItem = ContributionType.Check;
		}
	}
}
