<template>
    
  <!-- Filtros + acción -->
  <v-row class="mb-4" align="center">
    <v-col cols="12" md="4">
      <v-text-field
        v-model="f.texto"
        label="Buscar por texto"
        prepend-inner-icon="mdi-magnify"
        clearable
        @keyup.enter="cargar"
      />
    </v-col>

    <v-col cols="12" md="4" class="d-flex align-center ga-2">
      <div class="text-body-2 me-2">Estado:</div>
      <v-chip-group v-model="estadoIdx" selected-class="text-primary">
        <v-chip filter>Activas</v-chip>
        <v-chip filter>Inactivas</v-chip>
        <v-chip filter>Todos</v-chip>
      </v-chip-group>
    </v-col>

    <v-col cols="12" md="4" class="d-flex justify-end ga-2">
      <v-btn color="primary" :loading="loading" @click="cargar">Buscar</v-btn>
      <v-btn variant="tonal" :disabled="loading || !hayFiltros" @click="limpiar">Limpiar</v-btn>
      <v-btn color="secondary" prepend-icon="mdi-plus" :to="{name:'publicaciones-nueva'}">
        Agregar Publicación
      </v-btn>
    </v-col>
  </v-row>

  <!-- Resumen -->
  <v-row class="mb-2">
    <v-col cols="12" class="d-flex align-center ga-2">
      <v-chip size="small" variant="tonal">{{ total }} resultado{{ total===1?'':'s' }}</v-chip>
      <v-chip size="small" color="primary" variant="tonal">Estado: {{ estadoLabel }}</v-chip>
    </v-col>
  </v-row>

  <!-- Cargando -->
  <v-row v-if="loading" class="py-10" justify="center">
    <v-progress-circular indeterminate size="48" />
  </v-row>

  <!-- Vacío -->
  <v-row v-else-if="items.length===0">
    <v-col cols="12">
      <v-alert type="info" variant="tonal" border="start" prominent>
        No se encontraron publicaciones con los filtros actuales.
        <template #append><v-btn variant="text" size="small" @click="limpiar">LIMPIAR FILTROS</v-btn></template>
      </v-alert>
    </v-col>
  </v-row>

  <!-- Grilla -->
  <v-row v-else>
    <v-col v-for="p in items" :key="p.id" cols="12" md="4">
      <v-card class="h-100">
        <v-img v-if="p.imagenes?.length" :src="p.imagenes[0]" height="160" cover />
        <v-card-title class="pb-0 d-flex align-center">
          <span class="text-truncate">{{ p.tipoPropiedad }} — {{ p.tipoOperacion }}</span>
          <v-spacer />
          <v-chip :color="p.activo ? 'success':'warning'" size="x-small" label>
            {{ p.activo ? 'Activa' : 'Inactiva' }}
          </v-chip>
        </v-card-title>
        <v-card-subtitle class="text-truncate">{{ p.descripcion }}</v-card-subtitle>
        <v-card-text>
          <div class="text-body-2">Ambientes: <b>{{ p.ambientes }}</b> · M²: <b>{{ p.m2 }}</b></div>
          <div class="text-caption">Ubicación: {{ p.latitud }}, {{ p.longitud }}</div>
        </v-card-text>
        <v-divider />
        <v-card-actions>
          <v-btn size="small" color="primary" :to="{name:'publicaciones-editar', params:{id:p.id}}" prepend-icon="mdi-pencil">
            Editar
          </v-btn>
          <v-spacer />
          <v-btn
            v-if="p.activo"
            size="small" color="warning" variant="tonal" prepend-icon="mdi-block-helper"
            :loading="toggleId===p.id"
            @click="askToggle(p,'inactivar')"
          >Inactivar</v-btn>
          <v-btn
            v-else
            size="small" color="success" variant="tonal" prepend-icon="mdi-check"
            :loading="toggleId===p.id"
            @click="askToggle(p,'activar')"
          >Activar</v-btn>
        </v-card-actions>
      </v-card>
    </v-col>
  </v-row>

  <ConfirmDialog
    v-model="dialog.open"
    :title="dialog.title"
    :text="dialog.text"
    :ok-text="dialog.okText"
    :color="dialog.color"
    @ok="confirmToggle"
  />
</template>

<script setup>
import { ref, computed, onMounted, watch } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import ConfirmDialog from '@/components/ConfirmDialog.vue'

import { obtener, activar, inactivar, eliminar } from '@/services/publicaciones'
import { showSuccess, showError } from '@/composables/notify'
import { isOk, getError, getContent } from '@/composables/apiResult'

const route = useRoute()
const router = useRouter()

const loading = ref(false)
const items = ref([])
const total = ref(0)
const toggleId = ref(null)

const f = ref({ texto:'' })
const estadoIdx = ref(2) // 0=Activas, 1=Inactivas, 2=Todos
const activoParam = computed(()=> estadoIdx.value===2 ? null : estadoIdx.value===0)
const estadoLabel = computed(()=> ['Activas','Inactivas','Todos'][estadoIdx.value])
const hayFiltros = computed(()=> (f.value.texto?.trim()?.length>0) || estadoIdx.value!==2)

const cargar = async () => {
  loading.value = true
  try {
    const res = await obtener({ texto: f.value.texto || '', activo: activoParam.value })
    if (!isOk(res)) throw new Error(getError(res))
    const data = getContent(res)
    items.value = Array.isArray(data) ? data : []
    total.value = items.value.length
  } catch (e) {
    showError(e.message || 'No se pudo obtener el listado')
  } finally { loading.value = false }
}

const limpiar = async () => { f.value.texto=''; estadoIdx.value=2; await cargar() }

// Mensaje si venimos del form (?ok=creada|editada)
const okFromQuery = () => {
  const ok = route.query.ok
  if (ok === 'creada')  showSuccess('Publicación creada con éxito')
  if (ok === 'editada') showSuccess('Publicación actualizada con éxito')
  if (ok) {
    const { ok:_, ...rest } = route.query
    router.replace({ query: { ...rest } }) // limpia la query
  }
}


// Confirm activar/inactivar
const dialog = ref({ open:false, title:'', text:'', okText:'Confirmar', color:'primary', id:0, action:'activar' })
const askToggle = (p, action) => {
  dialog.value = {
    open:true,
    title: action==='inactivar' ? 'Inactivar publicación' : 'Activar publicación',
    text: `¿Confirmás ${action} la publicación ?`,
    okText:'Confirmar',
    color: action==='inactivar' ? 'warning':'success',
    id: p.id, action
  }
}
const confirmToggle = async () => {
  toggleId.value = dialog.value.id
  try {
    let res
    if (dialog.value.action==='inactivar') {
      res = await inactivar(dialog.value.id)
      if (!isOk(res)) throw new Error(getError(res))
      showSuccess('Publicación inactivada con éxito.')
    } else if (dialog.value.action==='activar') {
      res = await activar(dialog.value.id)
      if (!isOk(res)) throw new Error(getError(res))
      showSuccess('Publicación activada con éxito.')
    } else {
      res = await eliminar(dialog.value.id)
      if (!isOk(res)) throw new Error(getError(res))
      showSuccess('Publicación eliminada con éxito.')
    }
    await cargar()
  } catch (e) {
    showError(e.message || 'No se pudo completar la acción')
  } finally { toggleId.value = null }
}

onMounted(()=>{ okFromQuery(); cargar() })
watch(()=>estadoIdx.value, cargar)
</script>
