import api from './api'
api.defaults.headers.post['Content-Type'] = 'application/json'

const qp = (f = {}) => {
  const p = {}
  if (f.texto?.trim()) p.texto = f.texto.trim()
  if (f.tipoOperacion) p.tipoOperacion = f.tipoOperacion
  if (f.tipoPropiedad) p.tipoPropiedad = f.tipoPropiedad
  if (f.activo === true || f.activo === false) p.activo = f.activo
  return p
}

export const obtener   = async (filtros) => (await api.post('/Publicacion/Obtener', {}, { params: qp(filtros) })).data
export const detalle   = async (id)      => (await api.get(`/Publicacion/Detalle/${id}`)).data
export const activar   = async (id)      => (await api.post('/Publicacion/Activar',   {}, { params:{ id } })).data
export const inactivar = async (id)      => (await api.post('/Publicacion/Inactivar', {}, { params:{ id } })).data
export const eliminar  = async (id)      => (await api.delete(`/Publicacion/Eliminar/${id}`)).data

export const eliminarPublicacion = async (id) => {
  const { data } = await api.delete(`/Publicacion/EliminarPublicacion/${id}`)
  return data
}

export const guardar = async (modelo) => {
  const payload = { ...modelo }
  ;['ambientes','m2','antiguedad','latitud','longitud'].forEach(k => {
    const v = payload[k]
    if (v !== '' && v !== undefined && v !== null) payload[k] = Number(v)
  })
  if (!Array.isArray(payload.imagenes)) payload.imagenes = []
  payload.imagenes = payload.imagenes.filter(u => (u ?? '').trim() !== '')
  return (await api.post('/Publicacion/Guardar', payload)).data
}
