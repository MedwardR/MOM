using System.ComponentModel;
using DataCommon.Models;
using Microsoft.EntityFrameworkCore;
using MOM.Services;

namespace MOM.Forms;

public partial class frmContributions : Form
{
	private readonly AppContextFactory _factory;
	private readonly AppContext _context;
	private List<Contribution> _contributions = [];

	public frmContributions(AppContextFactory factory)
	{
		_factory = factory;
		_context = factory.CreateDbContext();

		InitializeComponent();
	}

	private async void frmContributions_Load(object sender, EventArgs e)
	{
		int minYear;

		if (await _context.Contributions.AnyAsync())
		{
			minYear = await _context.Contributions.MinAsync(c => c.CreatedAt.Year);
		}
		else minYear = DateTime.Now.Year;

		var years = Enumerable.Range(minYear, DateTime.Now.Year - minYear + 1);

		cmbYear.DataSource = years.ToArray();
		cmbYear.SelectedItem = DateTime.Now.Year;

		var accounts = await _context.ContributionAccounts
			.Where(a => a.Active)
			.ToListAsync();

		cmbAccount.DataSource = accounts;
		cmbAccount.ValueMember = nameof(ContributionAccount.Id);
		cmbAccount.DisplayMember = nameof(ContributionAccount.Name);
		cmbAccount.SelectedValue = DateTime.Now.Month;

		await LoadContributionsAsync().ConfigureAwait(false);
	}

	private async void frmContributions_Activated(object sender, EventArgs e)
	{
		await LoadContributionsAsync().ConfigureAwait(false);
	}

	private async Task LoadContributionsAsync()
	{
		if (cmbYear.SelectedItem is int year && cmbAccount.SelectedItem is ContributionAccount account)
		{
			_contributions = await _context.Contributions
				.Where(c => c.CreatedAt.Year == year && c.AccountId == account.Id)
				.ToListAsync();

			bsContributions.DataSource = _contributions;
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

	private void llOfferingEntry_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
	{
		var context = _factory.CreateDbContext();
		var frm = new frmOfferingEntry(context);
		frm.Disposed += (_, _) => context.Dispose();
		frm.Show();
	}
}
