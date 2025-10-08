using System;
using System.Collections.Generic;

namespace WEBAPI_DF_CRUD.Models;

public partial class Product
{
    public int Id { get; set; }

    public string? Name { get; set; }

    public decimal? Price { get; set; }
}
