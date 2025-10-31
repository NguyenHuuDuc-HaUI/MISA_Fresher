<template>
  <!-- Sử dụng v-bind để truyền toàn bộ thuộc tính động -->
  <button :id="id" :type="type" class="btn" :class="class" @click="onClick" :disabled="disabled">
    <!-- Có thể dùng props label hoặc slot để linh hoạt -->
    <slot>{{ label }}</slot>
  </button>
</template>

<script setup>
import { defineProps, defineEmits } from 'vue'

// Nhận các props từ bên ngoài
const props = defineProps({
  id: String,
  type: {
    type: String,
    default: 'button',
  },
  label: {
    type: String,
    default: 'Button',
  },
  class: {
    type: String,
    default: 'btn-success', // mặc định kiểu nút xanh
  },
  disabled: {
    type: Boolean,
    default: false,
  },
})

// Khai báo sự kiện click để cha có thể bắt được
const emit = defineEmits(['click'])

function onClick(event) {
  if (!props.disabled) emit('click', event)
}
</script>

<style scoped>
/* Có thể thêm style riêng nếu muốn */
.btn {
  display: inline-flex;
  padding: 8px 16px;
  height: 36px;
  border: none;
  border-radius: 4px;
  align-items: center;
  gap: 8px;
  justify-content: center;
  font-family: 'Inter', sans-serif;
  font-size: 14px;
  color: #ffffff;
}
.btn-primary {
  background-color: #007aff;
}
.btn-primary:hover {
  background-color: #3395ff;
  cursor: pointer;
}
.btn-success {
  background-color: #34b057;
}
.btn-success:hover {
  background-color: #02b936;
  cursor: pointer;
}
.btn-success:active {
  background-color: #198f3b;
}
.btn-success:disabled {
  background-color: #34b057;
  opacity: 0.6;
}
.btn-danger {
  background-color: #e54848;
}
.btn-danger:hover {
  background-color: #ff0000;
  cursor: pointer;
}
.btn-warning {
  background-color: #ff9800;
}
.btn-warning:hover {
  background-color: #ffad33;
  cursor: pointer;
}
.btn-white {
  background-color: #ffffff;
  color: #212121;
}
.btn-white:hover {
  background-color: #ffffff;
  cursor: pointer;
  border: 1px solid #02b936;
  color: #02b936;
}
.btn.disable,
.btn:disabled {
  opacity: 0.6;
  cursor: not-allowed;
  pointer-events: none;
}
</style>
