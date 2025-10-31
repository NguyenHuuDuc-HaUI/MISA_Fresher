<template>
  <div
    v-if="show"
    class="modal justify-content-center "
    @click.self="$emit('close')"
  >
    <div class="modal-container" :style="{ width }">
      <!-- Header -->
      <div class="modal-header">
        <slot name="header">
          <h1 class="modal-title">{{ title }}</h1>
        </slot>
        <button class="close-btn" @click="$emit('close')">×</button>
      </div>

      <!-- Body -->
      <div class="modal-body">
        <slot name="body">
          <p>Nội dung mặc định của modal</p>
        </slot>
      </div>

      <!-- Footer -->
      <div class="modal-footer">
        <slot name="footer">
          <MsButton class="btn btn-primary" @click="$emit('close')">Đóng</MsButton>
        </slot>
      </div>
    </div>
  </div>
</template>
<script setup>
import { defineProps, defineEmits } from 'vue'
import MsButton from '../ms-button/MsButton.vue'

const props = defineProps({
  title: { type: String, default: '' },
  show: { type: Boolean, default: false },
  width: { type: String, default: '400px' },
})

const emits = defineEmits(['close'])
</script>

<style scoped>
.justify-content-center {
  justify-content: center;
}
.align-items-center {
  align-items: center;
}
.modal {
  position: fixed;
  top: 0;
  left: 0;
  width: 100%;
  height: 100%;
  background: rgba(0, 0, 0, 0.45);
  display: flex;
  z-index: 1000;
  align-items: flex-start;
}

.modal-container {
  background: #fff;
  border-radius: 12px;
  box-shadow: 0 4px 20px rgba(0, 0, 0, 0.15);
  overflow: hidden;
  max-height: 100vh;
  display: flex;
  flex-direction: column;
  margin-top: 80px;
}

.modal-header {
  padding: 16px;
  border-bottom: 1px solid #eee;
  display: flex;
  justify-content: space-between;
  align-items: center;
}

.modal-title {
  font-size: 28px;
  font-weight: 600;
  margin: 0;
}

.close-btn {
  background: none;
  border: none;
  font-size: 1.5rem;
  cursor: pointer;
  line-height: 1;
}

.modal-body {
  padding: 16px;
  overflow-y: auto;
}

.modal-footer {
  padding: 12px 16px;
  border-top: 1px solid #eee;
  text-align: right;
  background-color: #F2F2F2;
}
</style>
