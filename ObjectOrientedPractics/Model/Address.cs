using ObjectOrientedPractics.Services;
using System;

namespace ObjectOrientedPractics.Model
{
    /// <summary>
    /// Представляет адрес доставки.
    /// </summary>
    public class Address : ICloneable, IEquatable<Address>
    {
        /// <summary>
        /// Почтовый индекс.
        /// </summary>
        private int _index;

        /// <summary>
        /// Страна или регион.
        /// </summary>
        private string _country;

        /// <summary>
        /// Город (населенный пункт).
        /// </summary>
        private string _city;

        /// <summary>
        /// Улица.
        /// </summary>
        private string _street;

        /// <summary>
        /// Номер дома.
        /// </summary>
        private string _building;

        /// <summary>
        /// Номер квартиры или помещения.
        /// </summary>
        private string _apartment;

        /// <summary>
        /// Событие изменения любого из полей адреса.
        /// </summary>
        public event EventHandler<EventArgs> AddressChanged;

        /// <summary>
        /// Возвращает и задает почтовый индекс. Должен быть шестизначным числом.
        /// </summary>
        /// <exception cref="ArgumentException">Выбрасывается, если индекс не является шестизначным числом.</exception>
        public int Index
        {
            get => _index;
            set
            {
                if (value < 100000 || value > 999999)
                {
                    throw new ArgumentException("Index must be a six-digit number (100000 - 999999)");
                }
                if (_index != value)
                {
                    _index = value;
                    AddressChanged?.Invoke(this, EventArgs.Empty);
                }
            }
        }

        /// <summary>
        /// Возвращает и задает страну или регион. Должна быть не длиннее 50 символов.
        /// </summary>
        /// <exception cref="ArgumentException">Выбрасывается, если длина превышает 50 символов.</exception>
        public string Country
        {
            get => _country;
            set
            {
                ValueValidator.AssertStringOnLength(value, 50, nameof(Country));
                if (_country != value)
                {
                    _country = value;
                    AddressChanged?.Invoke(this, EventArgs.Empty);
                }
            }
        }

        /// <summary>
        /// Возвращает и задает город. Должен быть не длиннее 50 символов.
        /// </summary>
        /// <exception cref="ArgumentException">Выбрасывается, если длина превышает 50 символов.</exception>
        public string City
        {
            get => _city;
            set
            {
                ValueValidator.AssertStringOnLength(value, 50, nameof(City));
                if (_city != value)
                {
                    _city = value;
                    AddressChanged?.Invoke(this, EventArgs.Empty);
                }
            }
        }

        /// <summary>
        /// Возвращает и задает улицу. Должна быть не длиннее 100 символов.
        /// </summary>
        /// <exception cref="ArgumentException">Выбрасывается, если длина превышает 100 символов.</exception>
        public string Street
        {
            get => _street;
            set
            {
                ValueValidator.AssertStringOnLength(value, 100, nameof(Street));
                if (_street != value)
                {
                    _street = value;
                    AddressChanged?.Invoke(this, EventArgs.Empty);
                }
            }
        }

        /// <summary>
        /// Возвращает и задает номер дома. Должен быть не длиннее 10 символов.
        /// </summary>
        /// <exception cref="ArgumentException">Выбрасывается, если длина превышает 10 символов.</exception>
        public string Building
        {
            get => _building;
            set
            {
                ValueValidator.AssertStringOnLength(value, 10, nameof(Building));
                if (_building != value)
                {
                    _building = value;
                    AddressChanged?.Invoke(this, EventArgs.Empty);
                }
            }
        }

        /// <summary>
        /// Возвращает и задает номер квартиры. Должен быть не длиннее 10 символов.
        /// </summary>
        /// <exception cref="ArgumentException">Выбрасывается, если длина превышает 10 символов.</exception>
        public string Apartment
        {
            get => _apartment;
            set
            {
                ValueValidator.AssertStringOnLength(value, 10, nameof(Apartment));
                if (_apartment != value)
                {
                    _apartment = value;
                    AddressChanged?.Invoke(this, EventArgs.Empty);
                }
            }
        }

        /// <summary>
        /// Создает экземпляр класса <see cref="Address"/> по умолчанию.
        /// </summary>
        public Address()
        {
            Index = 100000;
            Country = string.Empty;
            City = string.Empty;
            Street = string.Empty;
            Building = string.Empty;
            Apartment = string.Empty;
        }

        /// <summary>
        /// Создает экземпляр класса <see cref="Address"/> с инициализацией полей.
        /// </summary>
        /// <param name="index">Шестизначный почтовый индекс.</param>
        /// <param name="country">Страна/регион (до 50 символов).</param>
        /// <param name="city">Город (до 50 символов).</param>
        /// <param name="street">Улица (до 100 символов).</param>
        /// <param name="building">Номер дома (до 10 символов).</param>
        /// <param name="apartment">Номер квартиры (до 10 символов).</param>
        public Address(int index, string country, string city, string street, string building, string apartment)
        {
            Index = index;
            Country = country;
            City = city;
            Street = street;
            Building = building;
            Apartment = apartment;
        }

        /// <inheritdoc />
        public object Clone()
        {
            return new Address(Index, Country, City, Street, Building, Apartment);
        }

        /// <inheritdoc />
        public bool Equals(Address other)
        {
            if (other == null)
            {
                return false;
            }

            if (ReferenceEquals(this, other))
            {
                return true;
            }

            return Index == other.Index
                && Country == other.Country
                && City == other.City
                && Street == other.Street
                && Building == other.Building
                && Apartment == other.Apartment;
        }

        /// <inheritdoc />
        public override bool Equals(object other)
        {
            if (other == null)
            {
                return false;
            }

            if (other is not Address address)
            {
                return false;
            }

            return Equals(address);
        }
    }
}