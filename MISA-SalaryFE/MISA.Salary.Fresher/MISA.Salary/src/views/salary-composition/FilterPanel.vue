<template>
  <aside class="filter-panel" role="complementary" aria-label="Bộ lọc" :style="panelStyle">
    <header class="filter-header">
      <h2 class="title">Bộ lọc</h2>
      <button class="close-btn" @click="$emit('close')">×</button>
    </header>

    <div class="filter-body">
      <div class="search-box">
        <i class="icon icon-search"></i>
        <input
          v-model="q"
          type="text"
          class="search-input"
          placeholder="Tìm kiếm"
          @keyup.enter="onApply"
        />
      </div>

      <div class="checkbox-list">
        <div v-for="col in filteredColumns" :key="col.field" class="checkbox-item">
          <MsCheckbox v-model="localSelected" :value="col.field">{{ col.header }}</MsCheckbox>
        </div>
      </div>
    </div>

    <footer class="filter-footer">
      <MsButton class="btn-white" @click="onClear">Bỏ lọc</MsButton>
      <MsButton class="btn-success" style="margin-left: 8px" @click="onApply">Áp dụng</MsButton>
    </footer>

    <!-- Modal thông báo placeholder chức năng -->
    <MsModal :show="infoVisible" title="Thông báo" width="520px" @close="closeInfo">
      <template #body>
        <span>Tính năng này đang được phát triển. Xin vui lòng quay lại sau.</span>
      </template>
      <template #footer>
        <MsButton class="btn-success" @click="closeInfo">Đóng</MsButton>
      </template>
    </MsModal>
  </aside>
</template>

<script setup>
import { computed, ref, watch } from 'vue'
import MsButton from '@/components/bases/ms-button/MsButton.vue'
import MsCheckbox from '@/components/bases/ms-checkbox/MsCheckbox.vue'
import MsModal from '@/components/bases/ms-modal/MsModal.vue'

const props = defineProps({
  columns: { type: Array, default: () => [] }, // [{ field, header }]
  modelValue: { type: Array, default: () => [] },
  height: { type: [Number, String], default: null },
})
const emit = defineEmits(['update:modelValue', 'apply', 'clear', 'close'])

const q = ref('')
const localSelected = ref([...(props.modelValue || [])])

watch(
  () => props.modelValue,
  (val) => {
    localSelected.value = [...(val || [])]
  },
  { deep: true },
)

const filteredColumns = computed(() => {
  const term = q.value.trim().toLowerCase()
  if (!term) return props.columns
  return props.columns.filter(
    (c) =>
      (c.header || '').toString().toLowerCase().includes(term) ||
      (c.field || '').toString().toLowerCase().includes(term),
  )
})

function onClear() {
  localSelected.value = []
  emit('update:modelValue', [])
  emit('clear')
}

function onApply() {
  // Hiển thị thông báo tính năng đang phát triển
  infoVisible.value = true
}

// Modal state & handlers
const infoVisible = ref(false)
function closeInfo() {
  infoVisible.value = false
}

const panelStyle = computed(() => {
  if (props.height === null || props.height === undefined || props.height === '') return {}
  const h = typeof props.height === 'number' ? `${props.height}px` : String(props.height)
  return { height: h, maxHeight: h }
})
</script>

<style scoped>
.filter-panel {
  width: 320px;
  max-width: 90vw;
  background: #fff;
  border-radius: 8px;
  box-shadow: 0 2px 12px rgba(0, 0, 0, 0.08);
  border: 1px solid #e5e7eb;
  display: flex;
  flex-direction: column;
  height: 100%;
  max-height: 100%;
  overflow: hidden;
}
.filter-header {
  display: flex;
  align-items: center;
  justify-content: space-between;
  padding: 12px 16px;
  border-bottom: 1px solid #eee;
}
.title {
  margin: 0;
  font-size: 20px;
  font-weight: 600;
  color: #212121;
}
.close-btn {
  background: none;
  border: none;
  font-size: 1.5rem;
  cursor: pointer;
  line-height: 1;
}
.filter-body {
  padding: 12px 12px 0 12px;
  overflow: hidden;
  display: flex;
  flex-direction: column;
  flex: 1 1 auto;
}
.search-box {
  position: relative;
}
.search-box .icon-search {
  position: absolute;
  left: 10px;
  top: 50%;
  transform: translateY(-50%);
  opacity: 0.7;
}
.search-input {
  width: 100%;
  height: 34px;
  padding: 0 12px 0 36px;
  border: 1px solid #d1d5db;
  border-radius: 4px;
  outline: none;
}
.checkbox-list {
  margin-top: 8px;
  padding-right: 8px;
  overflow-y: auto;
  flex: 1 1 auto;
}
.checkbox-item {
  display: flex;
  align-items: center;
  gap: 8px;
  padding: 8px 4px;
}
.checkbox-item .checkbox {
  width: 16px;
  height: 16px;
  background-color: #34b057;
}
.checkbox-item .label {
  flex: 1 1 auto;
}
.filter-footer {
  margin-top: auto;
  padding: 12px 16px;
  border-top: 1px solid #eee;
  display: flex;
  justify-content: space-between;
}

@media (max-width: 576px) {
  .filter-panel {
    width: 280px;
  }
}
</style>
