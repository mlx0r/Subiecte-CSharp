using System;
using System.Collections.Generic;
using System.Text;

namespace TurismulDurabil;

internal class Utils
{
    public static string GetBasePath()
    {
        var currDir = Directory.GetCurrentDirectory();
        var basePath = Directory.GetParent(currDir).Parent.Parent.FullName;
        return basePath;
    }

    public static string ConnStr()
    {
        return $"Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename={GetBasePath()}\\TurismulDurabilDB.mdf;Integrated Security=True";
    }
}
