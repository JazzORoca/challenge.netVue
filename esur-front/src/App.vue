<!-- src/App.vue -->
<template>
  <v-app>
    <v-app-bar color="primary" dark>
      <v-app-bar-title>ESUR - Publicaciones</v-app-bar-title>
    </v-app-bar>

  

    <v-main>
        <!-- Banner global auto-ocultable -->
    <v-container v-if="banner.show" class="mt-4">
      <v-alert :type="banner.type" variant="tonal" border="start">
        {{ banner.text }}
      </v-alert>
    </v-container>
      <v-container class="py-6">
        <router-view />
      </v-container>
    </v-main>
  </v-app>
</template>

<script setup>
import { banner } from '@/composables/notify'
</script>

