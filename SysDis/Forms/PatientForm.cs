// Forms/PatientForm.cs
using SysDis.Models;

namespace SysDis.Forms;

public class PatientForm : Form {
   private readonly TableLayoutPanel _layout = new();
   private readonly TextBox _txtFullName = new();
   private readonly ComboBox _cmbDepartment = new();
   private readonly TextBox _txtDiagnosis = new();
   private readonly Button _btnSave = new();

   public Patient? CreatedPatient { get; private set; }
   public string InitialDiagnosis { get; private set; } = string.Empty;

   public PatientForm() {
      InitializeComponentCustom();
   }

   private void InitializeComponentCustom() {
      Text = "Госпитализация пациента";
      StartPosition = FormStartPosition.CenterParent;
      FormBorderStyle = FormBorderStyle.FixedDialog;
      MaximizeBox = false;
      MinimizeBox = false;

      AutoSize = true;
      AutoSizeMode = AutoSizeMode.GrowAndShrink;
      Padding = new Padding(20);

      _layout.AutoSize = true;
      _layout.AutoSizeMode = AutoSizeMode.GrowAndShrink;
      _layout.ColumnCount = 2;
      _layout.RowCount = 4;
      _layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120F));
      _layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 320F));

      _layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
      _layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
      _layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
      _layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));

      // Раздельные отступы для меток (с отступом слева) и полей ввода
      var labelMargin = new Padding(4, 8, 12, 8);
      var fieldMargin = new Padding(0, 8, 0, 8);

      var lblFullName = new Label { Text = "ФИО:", Anchor = AnchorStyles.Left, AutoSize = true, Margin = labelMargin };
      _txtFullName.Dock = DockStyle.Fill;
      _txtFullName.Margin = fieldMargin;

      var lblDepartment = new Label { Text = "Отделение:", Anchor = AnchorStyles.Left, AutoSize = true, Margin = labelMargin };
      _cmbDepartment.Dock = DockStyle.Fill;
      _cmbDepartment.Margin = fieldMargin;
      _cmbDepartment.DropDownStyle = ComboBoxStyle.DropDownList;
      _cmbDepartment.Items.AddRange(["Кардиология", "Хирургия", "Неврология"]);
      _cmbDepartment.SelectedIndex = 0;

      var lblDiagnosis = new Label { Text = "Диагноз:", Anchor = AnchorStyles.Left, AutoSize = true, Margin = labelMargin };
      _txtDiagnosis.Dock = DockStyle.Fill;
      _txtDiagnosis.Margin = fieldMargin;

      _btnSave.Text = "Сохранить";
      _btnSave.Anchor = AnchorStyles.Right;
      _btnSave.AutoSize = true;
      _btnSave.Height = 34;
      _btnSave.Width = 120;
      _btnSave.Margin = new Padding(0, 16, 0, 0);
      _btnSave.Click += BtnSave_Click;

      _layout.Controls.Add(lblFullName, 0, 0);
      _layout.Controls.Add(_txtFullName, 1, 0);

      _layout.Controls.Add(lblDepartment, 0, 1);
      _layout.Controls.Add(_cmbDepartment, 1, 1);

      _layout.Controls.Add(lblDiagnosis, 0, 2);
      _layout.Controls.Add(_txtDiagnosis, 1, 2);

      _layout.Controls.Add(_btnSave, 1, 3);

      Controls.Add(_layout);
   }

   private void BtnSave_Click(object? sender, EventArgs e) {
      if (string.IsNullOrWhiteSpace(_txtFullName.Text) || string.IsNullOrWhiteSpace(_txtDiagnosis.Text)) {
         MessageBox.Show("Заполните все поля.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
         return;
      }

      CreatedPatient = new Patient
      {
         FullName = _txtFullName.Text.Trim(),
         Department = _cmbDepartment.SelectedItem?.ToString() ?? "Общее"
      };
      InitialDiagnosis = _txtDiagnosis.Text.Trim();

      DialogResult = DialogResult.OK;
      Close();
   }
}