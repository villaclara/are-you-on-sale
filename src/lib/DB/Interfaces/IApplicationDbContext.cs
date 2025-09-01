using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Models.Entities;

namespace DB.Interfaces;

public interface IApplicationDbContext
{
	DbSet<Product> Products { get; }
	Task<int> SaveChangesAsync(CancellationToken token);
}
