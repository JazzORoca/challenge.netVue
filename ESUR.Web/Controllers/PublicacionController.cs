// ESUR.Web/Controllers/PublicacionController.cs
using Azure;
using ESUR.Entidades;
using ESUR.Servicios.Interfaces;
using ESUR.Web.Common;
using ESUR.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ESUR.Web.Controllers
{
    [ApiController]
    [Route("[controller]/[action]")]
    [Produces("application/json")]
    public class PublicacionController : ControllerBase
    {
        private readonly IServicioGenerico _svc;
        public PublicacionController(IServicioGenerico servicioGenerico) => _svc = servicioGenerico;

        // ---------- LISTA / FILTRO ----------
        // POST /Publicacion/Obtener
        // filtros opcionales: texto, tipoPropiedad, tipoOperacion, activo
        [HttpPost]
        public Task<JsonData> Obtener(string texto = "", string tipoPropiedad = null, string tipoOperacion = null, bool? activo = null)
        {
            var json = new JsonData();
            try
            {
                texto ??= "";
                var pubs = _svc.GetAll<Publicacion>(p =>
                       (p.Descripcion ?? string.Empty).ToLower().Contains(texto.Trim().ToLower())
                    && (string.IsNullOrEmpty(tipoPropiedad) || (p.TipoPropiedad ?? "") == tipoPropiedad)
                    && (string.IsNullOrEmpty(tipoOperacion) || (p.TipoOperacion ?? "") == tipoOperacion)
                    && (!activo.HasValue || p.Activo == activo.Value))
                    .OrderByDescending(p => p.Id)
                    .ToList();

                var imgs = _svc.GetAll<PublicacionImagen>().ToList();
                var lookup = imgs.GroupBy(i => i.IdPublicacion)
                                 .ToDictionary(g => g.Key, g => g.Select(x => x.Url).ToList());

                var list = pubs.Select(p => new PublicacionVM
                {
                    Id = p.Id,
                    TipoPropiedad = p.TipoPropiedad,
                    TipoOperacion = p.TipoOperacion,
                    Descripcion = p.Descripcion,
                    Ambientes = p.Ambientes,
                    M2 = p.M2,
                    Antiguedad = p.Antiguedad,
                    Latitud = p.Latitud,
                    Longitud = p.Longitud,
                    Activo = p.Activo,
                    Imagenes = lookup.TryGetValue(p.Id, out var urls) ? urls : new List<string>()
                }).ToList();

                json.content = list;
                json.result = JsonData.Result.Ok;
            }
            catch
            {
                Response.StatusCode = 500;
                json.result = JsonData.Result.Error;
                json.errorUi = "Error al obtener publicaciones.";
            }
            return Task.FromResult(json);
        }

        // ---------- DETALLE ----------
        // GET /Publicacion/Detalle/5
        [HttpGet("{id:int}")]
        public Task<JsonData> Detalle(int id)
        {
            var json = new JsonData();
            try
            {
                var p = _svc.GetById<Publicacion>(id);
                if (p is null)
                {
                    Response.StatusCode = 404;
                    json.result = JsonData.Result.Error;
                    json.errorUi = "Publicación no encontrada.";
                    return Task.FromResult(json);
                }

                var urls = _svc.GetAll<PublicacionImagen>(i => i.IdPublicacion == id).Select(i => i.Url).ToList();
                json.content = new PublicacionVM
                {
                    Id = p.Id,
                    TipoPropiedad = p.TipoPropiedad,
                    TipoOperacion = p.TipoOperacion,
                    Descripcion = p.Descripcion,
                    Ambientes = p.Ambientes,
                    M2 = p.M2,
                    Antiguedad = p.Antiguedad,
                    Latitud = p.Latitud,
                    Longitud = p.Longitud,
                    Activo = p.Activo,
                    Imagenes = urls
                };
                json.result = JsonData.Result.Ok;
            }
            catch
            {
                Response.StatusCode = 500;
                json.result = JsonData.Result.Error;
                json.errorUi = "Error al obtener el detalle.";
            }
            return Task.FromResult(json);
        }

        // ---------- GUARDAR (Alta/Edición) ----------
        // POST /Publicacion/Guardar  (Id=0 -> Alta, Id>0 -> Edición)
        [HttpPost]
        public Task<JsonData> Guardar([FromBody] PublicacionVM vm)
        {
            var json = new JsonData();
            try
            {
                // (sin data annotations) normalizo strings nulos:
                vm.TipoPropiedad ??= "";
                vm.TipoOperacion ??= "";
                vm.Descripcion ??= "";
                vm.Imagenes ??= new List<string>();

                if (vm.Id == 0)
                {
                    // Alta
                    var entity = new Publicacion
                    {
                        TipoPropiedad = vm.TipoPropiedad,
                        TipoOperacion = vm.TipoOperacion,
                        Descripcion = vm.Descripcion,
                        Ambientes = vm.Ambientes,
                        M2 = vm.M2,
                        Antiguedad = vm.Antiguedad,
                        Latitud = vm.Latitud,
                        Longitud = vm.Longitud,
                        Activo = true
                    };
                    _svc.Add(entity, saveChanges: true);

                    if (vm.Imagenes.Count > 0)
                    {
                        foreach (var url in vm.Imagenes.Where(u => !string.IsNullOrWhiteSpace(u)))
                            _svc.Add(new PublicacionImagen { IdPublicacion = entity.Id, Url = url.Trim(), Activo = true });
                        _svc.SaveChanges();
                    }

                    vm.Id = entity.Id; // devolver ID creado
                }
                else
                {
                    // Edición
                    var current = _svc.GetById<Publicacion>(vm.Id);
                    if (current is null)
                    {
                        Response.StatusCode = 404;
                        json.result = JsonData.Result.Error;
                        json.errorUi = "Publicación no encontrada.";
                        return Task.FromResult(json);
                    }

                    current.TipoPropiedad = vm.TipoPropiedad;
                    current.TipoOperacion = vm.TipoOperacion;
                    current.Descripcion = vm.Descripcion;
                    current.Ambientes = vm.Ambientes;
                    current.M2 = vm.M2;
                    current.Antiguedad = vm.Antiguedad;
                    current.Latitud = vm.Latitud;
                    current.Longitud = vm.Longitud;
                    current.Activo = vm.Activo;
                    _svc.Update(current, saveChanges: true);

                    // Reemplazo de imágenes
                    var actuales = _svc.GetAll<PublicacionImagen>(i => i.IdPublicacion == vm.Id).ToList();
                    foreach (var img in actuales) _svc.Delete(img);

                    if (vm.Imagenes.Count > 0)
                        foreach (var url in vm.Imagenes.Where(u => !string.IsNullOrWhiteSpace(u)))
                            _svc.Add(new PublicacionImagen { IdPublicacion = vm.Id, Url = url.Trim(), Activo = true });

                    _svc.SaveChanges();
                }

                json.content = vm;
                json.result = JsonData.Result.Ok;
            }
            catch
            {
                Response.StatusCode = 500;
                json.result = JsonData.Result.Error;
                json.errorUi = "Error al guardar la publicación.";
            }
            return Task.FromResult(json);
        }

        // ---------- INACTIVAR ----------
        // POST /Publicacion/Inactivar?id=5
        [HttpPost]
        public Task<JsonData> Inactivar(int id)
        {
            var json = new JsonData();
            try
            {
                var p = _svc.GetById<Publicacion>(id);
                if (p is null)
                {
                    Response.StatusCode = 404;
                    json.result = JsonData.Result.Error;
                    json.errorUi = "Publicación no encontrada.";
                    return Task.FromResult(json);
                }
                _svc.Deactivate(p, saveChanges: true);
                json.result = JsonData.Result.Ok;
            }
            catch
            {
                Response.StatusCode = 500;
                json.result = JsonData.Result.Error;
                json.errorUi = "Error al inactivar la publicación.";
            }
            return Task.FromResult(json);
        }

        // ---------- ACTIVAR ----------
        // POST /Publicacion/Activar?id=5
        [HttpPost]
        public Task<JsonData> Activar(int id)
        {
            var json = new JsonData();
            try
            {
                var p = _svc.GetById<Publicacion>(id);
                if (p is null)
                {
                    Response.StatusCode = 404;
                    json.result = JsonData.Result.Error;
                    json.errorUi = "Publicación no encontrada.";
                    return Task.FromResult(json);
                }
                _svc.Activate(p, saveChanges: true);
                json.result = JsonData.Result.Ok;
            }
            catch
            {
                Response.StatusCode = 500;
                json.result = JsonData.Result.Error;
                json.errorUi = "Error al activar la publicación.";
            }
            return Task.FromResult(json);
        }

        // ---------- ELIMINAR ----------
        // DELETE /Publicacion/Eliminar/5
        [HttpDelete("{id:int}")]
        public Task<JsonData> Eliminar(int id)
        {
            var json = new JsonData();
            try
            {
                var p = _svc.GetById<Publicacion>(id);
                if (p is null)
                {
                    Response.StatusCode = 404;
                    json.result = JsonData.Result.Error;
                    json.errorUi = "Publicación no encontrada.";
                    return Task.FromResult(json);
                }

                var imgs = _svc.GetAll<PublicacionImagen>(i => i.IdPublicacion == id).ToList();
                foreach (var img in imgs) _svc.Delete(img);

                _svc.Delete(p, saveChanges: true);
                json.result = JsonData.Result.Ok;
            }
            catch
            {
                Response.StatusCode = 500;
                json.result = JsonData.Result.Error;
                json.errorUi = "Error al eliminar la publicación.";
            }
            return Task.FromResult(json);
        }
        [HttpDelete("{id:int}")]
        public Task<JsonData> EliminarPublicacion(int id)
        {
            var json = new JsonData(); // 0 = OK, 1 = Error
            try
            {
                var p = _svc.GetById<Publicacion>(id);
                if (p is null)
                {
                    Response.StatusCode = 404;
                    json.result = JsonData.Result.Error;
                    json.errorUi = "Publicación no encontrada.";
                    return Task.FromResult(json);
                }

               
                var imgs = _svc.GetAll<PublicacionImagen>(i => i.IdPublicacion == id).ToList();
                foreach (var img in imgs)
                    _svc.Delete(img, saveChanges: false);

                // 2) Borrar publicación (sin guardar todavía)
                _svc.Delete(p, saveChanges: false);

                // 3) Un solo SaveChanges al final
                _svc.SaveChanges();

                json.result = JsonData.Result.Ok;       // 0
            }
            catch (DbUpdateException)
            {
                Response.StatusCode = 400;
                json.result = JsonData.Result.Error;    // 1
                json.errorUi = "No se puede eliminar la publicación porque tiene datos relacionados.";
            }
            catch (Exception)
            {
                Response.StatusCode = 500;
                json.result = JsonData.Result.Error;    // 1
                json.errorUi = "Error al eliminar la publicación.";
            }
            return Task.FromResult(json);
        }
    }
    // ESUR.Web/Controllers/PublicacionController.cs
 // DbUpdateException



}
