using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace MintaremekAPI.Models;

public partial class Userrole
{
    public int UserId { get; set; }

    public int RoleId { get; set; }

    public DateTime Kezdet { get; set; }

    [JsonIgnore]
    public virtual Role? Role { get; set; } = null!;
    
    [JsonIgnore]
    public virtual User? User { get; set; } = null!;
}
