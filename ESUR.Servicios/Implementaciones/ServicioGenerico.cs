// Implementaciones/ServicioGenerico.cs
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore.Storage;
using ESUR.Entidades;
using ESUR.Datos.Interfaces;
using ESUR.Servicios.Interfaces;

namespace ESUR.Servicios.Implementaciones
{
    public class ServicioGenerico : ServicioBase<IDatosGenerico>, IServicioGenerico
    {
        public ServicioGenerico(IDatosGenerico datos) : base(datos) { }

        public T GetById<T>(object id) where T : class => _datos.GetById<T>(id);
        public T Get<T>(Expression<Func<T, bool>> predicate) where T : class => _datos.Get<T>(predicate);
        public IEnumerable<T> GetAll<T>(Expression<Func<T, bool>> predicate = null) where T : class =>
            predicate == null ? _datos.GetAll<T>() : _datos.GetAll<T>(predicate);

        public void Add<T>(T entity, bool saveChanges = false) where T : class => _datos.Add(entity, saveChanges);
        public Task AddAsync<T>(T entity, bool saveChanges = false) where T : class => _datos.AddAsync(entity, saveChanges);
        public void Update<T>(T entity, bool saveChanges = false) where T : class => _datos.Update(entity, saveChanges);
        public void Delete<T>(T entity, bool saveChanges = false) where T : class => _datos.Delete(entity, saveChanges);

        public void Deactivate<T>(T entity, bool saveChanges = false) where T : EntidadBase => _datos.Deactivate(entity, saveChanges);
        public void Activate<T>(T entity, bool saveChanges = false) where T : EntidadBase => _datos.Activate(entity, saveChanges);

        public IDbContextTransaction BeginTransaction() => _datos.BeginTransaction();
        public void SaveChanges() => _datos.SaveChanges();
        public Task SaveChangesAsync() => _datos.SaveChangesAsync();
    }
}
