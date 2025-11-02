<template>
  <div class="btn-split" :class="curClass">
    <button class="btn btn-main" :disabled="disabled" @click="onPrimaryClick">
      <slot>{{ label }}</slot>
    </button>
    <button v-if="!hideToggle" class="btn btn-toggle" :disabled="disabled" @click.stop="toggle">
      <i class="icon icon-chevron-down"></i>
    </button>

    <ul v-if="open" class="dropdown" @click.stop>
      <li
        v-for="(item, idx) in items"
        :key="item.value ?? idx"
        :class="['dropdown-item', item.class, item.variant ? `is-${item.variant}` : '']"
        @click="onSelect(item)"
      >
        <i v-if="item.icon" class="icon" :class="item.icon"></i>
        <span class="dropdown-label">{{ item.label || item.text || item.value }}</span>
      </li>
    </ul>
  </div>
</template>

<script setup>
import { ref, onMounted, onBeforeUnmount } from 'vue'

const props = defineProps({
  label: { type: String, default: 'Thêm mới' },
  items: { type: Array, default: () => [] },
  curClass: { type: String, default: 'btn-success' }, // matches MsButton curClasss
  disabled: { type: Boolean, default: false },
  // Nếu true, chuyển đổi menu thả xuống thay vì phát ra lệnh nhấp chuột chính
  primaryToggles: { type: Boolean, default: false },
  // Ẩn nút chuyển đổi chevron để làm cho điều khiển trông giống như một menu nút đơn
  hideToggle: { type: Boolean, default: false },
})

const emit = defineEmits(['primary-click', 'select'])

const open = ref(false)

function toggle() {
  if (props.disabled) return
  open.value = !open.value
}
function close() {
  open.value = false
}

function onPrimaryClick(e) {
  if (props.disabled) return
  if (props.primaryToggles) {
    // Ngăn chặn trình xử lý nhấp chuột cửa sổ toàn cầu đóng ngay lập tức menu thả xuống
    // khi nút chính hoạt động như một công tắc.
    e?.stopPropagation?.()
    toggle()
  } else {
    emit('primary-click', e)
  }
}

function onSelect(item) {
  emit('select', item)
  close()
}

function onWindowClick() {
  close()
}

onMounted(() => {
  window.addEventListener('click', onWindowClick)
})

onBeforeUnmount(() => {
  window.removeEventListener('click', onWindowClick)
})
</script>

<style scoped>
.btn-split {
  position: relative;
  display: inline-flex;
  align-items: center;
  margin-left: 16px; /* match MsButton spacing */
}

/* base button look, mimicking MsButton */
.btn {
  display: inline-flex;
  padding: 8px 12px;
  height: 36px;
  border: none;
  border-radius: 4px;
  align-items: center;
  justify-content: center;
  color: #ffffff;
  font-size: 14px;
  font-family: 'Inter', sans-serif;
}

.btn-main {
  border-radius: 4px 0 0 4px;
  gap: 8px;
}
.btn-toggle {
  width: 34px;
  border-left: 1px solid rgba(0, 0, 0, 0.1);
  border-radius: 0 4px 4px 0;
}

/* curClasss (copy of MsButton palette) */
.btn-split.btn-success .btn-main,
.btn-split.btn-success .btn-toggle {
  background-color: #34b057;
}
.btn-split.btn-success .btn-main:hover,
.btn-split.btn-success .btn-toggle:hover {
  background-color: #02b936;
  cursor: pointer;
}
.btn-split.btn-success .btn-main:active,
.btn-split.btn-success .btn-toggle:active {
  background-color: #198f3b;
}

.btn-split.btn-primary .btn-main,
.btn-split.btn-primary .btn-toggle {
  background-color: #007aff;
}
.btn-split.btn-primary .btn-main:hover,
.btn-split.btn-primary .btn-toggle:hover {
  background-color: #3395ff;
  cursor: pointer;
}

.btn-split.btn-white .btn-main,
.btn-split.btn-white .btn-toggle {
  background-color: #ffffff;
  color: #212121;
}
.btn-split.btn-white .btn-main:hover,
.btn-split.btn-white .btn-toggle:hover {
  background-color: #f0f0f0;
  cursor: pointer;
}

.btn:disabled {
  opacity: 0.6;
  cursor: not-allowed;
  pointer-events: none;
}

/* dropdown */
.dropdown {
  position: absolute;
  top: calc(100% + 4px);
  right: 0;
  min-width: 250px;
  background: #fff;
  color: #212121;
  border: 1px solid #e5e5e5;
  border-radius: 6px;
  box-shadow: 0 6px 18px rgba(0, 0, 0, 0.12);
  padding: 6px 0;
  z-index: 1000;
}
.dropdown-item {
  list-style: none;
  padding: 8px 12px;
  cursor: pointer;
  display: flex;
  align-items: center;
}
.dropdown-item:hover {
  background: #eefff3;
}

.dropdown-item .icon {
  font-size: 16px;
  margin-right: 12px;
}
.dropdown-label {
  line-height: 20px;
}

/* Variants */
.dropdown-item.is-danger {
  color: #e54848; /* danger text/icon */
}
</style>
