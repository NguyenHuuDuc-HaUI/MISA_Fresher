<script setup>
import { RouterView } from 'vue-router';
import { onMounted, onBeforeUnmount, ref } from 'vue';
import TheHeader from './components/layouts/TheHeader.vue';
import TheSidebar from './components/layouts/TheSidebar.vue';
import MsToast from '@/components/bases/ms-toast/MsToast.vue';

const globalToastRef = ref(null)

function onToastEvent(e) {
  try {
    const detail = e?.detail || {}
    globalToastRef.value?.show(detail)
  } catch {}
}

onMounted(() => {
  window.addEventListener('ms-toast', onToastEvent)
})
onBeforeUnmount(() => {
  window.removeEventListener('ms-toast', onToastEvent)
})
</script>
<template>
  <div class="container d-flex flex-direction-column">
    <TheHeader />
    <div class="main-content d-flex flex1">
      <TheSidebar />
      <div class="content-area flex1">
        <RouterView />
      </div>
    </div>
    <MsToast ref="globalToastRef" />
  </div>

</template>

<style scoped>
.container {
  height: 100vh;            
  overflow: hidden;         
}
.main-content {
  flex: 1 1 auto;
  min-height: 0;            
  overflow: hidden;         
}
.content-area {
  display: flex;
  flex-direction: column;
  height: 100%;
  overflow: hidden;         
  background-color: #F2F2F2;
}
</style>
