<template>
  <v-dialog v-model="model" max-width="460" persistent>
    <v-card>
      <v-card-title class="text-h6">{{ title }}</v-card-title>
      <v-card-text>{{ text }}</v-card-text>
      <v-card-actions>
        <v-spacer />
        <v-btn variant="text" @click="cancel">Cancelar</v-btn>
        <v-btn :color="color" @click="accept">{{ okText }}</v-btn>
      </v-card-actions>
    </v-card>
  </v-dialog>
</template>

<script setup>
import { computed } from 'vue'
const props = defineProps({
  modelValue: Boolean, title: String, text: String,
  okText: { type:String, default:'Aceptar' },
  color:  { type:String, default:'primary' }
})
const emit = defineEmits(['update:modelValue','ok','cancel'])
const model = computed({
  get:()=>props.modelValue, set:v=>emit('update:modelValue', v)
})
const cancel = ()=>{ emit('cancel'); model.value=false }
const accept = ()=>{ emit('ok');     model.value=false }
</script>
