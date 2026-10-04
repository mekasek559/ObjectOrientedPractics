using ObjectOrientedPractics.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ObjectOrientedPractics.Model;

/// <summary>
/// Товар.
/// </summary>
public class Item
{
    /// <summary>
    ///ID.
    /// </summary>
    private readonly int _id;

    /// <summary>
    /// Имя.
    /// </summary>
    private string _name;

    /// <summary>
    /// Описание
    /// </summary>
    private string _info;

    /// <summary>
    /// Стоимость.
    /// </summary>
    private double _cost;

    /// <summary>
    /// Возвращает ID товара.
    /// </summary>
    public int Id { get { return _id; } }

    /// <summary>
    /// Возвращает и задаёт название товара. (Не больше 200 символов.)
    /// </summary>
    public string Name
    {
        get
        {
            return _name;
        }
        set
        {
            ValueValidator.AssertStringOnLength(value, 200, nameof(Name));
            _name = value;
        }

    }


    public string Info
    {
        get 
        {
            return _info; 
        }
        set
        {
            ValueValidator.AssertStringOnLength(value, 1000, nameof(Info));
            _info = value;
        }
    }

    /// <summary>
    /// Возвращает и задаёт стоимость товара.
    /// </summary>
    /// <exception cref="ArgumentException">Значение должно быть в диапазоне до 100 000.</exception>
    public double Cost
    {
        get { return _cost;
    }
        set
        {

            if (value < 0 || value > 100000)
            {
                throw new ArgumentException("Cost must be in range [0, 100 000]");
            }

            _cost = value;

        }
    }

    /// <summary>
    /// Создаёт экземпляр <see cref="Item"/>.
    /// </summary>
    public Item()
    {
        _id = IdGenerator.GetNextId();
    }

    public Item(string name, string info, double cost)
    {
        Name = name;
        Info = info;
        Cost = cost;
        _id = IdGenerator.GetNextId();
    }
}
