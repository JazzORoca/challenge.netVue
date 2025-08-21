// DatosGenerico.cs
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using ESUR.Datos.Interfaces;
using ESUR.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace ESUR.Datos.Implementacion
{
    public class DatosGenerico : IDatosGenerico
    {
        private readonly DbContext _ctx;
        public DatosGenerico(DbContext ctx) { _ctx = ctx; }

        public T GetById<T>(object id) where T : class => _ctx.Set<T>().Find(id);

        public T Get<T>(Expression<Func<T, bool>> predicate) where T : class =>
            _ctx.Set<T>().AsNoTracking().FirstOrDefault(predicate);

        public IEnumerable<T> GetAll<T>() where T : class =>
            _ctx.Set<T>().AsNoTracking().ToList();

        public IEnumerable<T> GetAll<T>(Expression<Func<T, bool>> predicate) where T : class =>
            _ctx.Set<T>().AsNoTracking().Where(predicate).ToList();

        public void Add<T>(T entity, bool saveChanges = false) where T : class
        { _ctx.Set<T>().Add(entity); if (saveChanges) _ctx.SaveChanges(); }

        public async Task AddAsync<T>(T entity, bool saveChanges = false) where T : class
        { await _ctx.Set<T>().AddAsync(entity); if (saveChanges) await _ctx.SaveChangesAsync(); }

        public void Update<T>(T entity, bool saveChanges = false) where T : class
        { _ctx.Set<T>().Update(entity); if (saveChanges) _ctx.SaveChanges(); }

        public void Delete<T>(T entity, bool saveChanges = false) where T : class
        { _ctx.Set<T>().Remove(entity); if (saveChanges) _ctx.SaveChanges(); }

        public void Deactivate<T>(T entity, bool saveChanges = false) where T : EntidadBase
        { entity.Activo = false; _ctx.Set<T>().Update(entity); if (saveChanges) _ctx.SaveChanges(); }

        public void Activate<T>(T entity, bool saveChanges = false) where T : EntidadBase
        { entity.Activo = true; _ctx.Set<T>().Update(entity); if (saveChanges) _ctx.SaveChanges(); }

        public IDbContextTransaction BeginTransaction() => _ctx.Database.BeginTransaction();
        public void SaveChanges() => _ctx.SaveChanges();
        public Task SaveChangesAsync() => _ctx.SaveChangesAsync();
    }
}
