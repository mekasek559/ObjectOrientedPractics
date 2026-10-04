using ObjectOrientedPractics.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace ObjectOrientedPractics.Model;

public class Customer
{
    private static int _lastId = 1;
    private readonly int _id;
    private string _fullname;
    private string _adress;
    public int Id { get { return _id; } }


    public string Fullname
    {
        get
        {
            return _fullname;
        }
        set
        {
            ValueValidator.AssertStringOnLength(value, 200, "Fullname");
            _fullname = value;
        }

    }


    public string Adress
    {
        get
        {
            return _adress;
        }
        set
        {
            ValueValidator.AssertStringOnLength(value, 500, "Adress");
            _adress = value;
        }
    }


    public Customer()
    {
        _id = IdGenerator.GetNextId();
    }

    public Customer(string fullname, string adress)
    {
        Fullname = fullname;
        Adress = adress;
        _id = IdGenerator.GetNextId();
    }
}

