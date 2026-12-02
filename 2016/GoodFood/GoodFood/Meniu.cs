using System;
using System.Collections.Generic;
using System.Text;

namespace GoodFood;

internal class Meniu
{
    public Produs Felul1 { get; set; }
    public Produs Felul2 { get; set; }
    public Produs Felul3 { get; set; }

    public int KcalTotal => Felul1.Kcal + Felul2.Kcal + Felul3.Kcal;
    public int PretTotal => Felul1.Pret + Felul2.Pret + Felul3.Pret;
}
