using ObjectOrientedPractics.Model.Enums;
using System;
using System.Windows.Forms;

namespace ObjectOrientedPractics.View.Forms
{
    /// <summary>
    /// Диалоговое окно для выбора категории новой процентной скидки.
    /// </summary>
    public partial class AddDiscountForm : Form
    {
        /// <summary>
        /// Возвращает выбранную категорию товара для скидки.
        /// </summary>
        public Category SelectedCategory { get; private set; }

        /// <summary>
        /// Создает экземпляр формы <see cref="AddDiscountForm"/>.
        /// </summary>
        public AddDiscountForm()
        {
            InitializeComponent();

            CategoryComboBox.DataSource = Enum.GetValues(typeof(Category));
            CategoryComboBox.SelectedIndex = 0;

            OkButton.Click += OkButton_Click;
            CancelButton.Click += CancelButton_Click;
        }

        /// <summary>
        /// Обработчик нажатия кнопки подтверждения.
        /// </summary>
        private void OkButton_Click(object sender, EventArgs e)
        {
            if (CategoryComboBox.SelectedItem == null) return;

            SelectedCategory = (Category)CategoryComboBox.SelectedItem;
            DialogResult = DialogResult.OK;
            Close();
        }

        /// <summary>
        /// Обработчик нажатия кнопки отмены.
        /// </summary>
        private void CancelButton_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}