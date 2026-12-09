using Microsoft.Data.SqlClient;
using System.Configuration;

namespace StudentRecords;

public partial class MainForm : Form
{
    private readonly StudentRepository _repo;

    public MainForm()
    {
        InitializeComponent();
        string cs = ConfigurationManager.ConnectionStrings["StudentDB"].ConnectionString;
        _repo = new StudentRepository(cs);
    }

    private void MainForm_Load(object? sender, EventArgs e) => LoadStudents();

    private void LoadStudents()
    {
        try
        {
            dgvStudents.DataSource = _repo.GetAll();
        }
        catch (SqlException ex)
        {
            ShowDbError(ex);
        }
    }

    private void ShowDbError(Exception ex)
    {
        MessageBox.Show(
            "The database is unavailable. Please try again later.\n\nDetails: " + ex.Message,
            "Database error");
    }

    private void ClearInputs()
    {
        txtName.Clear();
        txtGrade.Clear();
        txtName.Focus();
    }

    private int? GetSelectedId()
    {
        if (dgvStudents.CurrentRow?.DataBoundItem is Student s) return s.Id;
        return null;
    }

    private void dgvStudents_SelectionChanged(object? sender, EventArgs e)
    {
        if (dgvStudents.CurrentRow?.DataBoundItem is Student s)
        {
            txtName.Text = s.Name;
            txtGrade.Text = s.Grade.ToString();
        }
    }

    private void btnAdd_Click(object? sender, EventArgs e)
    {
        if (!int.TryParse(txtGrade.Text.Trim(), out int grade))
        {
            MessageBox.Show("Grade must be a whole number.", "Invalid input");
            return;
        }
        try
        {
            _repo.Add(new Student { Name = txtName.Text, Grade = grade });
            LoadStudents();
            ClearInputs();
        }
        catch (ArgumentException ex)
        {
            MessageBox.Show(ex.Message, "Invalid input");
        }
        catch (SqlException ex)
        {
            ShowDbError(ex);
        }
        catch (Exception ex)
        {
            MessageBox.Show("Unexpected error: " + ex.Message, "Error");
        }
    }

    private void btnUpdate_Click(object? sender, EventArgs e)
    {
        int? id = GetSelectedId();
        if (id == null)
        {
            MessageBox.Show("Select a record first.");
            return;
        }
        if (!int.TryParse(txtGrade.Text.Trim(), out int grade))
        {
            MessageBox.Show("Grade must be a whole number.", "Invalid input");
            return;
        }
        try
        {
            var student = new Student(id.Value, txtName.Text, grade);
            if (!_repo.Update(student))
                MessageBox.Show("Record was not found.");
            LoadStudents();
        }
        catch (ArgumentException ex)
        {
            MessageBox.Show(ex.Message, "Invalid input");
        }
        catch (SqlException ex)
        {
            ShowDbError(ex);
        }
        catch (Exception ex)
        {
            MessageBox.Show("Unexpected error: " + ex.Message, "Error");
        }
    }

    private void btnDelete_Click(object? sender, EventArgs e)
    {
        int? id = GetSelectedId();
        if (id == null)
        {
            MessageBox.Show("Select a record first.");
            return;
        }
        if (MessageBox.Show("Delete this record?", "Confirm", MessageBoxButtons.YesNo) != DialogResult.Yes)
            return;
        try
        {
            if (!_repo.Delete(id.Value))
                MessageBox.Show("Record was not found.");
            LoadStudents();
            ClearInputs();
        }
        catch (SqlException ex)
        {
            ShowDbError(ex);
        }
        catch (Exception ex)
        {
            MessageBox.Show("Unexpected error: " + ex.Message, "Error");
        }
    }
}