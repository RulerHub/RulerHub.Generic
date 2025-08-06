using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RulerHub.Generic.Entities;

[Index(nameof(Name))]
public class Category : IEntity
{
    public string Id { get; set; }
    public string Name { get; set; }

    public IEnumerable<Items> Items { get; set; } = [];
}
