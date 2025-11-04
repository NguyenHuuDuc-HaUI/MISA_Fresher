<template>
  <teleport to="body">
    <transition name="toast-fade-slide">
      <div
        v-if="visible"
        class="ms-toast"
        :class="`is-${state.type}`"
        role="alert"
        aria-live="polite"
      >
        <div class="ms-toast__icon" :class="`is-${state.type}`">
          <i v-if="state.type === 'success'" class="icon icon-success-circle"></i>
          <i v-else-if="state.type === 'error'" class="icon icon-error-circle"></i>
          <i v-else-if="state.type === 'warning'" class="icon icon-warning-circle"></i>
          <i v-else class="icon icon-warning-circle"></i>
        </div>

        <div class="ms-toast__body d-flex align-items-center">
          <div class="ms-toast__content">{{ state.message }}</div>
        </div>
      </div>
    </transition>
  </teleport>
</template>

<script setup>
import { reactive, ref, onBeforeUnmount } from 'vue'
const props = defineProps({
  duration: { type: Number, default: 5000 },
})

const state = reactive({ type: 'success', message: '' })
const visible = ref(false)
let timer = null

function show({ type = 'success', message = '', duration } = {}) {
  state.type = type
  state.message = message
  visible.value = true
  clearTimeout(timer)
  timer = setTimeout(hide, duration ?? props.duration)
}

function hide() {
  visible.value = false
}

onBeforeUnmount(() => clearTimeout(timer))
defineExpose({ show, hide })
</script>

<style scoped>
.ms-toast {
  position: fixed;
  top: 16px;
  left: 50%;
  transform: translateX(-50%);
  display: flex;
  align-items: center;
  height: 40px;
  border-radius: 4px;
  border: 1px solid #34b057;
  box-shadow: 0 4px 14px rgba(0, 0, 0, 0.08);
  overflow: hidden; 
  z-index: 9999;
}

.ms-toast__icon {
  width: 40px;
  height: 40px;
  display: flex;
  align-items: center;
  justify-content: center;
  color: #FFFFFF;
  background-color: #34b057; 
}

/* Phần nội dung bên phải */
.ms-toast__body {
  flex: 1; 
  background-color: #CCE4FF; /* default (info/other) */
  display: flex;
  align-items: center;
  justify-content: space-between;
  height: 100%;
  padding: 0 8px 0 12px;
}
/* Variant-specific body background colors */
.ms-toast.is-success .ms-toast__body { background-color: #9CD5B3; }
.ms-toast.is-error .ms-toast__body { background-color: #FACCCC; }
.ms-toast.is-warning .ms-toast__body { background-color: #FFEACC; }

/* Text message */
.ms-toast__content {
  margin-right: 12px;
  color: #000;
  font-size: 14px;
}

/* Close button */
.ms-toast__close {
  cursor: pointer;
  font-weight: bold;
  color: #000;
  font-size: 16px;
}

/* Variants */
.is-success {
  background-color: #34b057;
  border-color: #34b057;
  color: #ffffff;
}
.ms-toast__icon.is-success {
  background: #34b057;
  border-radius: 4px;
}
.ms-toast__icon.is-success .icon {
  font-size: 16px;
  line-height: 1;
}

.is-error {
  background: #feecec;
  border-color: #ef4444;
  color: #ffffff;
}
.ms-toast__icon.is-error {
  background: #ef4444;
}

.is-warning {
  background: #fef9e6;
  border-color: #eab308;
  color: #ffffff;
}
.ms-toast__icon.is-warning {
  background: #eab308;
}

.is-info {
  background: #e7f5ff;
  border-color: #0ea5e9;
  color: #ffffff;
}
.ms-toast__icon.is-info {
  background: #0ea5e9;
}

/* Animations */
.toast-fade-slide-enter-active,
.toast-fade-slide-leave-active {
  transition: all 0.25s ease;
}
.toast-fade-slide-enter-from,
.toast-fade-slide-leave-to {
  opacity: 0;
  transform: translateY(-8px);
}

.btn-close {
  background: none;
  border: none;
  font-size: 1.5rem;
  cursor: pointer;
  line-height: 1;
}
</style>
