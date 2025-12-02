using System;
using System.Collections.Generic;

namespace MyShop.DbModels;

public partial class AdminInfo
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string Password { get; set; } = null!;
}
