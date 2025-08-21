export const isOk = (r) => r && (r.result === 0 || r.success === true || r.result === 'Ok')
export const getError = (r) => r?.errorUi || r?.message || 'Ocurrió un error'
export const getContent = (r) => (r && 'content' in r) ? r.content : r
