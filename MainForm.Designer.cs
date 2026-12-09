namespace StudentRecords;

partial class MainForm
{
    private System.ComponentModel.IContainer? components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null)
            components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        lblName = new Label();
        txtName = new TextBox();
        lblGrade = new Label();
        txtGrade = new TextBox();
        btnAdd = new Button();
        btnUpdate = new Button();
        btnDelete = new Button();
        dgvStudents = new DataGridView();
        ((System.ComponentModel.ISupportInitialize)dgvStudents).BeginInit();
        SuspendLayout();

        lblName.AutoSize = true;
        lblName.Location = new Point(20, 23);
        lblName.Name = "lblName";
        lblName.Text = "Name:";

        txtName.Location = new Point(90, 20);
        txtName.Name = "txtName";
        txtName.Size = new Size(220, 23);

        lblGrade.AutoSize = true;
        lblGrade.Location = new Point(20, 58);
        lblGrade.Name = "lblGrade";
        lblGrade.Text = "Grade:";

        txtGrade.Location = new Point(90, 55);
        txtGrade.Name = "txtGrade";
        txtGrade.Size = new Size(220, 23);

        btnAdd.Location = new Point(340, 18);
        btnAdd.Name = "btnAdd";
        btnAdd.Size = new Size(90, 28);
        btnAdd.Text = "Add";
        btnAdd.Click += btnAdd_Click;

        btnUpdate.Location = new Point(340, 53);
        btnUpdate.Name = "btnUpdate";
        btnUpdate.Size = new Size(90, 28);
        btnUpdate.Text = "Update";
        btnUpdate.Click += btnUpdate_Click;

        btnDelete.Location = new Point(340, 88);
        btnDelete.Name = "btnDelete";
        btnDelete.Size = new Size(90, 28);
        btnDelete.Text = "Delete";
        btnDelete.Click += btnDelete_Click;

        dgvStudents.AllowUserToAddRows = false;
        dgvStudents.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        dgvStudents.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvStudents.Location = new Point(20, 130);
        dgvStudents.MultiSelect = false;
        dgvStudents.Name = "dgvStudents";
        dgvStudents.ReadOnly = true;
        dgvStudents.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvStudents.Size = new Size(540, 250);
        dgvStudents.SelectionChanged += dgvStudents_SelectionChanged;

        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(580, 400);
        Controls.Add(lblName);
        Controls.Add(txtName);
        Controls.Add(lblGrade);
        Controls.Add(txtGrade);
        Controls.Add(btnAdd);
        Controls.Add(btnUpdate);
        Controls.Add(btnDelete);
        Controls.Add(dgvStudents);
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Student Records";
        Load += MainForm_Load;
        ((System.ComponentModel.ISupportInitialize)dgvStudents).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    private Label lblName;
    private TextBox txtName;
    private Label lblGrade;
    private TextBox txtGrade;
    private Button btnAdd;
    private Button btnUpdate;
    private Button btnDelete;
    private DataGridView dgvStudents;
}