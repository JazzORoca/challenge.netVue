<template>
  <v-card>
    <v-card-title class="d-flex align-center">
      <span>{{ isEdit ? 'Editar' : 'Nueva' }} publicación</span>
      <v-spacer />
      <v-btn variant="text" color="primary" :to="{name:'publicaciones'}">Volver al listado</v-btn>
    </v-card-title>

    <v-card-text>
      <v-form ref="formRef">
        <v-row>
          <v-col cols="12" md="4">
            <v-text-field v-model="m.tipoPropiedad" label="Tipo de propiedad *"
              :rules="[vr.required, vr.maxLength(50,'Tipo de propiedad')]" />
          </v-col>

          <v-col cols="12" md="4">
            <v-select v-model="m.tipoOperacion" :items="['Alquiler','Venta']" label="Operación *"
              :rules="[vr.required]" />
          </v-col>

          <v-col cols="12">
            <v-textarea v-model="m.descripcion" label="Descripción *"
              :rules="[vr.required, vr.minLength(5,'Descripción'), vr.maxLength(1000,'Descripción')]" rows="3" />
          </v-col>

          <v-col cols="12" md="4">
            <v-text-field v-model.number="m.ambientes" label="Ambientes *" type="number"
              :rules="[vr.required, vr.mayorOIgualCero]" />
          </v-col>

          <v-col cols="12" md="4">
            <v-text-field v-model.number="m.m2" label="Metros cuadrados *" type="number"
              :rules="[vr.required, vr.mayorOIgualCero]" />
          </v-col>

          <v-col cols="12" md="4">
            <v-text-field v-model.number="m.antiguedad" label="Antigüedad (años) *" type="number"
              :rules="[vr.required, vr.mayorOIgualCero]" />
          </v-col>

          <v-col cols="12" md="6" class="d-flex ga-2">
            <v-text-field v-model.number="m.latitud"  label="Latitud *"  type="number" :rules="[vr.required, vr.number]" />
            <v-text-field v-model.number="m.longitud" label="Longitud *" type="number" :rules="[vr.required, vr.number]" />
          </v-col>

          <v-col cols="12">
            <v-switch v-model="m.activo" label="Activa" />
          </v-col>

          <!-- imágenes opcionales -->
          <v-col cols="12">
            <div class="text-subtitle-2 mb-2">Imágenes (URLs)</div>
            <v-row v-for="(u,i) in m.imagenes" :key="i" align="center" class="mb-2">
              <v-col cols="10"><v-text-field v-model="m.imagenes[i]" label="URL imagen" /></v-col>
              <v-col cols="2" ><v-btn color="error" icon="mdi-delete" @click="rmImg(i)" /></v-col>
            </v-row>
            <v-btn prepend-icon="mdi-plus" color="secondary" @click="addImg">Agregar imagen</v-btn>
          </v-col>
        </v-row>
      </v-form>
    </v-card-text>

    <v-card-actions>
      <v-btn color="primary" :loading="saving" @click="save">Guardar</v-btn>
      <v-btn variant="tonal" @click="reset" v-if="!isEdit">Limpiar</v-btn>
    </v-card-actions>
  </v-card>
</template>

<script setup>
import { ref, computed, onMounted } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { vrules as vr } from '@/composables/rules'
import { showSuccess, showWarn, showError } from '@/composables/notify'
import { detalle, guardar } from '@/services/publicaciones'
import { isOk, getError } from '@/composables/apiResult'


const route = useRoute()
const router = useRouter()
const id = Number(route.params.id || 0)
const isEdit = computed(()=> id>0)

const formRef = ref()
const saving = ref(false)
const m = ref({
  id: 0, tipoPropiedad:'', tipoOperacion:'', descripcion:'',
  ambientes:null, m2:null, antiguedad:null, latitud:null, longitud:null,
  activo:true, imagenes:[]
})

const addImg = ()=> m.value.imagenes.push('')
const rmImg = i => m.value.imagenes.splice(i,1)

const load = async ()=> {
  if (!isEdit.value) return
  try {
    const res = await detalle(id)
    const data = res?.content ?? res
    Object.assign(m.value, data)
    if (!Array.isArray(m.value.imagenes)) m.value.imagenes = []
  } catch { showError('No se pudo cargar la publicación') }
}

const reset = ()=> {
  m.value = { id:0, tipoPropiedad:'', tipoOperacion:'', descripcion:'', ambientes:null, m2:null,
              antiguedad:null, latitud:null, longitud:null, activo:true, imagenes:[] }
}

const save = async ()=> {
  const v = await formRef.value?.validate()
  if (!v?.valid) return showWarn('Revisá los campos obligatorios')
  saving.value = true
  try {
    // armamos el payload SIN id para alta; CON id para edición
    const payload = {
      tipoPropiedad: m.value.tipoPropiedad ?? '',
      tipoOperacion: m.value.tipoOperacion ?? '',
      descripcion:   m.value.descripcion   ?? '',
      ambientes:     Number(m.value.ambientes),
      m2:            Number(m.value.m2),
      antiguedad:    Number(m.value.antiguedad),
      latitud:       Number(m.value.latitud),
      longitud:      Number(m.value.longitud),
      activo:        !!m.value.activo,
      imagenes:      Array.isArray(m.value.imagenes)
                        ? m.value.imagenes.filter(u => (u ?? '').trim() !== '')
                        : []
    }
    if (isEdit.value) payload.id = id  // ← sólo en edición

    const res = await guardar(payload)
    if (!isOk(res)) throw new Error(getError(res))
showSuccess(isEdit.value ? 'Publicación actualizada con éxito'
                         : 'Publicación creada con éxito')


await router.push({ name:'publicaciones',
                    query:{ ok: isEdit.value ? 'editada' : 'creada' } })
  } catch (e) {
    showError(e.message || 'Error al guardar')
  } finally {
    saving.value = false
  }
}



onMounted(load)
</script>
