using System;
using System.Collections.Generic;
using System.Drawing.Text;
using System.Text;

namespace GoodFood;

internal class MeniuView
{
    private Meniu continut;
    public string Felul1 => continut.Felul1.Denumire;
    public string Felul2 => continut.Felul2.Denumire;
    public string Felul3 => continut.Felul3.Denumire;
    public int KcalTotal => continut.KcalTotal;
    public int PretTotal => continut.PretTotal;
    public MeniuView(Meniu meniu)
    {
        continut = meniu;
    }
}
