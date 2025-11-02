<template>
  <aside class="filter-panel" role="complementary" aria-label="Bộ lọc" :style="panelStyle">
    <header class="filter-header">
      <h3 class="title">Bộ lọc</h3>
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
        <label
          v-for="col in filteredColumns"
          :key="col.field"
          class="checkbox-item"
        >
          <input
            class="checkbox"
            type="checkbox"
            :value="col.field"
            v-model="localSelected"
          />
          <span class="label">{{ col.header }}</span>
        </label>
      </div>
    </div>

    <footer class="filter-footer">
      <MsButton class="btn-white" @click="onClear">Bỏ lọc</MsButton>
      <MsButton class="btn-success" style="margin-left: 8px" @click="onApply">Áp dụng</MsButton>
    </footer>
  </aside>
</template>

<script setup>
import { computed, ref, watch } from 'vue'
import MsButton from '@/components/bases/ms-button/MsButton.vue'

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
  { deep: true }
)

const filteredColumns = computed(() => {
  const term = q.value.trim().toLowerCase()
  if (!term) return props.columns
  return props.columns.filter((c) =>
    (c.header || '').toString().toLowerCase().includes(term) ||
    (c.field || '').toString().toLowerCase().includes(term)
  )
})

function onClear() {
  localSelected.value = []
  emit('update:modelValue', [])
  emit('clear')
}

function onApply() {
  emit('update:modelValue', [...localSelected.value])
  emit('apply', [...localSelected.value])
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
  box-shadow: 0 2px 12px rgba(0,0,0,0.08);
  border: 1px solid #e5e7eb;
  display: flex;
  flex-direction: column;
  height: 100%;               /* match parent column height */
  max-height: 100%;           /* never exceed parent */
  overflow: hidden;           /* internal areas manage their own scroll */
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
  font-size: 24px;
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
  overflow: hidden;            /* contain internal scroll */
  display: flex;
  flex-direction: column;
  flex: 1 1 auto;              /* fill available height between header and footer */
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
  padding-right: 8px; /* space for scrollbar */
  overflow-y: auto;             /* vertical scroll when long */
  flex: 1 1 auto;               /* take remaining height for scrolling */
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

/* Responsive: on very narrow screens, shrink width */
@media (max-width: 576px) {
  .filter-panel {
    width: 280px;
  }
}
</style>
