using System;
using System.Collections.Generic;
using System.Text;

namespace AutoAufgabeMitDI
{
    public interface IAuto
    {
        Marke Marke { get; }
        Typ Typ { get; }
        bool startMotor();
        bool stopMotor();
        bool statusMotor();
        string GeschwindigkeitErhoehen();
        string GeschwindigkeitVerringern();
        void SetMarke(Marke marke);
        void SetTyp(Typ typ);
    }
}
