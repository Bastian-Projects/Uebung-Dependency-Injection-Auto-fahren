using System;
using System.Collections.Generic;
using System.Text;

namespace AutoAufgabeMitDI
{
    internal class Auto : IAuto
    {
        Marke IAuto.Marke => _marke;
        Typ IAuto.Typ => _typ;
        private Marke _marke;
        private Typ _typ;
        private bool _status;
        private int _speed;

        public Auto()
        {
            _status = false;
            _speed = 0;
        }

        public bool startMotor()
        {
            if (_status) return false;
            _status = true;
            return _status;
        }
        public bool stopMotor()
        {
            if (!_status) return true;
            _status = false;
            _speed = 0;
            return _status;
        }
        public bool statusMotor() { return _status; }

        public string GeschwindigkeitErhoehen()
        {
            if (!_status) return null;
            _speed += 10;
            return _speed.ToString();
        }
        public string GeschwindigkeitVerringern()
        {
            if (!_status) return null;
            if (_speed != 0)
            {
                _speed -= 10;
                return _speed.ToString();
            }
            else { return "Motor ausschalten."; }
        }
        public void SetMarke(Marke marke)
        {
            _marke = marke;
        }
        public void SetTyp(Typ typ)
        {
            _typ = typ;
        }
    }
}
