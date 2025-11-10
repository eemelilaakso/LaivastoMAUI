using System;
using System.Collections.Generic;

namespace LaivastoAPI.Models;

public class Laiva
{
    public int Id { get; set; }

    public int Koko { get; set; }

    public int Row { get; set; }

    public int Col { get; set; }

    public int Mode { get; set; }
}
