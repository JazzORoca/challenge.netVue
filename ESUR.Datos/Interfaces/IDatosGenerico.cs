// Interfaces/IDatosGenerico.cs
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore.Storage;
using ESUR.Entidades;

namespace ESUR.Datos.Interfaces
{
    public interface IDatosGenerico
    {
        T GetById<T>(object id) where T : class;
        T Get<T>(Expression<Func<T, bool>> predicate) where T : class;
        IEnumerable<T> GetAll<T>() where T : class;
        IEnumerable<T> GetAll<T>(Expression<Func<T, bool>> predicate) where T : class;

        void Add<T>(T entity, bool saveChanges = false) where T : class;
        Task AddAsync<T>(T entity, bool saveChanges = false) where T : class;

        void Update<T>(T entity, bool saveChanges = false) where T : class;
        void Delete<T>(T entity, bool saveChanges = false) where T : class;

        void Deactivate<T>(T entity, bool saveChanges = false) where T : EntidadBase;
        void Activate<T>(T entity, bool saveChanges = false) where T : EntidadBase;

        IDbContextTransaction BeginTransaction();
        void SaveChanges();
        Task SaveChangesAsync();
    }
}
