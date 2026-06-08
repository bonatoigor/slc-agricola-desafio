using Microsoft.EntityFrameworkCore;
using SlcAgricola.Meteorologia.Domain;

namespace SlcAgricola.Meteorologia.Application;

public interface IApplicationDbContext
{
    DbSet<RegistroInterpolado> RegistrosInterpolados { get; }
}