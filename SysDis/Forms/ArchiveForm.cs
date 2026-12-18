// Forms/ArchiveForm.cs
using SysDis.Models;
using SysDis.Services;

namespace SysDis.Forms;

public class ArchiveForm : Form {
   private readonly HospitalService _hospitalService;
   private readonly TableLayoutPanel _layout = new();
   private readonly DataGridView _dgvArchive = new();
   private readonly TextBox _txtDetails = new();

   public ArchiveForm(HospitalService hospitalService) {
      _hospitalService = hospitalService;
      InitializeComponentCustom();
      _ = LoadArchiveAsync();
   }

   private void InitializeComponentCustom() {
      Text = "Архив выписанных пациентов и эпикризов";
      Width = 950;
      Height = 600;
      StartPosition = FormStartPosition.CenterParent;
      Padding = new Padding(12); // Внешний отступ для всего окна

      _layout.Dock = DockStyle.Fill;
      _layout.RowCount = 2;
      _layout.ColumnCount = 1;
      _layout.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
      _layout.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));

      // Настройка таблицы архива
      _dgvArchive.Dock = DockStyle.Fill;
      _dgvArchive.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
      _dgvArchive.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
      _dgvArchive.MultiSelect = false;
      _dgvArchive.ReadOnly = true;
      _dgvArchive.RowHeadersVisible = false; // Скрываем служебную левую колонку
      _dgvArchive.BackgroundColor = SystemColors.Window;
      _dgvArchive.BorderStyle = BorderStyle.Fixed3D;
      _dgvArchive.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 245, 245); // Зебра
      _dgvArchive.SelectionChanged += DgvArchive_SelectionChanged;
      _layout.Controls.Add(_dgvArchive, 0, 0);

      // Настройка текстовой области для деталей эпикриза
      _txtDetails.Dock = DockStyle.Fill;
      _txtDetails.Multiline = true;
      _txtDetails.ReadOnly = true;
      _txtDetails.ScrollBars = ScrollBars.Vertical;
      _txtDetails.BackColor = Color.FromArgb(250, 250, 250); // Мягкий фон для чтения документа
      _txtDetails.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
      _txtDetails.BorderStyle = BorderStyle.Fixed3D;

      // Добавляем отступ сверху для разделения таблицы и текстового блока
      _txtDetails.Margin = new Padding(0, 10, 0, 0);

      _layout.Controls.Add(_txtDetails, 0, 1);

      Controls.Add(_layout);
   }

   private async Task LoadArchiveAsync() {
      try {
         var data = await _hospitalService.GetArchivedEpicrisesAsync();
         _dgvArchive.DataSource = data;

         // Красивые и понятные заголовки для колонок
         if (_dgvArchive.Columns["PatientId"] != null)
            _dgvArchive.Columns["PatientId"].HeaderText = "ID";
         if (_dgvArchive.Columns["PatientFullName"] != null)
            _dgvArchive.Columns["PatientFullName"].HeaderText = "ФИО Пациента";
         if (_dgvArchive.Columns["Department"] != null)
            _dgvArchive.Columns["Department"].HeaderText = "Отделение";
         if (_dgvArchive.Columns["AdmissionDate"] != null)
            _dgvArchive.Columns["AdmissionDate"].HeaderText = "Дата поступления";
         if (_dgvArchive.Columns["DischargeDate"] != null)
            _dgvArchive.Columns["DischargeDate"].HeaderText = "Дата выписки";
         if (_dgvArchive.Columns["EpicrisisText"] != null)
            _dgvArchive.Columns["EpicrisisText"].HeaderText = "Эпикриз (кратко)";
      }
      catch (Exception ex) {
         MessageBox.Show($"Ошибка загрузки архива: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
      }
   }

   private void DgvArchive_SelectionChanged(object? sender, EventArgs e) {
      if (_dgvArchive.SelectedRows.Count > 0 && _dgvArchive.SelectedRows[0].DataBoundItem is ArchivedEpicrisisDto dto) {
         _txtDetails.Text = dto.EpicrisisText;
      }
   }
}