using System;
using System.Linq;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;

namespace Assignment11._1
{
    public partial class Form1 : Form
    {
        readonly AppDbContext db = new AppDbContext();
        readonly BindingSource bs = new BindingSource();

        DataGridView dataGridView1;
        TextBox txtISBN, txtName, txtAuthor, txtDescription;
        Button btnAdd, btnUpdate, btnDelete, btnRefresh;

        public Form1()
        {
            InitializeComponent();
            BuildUi();
            LoadData();
        }

        void BuildUi()
        {
            Text = "Books Inventory (EF Core Code-First)";
            Width = 900; Height = 600;

            var formPanel = new TableLayoutPanel { Dock = DockStyle.Top, Height = 140, ColumnCount = 4, RowCount = 2, Padding = new Padding(10) };
            formPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 80));
            formPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            formPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 80));
            formPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));

            var lblISBN = new Label { Text = "ISBN", Dock = DockStyle.Fill, TextAlign = System.Drawing.ContentAlignment.MiddleLeft };
            var lblName = new Label { Text = "Name", Dock = DockStyle.Fill, TextAlign = System.Drawing.ContentAlignment.MiddleLeft };
            var lblAuthor = new Label { Text = "Author", Dock = DockStyle.Fill, TextAlign = System.Drawing.ContentAlignment.MiddleLeft };
            var lblDesc = new Label { Text = "Desc", Dock = DockStyle.Fill, TextAlign = System.Drawing.ContentAlignment.MiddleLeft };

            txtISBN = new TextBox { Dock = DockStyle.Fill };
            txtName = new TextBox { Dock = DockStyle.Fill };
            txtAuthor = new TextBox { Dock = DockStyle.Fill };
            txtDescription = new TextBox { Dock = DockStyle.Fill };

            formPanel.Controls.Add(lblISBN, 0, 0); formPanel.Controls.Add(txtISBN, 1, 0);
            formPanel.Controls.Add(lblAuthor, 2, 0); formPanel.Controls.Add(txtAuthor, 3, 0);
            formPanel.Controls.Add(lblName, 0, 1); formPanel.Controls.Add(txtName, 1, 1);
            formPanel.Controls.Add(lblDesc, 2, 1); formPanel.Controls.Add(txtDescription, 3, 1);

            dataGridView1 = new DataGridView
            {
                Dock = DockStyle.Fill,
                AutoGenerateColumns = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                ReadOnly = true
            };

            var btnPanel = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 50, FlowDirection = FlowDirection.LeftToRight, Padding = new Padding(10) };
            btnAdd = new Button { Text = "Add", Width = 100 };
            btnUpdate = new Button { Text = "Update", Width = 100 };
            btnDelete = new Button { Text = "Delete", Width = 100 };
            btnRefresh = new Button { Text = "Refresh", Width = 100 };
            btnPanel.Controls.AddRange(new Control[] { btnAdd, btnUpdate, btnDelete, btnRefresh });

            Controls.Add(dataGridView1);
            Controls.Add(btnPanel);
            Controls.Add(formPanel);

            btnAdd.Click += btnAdd_Click;
            btnUpdate.Click += btnUpdate_Click;
            btnDelete.Click += btnDelete_Click;
            btnRefresh.Click += (_, __) => LoadData();
            dataGridView1.SelectionChanged += dataGridView1_SelectionChanged;
        }

        void LoadData()
        {
            db.ChangeTracker.Clear();
            db.Books.Load();
            bs.DataSource = db.Books.Local.ToObservableCollection();
            dataGridView1.DataSource = bs;
        }

        void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtISBN.Text)) return;
            if (db.Books.Any(b => b.ISBN == txtISBN.Text)) { MessageBox.Show("ISBN already exists."); return; }

            db.Books.Add(new Book
            {
                ISBN = txtISBN.Text.Trim(),
                Name = txtName.Text.Trim(),
                Author = txtAuthor.Text.Trim(),
                Description = txtDescription.Text.Trim()
            });
            db.SaveChanges();
            LoadData();
            ClearInputs();
        }

        void btnUpdate_Click(object sender, EventArgs e)
        {
            if (bs.Current is Book b)
            {
                b.Name = txtName.Text.Trim();
                b.Author = txtAuthor.Text.Trim();
                b.Description = txtDescription.Text.Trim();
                db.SaveChanges();
                LoadData();
            }
        }

        void btnDelete_Click(object sender, EventArgs e)
        {
            if (bs.Current is Book b)
            {
                db.Books.Remove(b);
                db.SaveChanges();
                LoadData();
                ClearInputs();
            }
        }

        void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            if (bs.Current is Book b)
            {
                txtISBN.Text = b.ISBN;
                txtName.Text = b.Name;
                txtAuthor.Text = b.Author;
                txtDescription.Text = b.Description;
            }
        }

        void ClearInputs()
        {
            txtISBN.Clear();
            txtName.Clear();
            txtAuthor.Clear();
            txtDescription.Clear();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            db.Dispose();
            base.OnFormClosed(e);
        }
    }
}
