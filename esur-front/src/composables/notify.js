import { reactive } from 'vue'

// estado global
export const banner = reactive({
  show: false,
  text: '',
  type: 'success' // success | info | warning | error
})

let timer = null
const show = (text, type = 'success', ms = 2200) => {
  banner.text = text
  banner.type = type
  banner.show = true
  clearTimeout(timer)
  timer = setTimeout(() => { banner.show = false }, ms)
}

export const showSuccess = (m, ms=2200) => show(m, 'success', ms)
export const showWarn    = (m, ms=2600) => show(m, 'warning', ms)
export const showError   = (m, ms=3400) => show(m, 'error',   ms)
export const showInfo    = (m, ms=2200) => show(m, 'info',    ms)
