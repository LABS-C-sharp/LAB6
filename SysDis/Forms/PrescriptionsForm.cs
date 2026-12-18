using SysDis.Models;
using SysDis.Services;

namespace SysDis.Forms;

public class PrescriptionsForm : Form {
   private readonly HospitalService _hospitalService;
   private readonly int _patientId;

   private readonly TableLayoutPanel _layout = new();
   private readonly DataGridView _dgvPrescriptions = new();
   private readonly FlowLayoutPanel _panelControls = new();

   private readonly ComboBox _cmbDoctor = new();
   private readonly ComboBox _cmbCategory = new();
   private readonly TextBox _txtName = new();
   private readonly NumericUpDown _nudValue = new();
   private readonly NumericUpDown _nudDays = new();
   private readonly Button _btnAdd = new();

   public PrescriptionsForm(HospitalService hospitalService, int patientId) {
      _hospitalService = hospitalService;
      _patientId = patientId;
      InitializeComponentCustom();
      _ = LoadInitialDataAsync();
   }

   private void InitializeComponentCustom() {
      Text = "Врачебные назначения";
      Width = 950;
      Height = 500;
      StartPosition = FormStartPosition.CenterParent;
      Padding = new Padding(12); 

      _layout.Dock = DockStyle.Fill;
      _layout.RowCount = 2;
      _layout.ColumnCount = 1;
      _layout.RowStyles.Add(new RowStyle(SizeType.Percent, 80F));
      _layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 60F)); 

      
      _dgvPrescriptions.Dock = DockStyle.Fill;
      _dgvPrescriptions.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
      _dgvPrescriptions.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
      _dgvPrescriptions.MultiSelect = false;
      _dgvPrescriptions.RowHeadersVisible = false; 
      _dgvPrescriptions.BackgroundColor = SystemColors.Window;
      _dgvPrescriptions.BorderStyle = BorderStyle.Fixed3D;
      _dgvPrescriptions.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 245, 245); 
      _dgvPrescriptions.CellContentClick += DgvPrescriptions_CellContentClick;
      _layout.Controls.Add(_dgvPrescriptions, 0, 0);

      
      _panelControls.Dock = DockStyle.Fill;
      _panelControls.FlowDirection = FlowDirection.LeftToRight;
      _panelControls.WrapContents = false;
      _panelControls.Padding = new Padding(0, 10, 0, 0); 

      int controlHeight = 32;
      var controlMargin = new Padding(0, 0, 8, 0);

      _cmbDoctor.Width = 150;
      _cmbDoctor.Height = controlHeight;
      _cmbDoctor.DisplayMember = "FullName";
      _cmbDoctor.ValueMember = "Id";
      _cmbDoctor.DropDownStyle = ComboBoxStyle.DropDownList;
      _cmbDoctor.Margin = controlMargin;

      _cmbCategory.Width = 130;
      _cmbCategory.Height = controlHeight;
      _cmbCategory.Items.AddRange(["Таблетки", "Инъекции", "Диагностическая", "Профилактическая"]);
      _cmbCategory.SelectedIndex = 0;
      _cmbCategory.DropDownStyle = ComboBoxStyle.DropDownList;
      _cmbCategory.Margin = controlMargin;
      _cmbCategory.SelectedIndexChanged += (s, e) => UpdateInputControls();

      _txtName.Width = 150;
      _txtName.Height = controlHeight;
      _txtName.PlaceholderText = "Название";
      _txtName.Margin = controlMargin;

      _nudValue.Width = 70;
      _nudValue.Height = controlHeight;
      _nudValue.Minimum = 1;
      _nudValue.Maximum = 1000;
      _nudValue.Value = 1;
      _nudValue.Margin = controlMargin;

      _nudDays.Width = 70;
      _nudDays.Height = controlHeight;
      _nudDays.Minimum = 1;
      _nudDays.Maximum = 90;
      _nudDays.Value = 7;
      _nudDays.Margin = controlMargin;

      _btnAdd.Text = "Добавить";
      _btnAdd.AutoSize = false;
      _btnAdd.Width = 100;
      _btnAdd.Height = controlHeight;
      _btnAdd.Margin = new Padding(4, 0, 0, 0);
      _btnAdd.Click += async (s, e) => await AddPrescriptionAsync();

      _panelControls.Controls.Add(_cmbDoctor);
      _panelControls.Controls.Add(_cmbCategory);
      _panelControls.Controls.Add(_txtName);
      _panelControls.Controls.Add(_nudValue);
      _panelControls.Controls.Add(_nudDays);
      _panelControls.Controls.Add(_btnAdd);

      _layout.Controls.Add(_panelControls, 0, 1);
      Controls.Add(_layout);

      UpdateInputControls();
   }

   private void UpdateInputControls() {
      int index = _cmbCategory.SelectedIndex;

      _nudDays.Visible = (index == 0);
      _nudValue.Visible = (index == 0 || index == 1);

      _txtName.PlaceholderText = index switch
      {
         0 => "Препарат (табл.)",
         1 => "Препарат (инъекц.)",
         2 => "Диагностика",
         _ => "Процедура"
      };
   }

   private async Task LoadInitialDataAsync() {
      try {
         var doctors = await _hospitalService.GetDoctorsAsync();
         _cmbDoctor.DataSource = doctors;
         await LoadPrescriptionsAsync();
      }
      catch (Exception ex) {
         MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
      }
   }

   private async Task LoadPrescriptionsAsync() {
      var data = await _hospitalService.GetPatientPrescriptionsDtoAsync(_patientId);
      _dgvPrescriptions.DataSource = data;

      // Красивые русскоязычные заголовки колонок
      if (_dgvPrescriptions.Columns["Id"] != null)
         _dgvPrescriptions.Columns["Id"].HeaderText = "ID";
      if (_dgvPrescriptions.Columns["DoctorFullName"] != null)
         _dgvPrescriptions.Columns["DoctorFullName"].HeaderText = "Врач";
      if (_dgvPrescriptions.Columns["Category"] != null)
         _dgvPrescriptions.Columns["Category"].HeaderText = "Категория";
      if (_dgvPrescriptions.Columns["Name"] != null)
         _dgvPrescriptions.Columns["Name"].HeaderText = "Назначение";
      if (_dgvPrescriptions.Columns["Details"] != null)
         _dgvPrescriptions.Columns["Details"].HeaderText = "Детали";
      if (_dgvPrescriptions.Columns["IsExecuted"] != null)
         _dgvPrescriptions.Columns["IsExecuted"].HeaderText = "Выполнено";
      if (_dgvPrescriptions.Columns["CreatedAt"] != null)
         _dgvPrescriptions.Columns["CreatedAt"].HeaderText = "Дата создания";

      // Защищаем всю таблицу от редактирования текста, разрешая кликать только чекбокс
      foreach (DataGridViewColumn col in _dgvPrescriptions.Columns) {
         col.ReadOnly = true;
      }
      if (_dgvPrescriptions.Columns["IsExecuted"] != null) {
         _dgvPrescriptions.Columns["IsExecuted"].ReadOnly = false;
      }
   }

   private async Task AddPrescriptionAsync() {
      if (string.IsNullOrWhiteSpace(_txtName.Text) || _cmbDoctor.SelectedItem is not Doctor selectedDoctor)
         return;

      Prescription prescription = _cmbCategory.SelectedIndex switch
      {
         0 => new MedicationPrescription
         {
            PatientId = _patientId,
            DoctorId = selectedDoctor.Id,
            MedicationName = _txtName.Text,
            IsInjection = false,
            TabletDosage = _nudValue.Value,
            DaysCount = (int)_nudDays.Value
         },
         1 => new MedicationPrescription
         {
            PatientId = _patientId,
            DoctorId = selectedDoctor.Id,
            MedicationName = _txtName.Text,
            IsInjection = true,
            InjectionQuantity = (int)_nudValue.Value
         },
         2 => new ProcedurePrescription
         {
            PatientId = _patientId,
            DoctorId = selectedDoctor.Id,
            ProcedureName = _txtName.Text,
            Category = "Диагностическая"
         },
         _ => new ProcedurePrescription
         {
            PatientId = _patientId,
            DoctorId = selectedDoctor.Id,
            ProcedureName = _txtName.Text,
            Category = "Профилактическая"
         }
      };

      await _hospitalService.AddPrescriptionAsync(prescription);
      _txtName.Clear();
      await LoadPrescriptionsAsync();
   }

   private async void DgvPrescriptions_CellContentClick(object? sender, DataGridViewCellEventArgs e) {
      if (e.RowIndex >= 0 && _dgvPrescriptions.Columns[e.ColumnIndex].Name == "IsExecuted") {
         _dgvPrescriptions.EndEdit();
         if (_dgvPrescriptions.Rows[e.RowIndex].DataBoundItem is PrescriptionDto dto) {
            await _hospitalService.UpdatePrescriptionExecutionAsync(dto.Id, dto.Category.Contains("Медикаментозное"), dto.IsExecuted);
         }
      }
   }
}