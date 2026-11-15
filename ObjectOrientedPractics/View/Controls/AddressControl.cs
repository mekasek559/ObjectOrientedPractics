using ObjectOrientedPractics.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ObjectOrientedPractics.View.Controls
{
    /// <summary>
    /// Пользовательский элемент управления для отображения и редактирования адреса.
    /// </summary>
    public partial class AddressControl : UserControl
    {
        /// <summary>
        /// Цвет подсветки корректного ввода.
        /// </summary>
        private readonly Color _correctColor = Color.White;

        /// <summary>
        /// Цвет подсветки некорректного ввода.
        /// </summary>
        private readonly Color _errorColor = Color.LightPink;

        /// <summary>
        /// Отображаемый адрес.
        /// </summary>
        private Address _address;

        /// <summary>
        /// Возвращает и задает отображаемый адрес.
        /// </summary>
        [System.ComponentModel.Browsable(false)]
        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
        public Address Address
        {
            get => _address;
            set
            {
                _address = value;
                UpdateAddressInfo();
            }
        }

        /// <summary>
        /// Создает экземпляр элемента управления <see cref="AddressControl"/>.
        /// </summary>
        public AddressControl()
        {
            InitializeComponent();
            _address = new Address();

            // Подписка на изменение текста в полях
            PostIndexTextBox.TextChanged += PostIndexTextBox_TextChanged;
            CountryTextBox.TextChanged += CountryTextBox_TextChanged;
            CityTextBox.TextChanged += CityTextBox_TextChanged;
            StreetTextBox.TextChanged += StreetTextBox_TextChanged;
            BuildingTextBox.TextChanged += BuildingTextBox_TextChanged;
            ApartmentTextBox.TextChanged += ApartmentTextBox_TextChanged;
        }

        /// <summary>
        /// Обновляет текстовые поля на основе текущего адреса.
        /// </summary>
        public void UpdateAddressInfo()
        {
            if (_address == null)
            {
                Clear();
                return;
            }

            PostIndexTextBox.Text = _address.Index.ToString();
            CountryTextBox.Text = _address.Country;
            CityTextBox.Text = _address.City;
            StreetTextBox.Text = _address.Street;
            BuildingTextBox.Text = _address.Building;
            ApartmentTextBox.Text = _address.Apartment;

            ResetColors();
        }

        /// <summary>
        /// Очищает все поля ввода.
        /// </summary>
        public void Clear()
        {
            PostIndexTextBox.Text = string.Empty;
            CountryTextBox.Text = string.Empty;
            CityTextBox.Text = string.Empty;
            StreetTextBox.Text = string.Empty;
            BuildingTextBox.Text = string.Empty;
            ApartmentTextBox.Text = string.Empty;

            ResetColors();
        }

        /// <summary>
        /// Сбрасывает цвет фона текстовых полей к стандартному.
        /// </summary>
        private void ResetColors()
        {
            PostIndexTextBox.BackColor = _correctColor;
            CountryTextBox.BackColor = _correctColor;
            CityTextBox.BackColor = _correctColor;
            StreetTextBox.BackColor = _correctColor;
            BuildingTextBox.BackColor = _correctColor;
            ApartmentTextBox.BackColor = _correctColor;
        }

        private void PostIndexTextBox_TextChanged(object sender, EventArgs e)
        {
            if (_address == null) return;

            try
            {
                _address.Index = int.Parse(PostIndexTextBox.Text);
                PostIndexTextBox.BackColor = _correctColor;
            }
            catch
            {
                PostIndexTextBox.BackColor = _errorColor;
            }
        }

        private void CountryTextBox_TextChanged(object sender, EventArgs e)
        {
            if (_address == null) return;

            try
            {
                _address.Country = CountryTextBox.Text;
                CountryTextBox.BackColor = _correctColor;
            }
            catch
            {
                CountryTextBox.BackColor = _errorColor;
            }
        }

        private void CityTextBox_TextChanged(object sender, EventArgs e)
        {
            if (_address == null) return;

            try
            {
                _address.City = CityTextBox.Text;
                CityTextBox.BackColor = _correctColor;
            }
            catch
            {
                CityTextBox.BackColor = _errorColor;
            }
        }

        private void StreetTextBox_TextChanged(object sender, EventArgs e)
        {
            if (_address == null) return;

            try
            {
                _address.Street = StreetTextBox.Text;
                StreetTextBox.BackColor = _correctColor;
            }
            catch
            {
                StreetTextBox.BackColor = _errorColor;
            }
        }

        private void BuildingTextBox_TextChanged(object sender, EventArgs e)
        {
            if (_address == null) return;

            try
            {
                _address.Building = BuildingTextBox.Text;
                BuildingTextBox.BackColor = _correctColor;
            }
            catch
            {
                BuildingTextBox.BackColor = _errorColor;
            }
        }

        private void ApartmentTextBox_TextChanged(object sender, EventArgs e)
        {
            if (_address == null) return;

            try
            {
                _address.Apartment = ApartmentTextBox.Text;
                ApartmentTextBox.BackColor = _correctColor;
            }
            catch
            {
                ApartmentTextBox.BackColor = _errorColor;
            }
        }
    }
}