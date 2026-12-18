// Forms/MainForm.cs
using SysDis.Models;
using SysDis.Services;

namespace SysDis.Forms;

public partial class MainForm : Form {
   private readonly HospitalService _hospitalService;
   private readonly TableLayoutPanel _layout = new();
   private readonly DataGridView _dgvPatients = new();
   private readonly FlowLayoutPanel _panelButtons = new();
   private readonly Button _btnAddPatient = new();
   private readonly Button _btnRefresh = new();
   private readonly Button _btnDischarge = new();
   private readonly Button _btnArchive = new();

   public MainForm(HospitalService hospitalService) {
      _hospitalService = hospitalService;
      InitializeComponentCustom();
      _ = LoadDataAsync();
   }

   private void InitializeComponentCustom() {
      Text = "Система управления больницей — Главная";
      Width = 1000;
      Height = 600;
      StartPosition = FormStartPosition.CenterScreen;
      Padding = new Padding(10); // Внешний отступ от границ окна

      _layout.Dock = DockStyle.Fill;
      _layout.ColumnCount = 1;
      _layout.RowCount = 2;
      _layout.RowStyles.Add(new RowStyle(SizeType.Percent, 87F));
      _layout.RowStyles.Add(new RowStyle(SizeType.Percent, 13F));

      // Настройка таблицы пациентов
      _dgvPatients.Dock = DockStyle.Fill;
      _dgvPatients.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
      _dgvPatients.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
      _dgvPatients.MultiSelect = false;
      _dgvPatients.ReadOnly = true;
      _dgvPatients.RowHeadersVisible = false; // Скрываем служебную левую колонку
      _dgvPatients.BackgroundColor = SystemColors.Window;
      _dgvPatients.BorderStyle = BorderStyle.Fixed3D;
      _dgvPatients.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 245, 245); // Эффект «зебры»
      _layout.Controls.Add(_dgvPatients, 0, 0);

      // Настройка панели кнопок
      _panelButtons.Dock = DockStyle.Fill;
      _panelButtons.FlowDirection = FlowDirection.LeftToRight;
      _panelButtons.WrapContents = true;
      _panelButtons.Padding = new Padding(0, 8, 0, 0);

      _btnAddPatient.Text = "Госпитализировать пациента";
      _btnAddPatient.AutoSize = true;
      _btnAddPatient.Height = 32;
      _btnAddPatient.Click += BtnAddPatient_Click;

      _btnRefresh.Text = "Обновить";
      _btnRefresh.AutoSize = true;
      _btnRefresh.Height = 32;
      _btnRefresh.Click += async (s, e) => await LoadDataAsync();

      _btnDischarge.Text = "Выписать пациента";
      _btnDischarge.AutoSize = true;
      _btnDischarge.Height = 32;
      _btnDischarge.Click += BtnDischarge_Click;

      _btnArchive.Text = "Архив эпикризов";
      _btnArchive.AutoSize = true;
      _btnArchive.Height = 32;
      _btnArchive.Click += (s, e) => new ArchiveForm(_hospitalService).ShowDialog();
      // Настройка панели кнопок
      _panelButtons.AutoSize = true;
      _panelButtons.AutoSizeMode = AutoSizeMode.GrowAndShrink;
      _panelButtons.FlowDirection = FlowDirection.LeftToRight;
      _panelButtons.WrapContents = false;

      // Добавляем все кнопки в панель управления
      _panelButtons.Controls.Add(_btnAddPatient);
      _panelButtons.Controls.Add(_btnRefresh);
      _panelButtons.Controls.Add(_btnDischarge);
      _panelButtons.Controls.Add(_btnArchive);

      // Размещаем панель по центру второй строки TableLayoutPanel
      _layout.Controls.Add(_panelButtons, 0, 1);
      _layout.SetCellPosition(_panelButtons, new TableLayoutPanelCellPosition(0, 1));

      // Выравниваем саму панель по центру ячейки таблицы (и по горизонтали, и по вертикали)
      _panelButtons.Anchor = AnchorStyles.Left;

      _panelButtons.Controls.Add(_btnAddPatient);
      _panelButtons.Controls.Add(_btnRefresh);
      _panelButtons.Controls.Add(_btnDischarge);
      _panelButtons.Controls.Add(_btnArchive);

      _layout.Controls.Add(_panelButtons, 0, 1);

      _dgvPatients.CellDoubleClick += async (s, e) => {
         if (e.RowIndex >= 0 && _dgvPatients.Rows[e.RowIndex].DataBoundItem is PatientDto patientDto) {
            using var form = new PrescriptionsForm(_hospitalService, patientDto.Id);
            form.ShowDialog(this);
         }
      };

      Controls.Add(_layout);
   }

   private void BtnDischarge_Click(object? sender, EventArgs e) {
      if (_dgvPatients.SelectedRows.Count > 0 && _dgvPatients.SelectedRows[0].DataBoundItem is PatientDto selectedPatient) {
         var dischargeForm = new DischargeForm(_hospitalService, selectedPatient.Id);
         if (dischargeForm.ShowDialog(this) == DialogResult.OK) {
            _ = LoadDataAsync();
         }
      }
      else {
         MessageBox.Show("Выберите пациента из списка для выписки.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
      }
   }

   private async Task LoadDataAsync() {
      try {
         var patients = await _hospitalService.GetActivePatientDtosAsync();
         _dgvPatients.DataSource = patients;
      }
      catch (Exception ex) {
         MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
      }
   }

   private async void BtnAddPatient_Click(object? sender, EventArgs e) {
      using var form = new PatientForm();
      if (form.ShowDialog(this) == DialogResult.OK && form.CreatedPatient != null) {
         try {
            await _hospitalService.AddPatientAsync(form.CreatedPatient, form.InitialDiagnosis);
            await LoadDataAsync();
         }
         catch (Exception ex) {
            MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
         }
      }
   }
}