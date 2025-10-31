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
        <div class="ms-toast__content">{{ state.message }}</div>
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
  display: inline-flex;
  align-items: center;
  gap: 10px;
  padding: 10px 14px;
  border-radius: 8px;
  border: 1px solid transparent;
  background: #f3f4f6; /* default */
  color: #111827;
  box-shadow: 0 4px 14px rgba(0, 0, 0, 0.08);
  z-index: 9999;
}
.ms-toast__icon {
  width: 28px;
  height: 28px;
  display: inline-flex;
  align-items: center;
  justify-content: center;
  border-radius: 6px;
  color: #fff;
}
.ms-toast__content {
  font-weight: 600;
}

/* Variants */
.is-success {
  background-color: #34b057;
  border-color: #34b057;
  color: #FFFFFF;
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
  color: #7f1d1d;
}
.ms-toast__icon.is-error {
  background: #ef4444;
}

.is-warning {
  background: #fef9e6;
  border-color: #eab308;
  color: #713f12;
}
.ms-toast__icon.is-warning {
  background: #eab308;
}

.is-info {
  background: #e7f5ff;
  border-color: #0ea5e9;
  color: #0c4a6e;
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
</style>
