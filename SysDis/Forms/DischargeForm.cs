// Forms/DischargeForm.cs
using SysDis.Services;

namespace SysDis.Forms;

public class DischargeForm : Form {
   private readonly HospitalService _hospitalService;
   private readonly int _patientId;

   private readonly TableLayoutPanel _layout = new();
   private readonly TextBox _txtEpicrisis = new();
   private readonly Button _btnDischarge = new();

   public DischargeForm(HospitalService hospitalService, int patientId) {
      _hospitalService = hospitalService;
      _patientId = patientId;
      InitializeComponentCustom();
      _ = LoadEpicrisisAsync();
   }

   private void InitializeComponentCustom() {
      Text = "Управление стационаром — Выписка пациента";
      Width = 650;
      Height = 500;
      StartPosition = FormStartPosition.CenterParent;
      FormBorderStyle = FormBorderStyle.FixedDialog;
      MaximizeBox = false;
      MinimizeBox = false;
      Padding = new Padding(16); // Внешний отступ для всего окна

      _layout.Dock = DockStyle.Fill;
      _layout.RowCount = 2;
      _layout.ColumnCount = 1;
      _layout.RowStyles.Add(new RowStyle(SizeType.Percent, 85F));
      _layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F)); // Фиксированная высота для нижней панели с кнопкой

      // Настройка текстовой области для предпросмотра эпикриза
      _txtEpicrisis.Dock = DockStyle.Fill;
      _txtEpicrisis.Multiline = true;
      _txtEpicrisis.ReadOnly = true;
      _txtEpicrisis.ScrollBars = ScrollBars.Vertical;
      _txtEpicrisis.BackColor = Color.FromArgb(250, 250, 250); // Мягкий фон для чтения документа
      _txtEpicrisis.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
      _txtEpicrisis.BorderStyle = BorderStyle.Fixed3D;
      _layout.Controls.Add(_txtEpicrisis, 0, 0);

      // Настройка кнопки выписки
      _btnDischarge.Text = "Подтвердить выписку и сохранить эпикриз";
      _btnDischarge.AutoSize = true;
      _btnDischarge.Height = 36;
      _btnDischarge.Padding = new Padding(12, 0, 12, 0);
      _btnDischarge.Margin = new Padding(0, 12, 0, 0); // Отступ сверху от текстового поля
      _btnDischarge.Click += async (s, e) => await DischargePatientAsync();

      _layout.Controls.Add(_btnDischarge, 0, 1);

      Controls.Add(_layout);
   }

   private async Task LoadEpicrisisAsync() {
      try {
         var epicrisis = await _hospitalService.GenerateEpicrisisAsync(_patientId);
         _txtEpicrisis.Text = epicrisis;
      }
      catch (Exception ex) {
         MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
      }
   }

   private async Task DischargePatientAsync() {
      try {
         await _hospitalService.GenerateEpicrisisAsync(_patientId);
         MessageBox.Show("Пациент успешно выписан. Эпикриз сохранен в базе данных.", "Выписка", MessageBoxButtons.OK, MessageBoxIcon.Information);
         DialogResult = DialogResult.OK;
         Close();
      }
      catch (Exception ex) {
         MessageBox.Show($"Ошибка при выписке: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
      }
   }
}