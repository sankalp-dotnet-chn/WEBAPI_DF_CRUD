using System;
using System.Collections.Generic;

namespace WEBAPI_DF_CRUD.Models;

public partial class Information
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string License { get; set; } = null!;

    public DateTime Established { get; set; }

    public decimal Revenue { get; set; }
}
