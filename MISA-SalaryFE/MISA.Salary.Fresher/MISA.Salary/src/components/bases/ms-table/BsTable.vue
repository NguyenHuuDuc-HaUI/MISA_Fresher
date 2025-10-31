<template>
  <div class="bs-table-wrapper">
    <!-- Table Scrollable Area -->
    <div class="table-scroll" ref="tableScrollWrapper">
      <table class="bs-table" :style="{ minWidth: minTableWidth }">
        <thead>
          <tr>
            <th v-for="col in columns" :key="col.field"
                :class="['sortable', sortField === col.field ? 'sorted' : '', col.headerClass]"
                @click="onHeaderClick(col)"
                :style="{ background: '#F2F2F2', cursor: col.sortable ? 'pointer' : 'default' }">
              <slot :name="`th-${col.field}`" :column="col">
                {{ col.title }}
                <span v-if="col.sortable"
                      class="sort-icon"
                      :class="getSortIconClass(col.field)"></span>
              </slot>
            </th>
          </tr>
        </thead>
        <tbody>
          <tr v-for="(row, rowIdx) in pagedData" :key="row[dataKey] ?? rowIdx">
            <td v-for="col in columns" :key="col.field">
              <slot :name="`td-${col.field}`" :row="row" :column="col">{{ row[col.field] }}</slot>
            </td>
          </tr>
          <tr v-if="pagedData.length === 0">
            <td :colspan="columns.length" class="empty-message">{{ emptyMessage }}</td>
          </tr>
        </tbody>
      </table>
    </div>

    <!-- Footer: Horizontal Scrollbar + Pagination -->
    <div class="bs-table-footer d-flex align-items-center justify-content-between">
      <span>Tổng: <b>{{ totalRecords }}</b> bản ghi</span>
      <div class="table-pagination d-flex align-items-center">
        <label v-if="showRowsDropdown" for="recordsPerPage">Số bản ghi/trang</label>
        <select v-if="showRowsDropdown" id="recordsPerPage" class="form-select" v-model="internalRowsPerPage" @change="changeRowsPerPage">
          <option v-for="opt in rowsPerPageOptions" :key="opt" :value="opt">{{ opt }}</option>
        </select>
        <span>{{ pageRangeLabel }}</span>
        <button class="table-action-btn" :disabled="currentPage===1" @click="goToPrevPage"><i class="fa-solid fa-chevron-left"></i></button>
        <button class="table-action-btn" :disabled="currentPage===maxPage" @click="goToNextPage"><i class="fa-solid fa-chevron-right"></i></button>
      </div>
      <!-- External horizontal scrollbar for sticky bottom -->
      <div class="external-scroll-wrapper" ref="hScroll" @scroll="onHScroll">
        <div class="external-scroll-inner" ref="hScrollInner" />
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref, onMounted, nextTick, watch, computed } from 'vue'

const props = defineProps({
  columns: { type: Array, required: true }, // [{title, field, sortable, headerClass}]
  data: { type: Array, default: () => [] },
  dataKey: { type: String, default: 'id' },
  totalRecords: { type: Number, default: 0 },
  rowsPerPage: { type: Number, default: 25 },
  rowsPerPageOptions: { type: Array, default: () => [25,50,100] },
  emptyMessage: { type: String, default: 'Không có bản ghi' },
  sortDefault: { type: [String, null], default: '' },
  sortOrderDefault: { type: String, default: 'asc' }, // or 'desc'
  showRowsDropdown: { type: Boolean, default: true },
})

const emit = defineEmits(['update:sort', 'update:page', 'update:rowsPerPage'])

/* Sorting */
const sortField = ref(props.sortDefault)
const sortOrder = ref(props.sortOrderDefault) // 'asc' | 'desc'
function onHeaderClick(col) {
  if (!col.sortable) return
  if (sortField.value === col.field) {
    sortOrder.value = sortOrder.value === 'asc' ? 'desc' : 'asc'
  } else {
    sortField.value = col.field
    sortOrder.value = 'asc'
  }
  emit('update:sort', { field: sortField.value, order: sortOrder.value })
}
function getSortIconClass(field) {
  if (sortField.value !== field) return ''
  return sortOrder.value === 'asc' ? 'fa-solid fa-sort-up' : 'fa-solid fa-sort-down'
}

/* Pagination */
const currentPage = ref(1)
const internalRowsPerPage = ref(props.rowsPerPage)
watch(() => props.rowsPerPage, (v) => internalRowsPerPage.value = v)

const maxPage = computed(() => Math.max(1, Math.ceil(props.totalRecords / internalRowsPerPage.value)))
const pagedData = computed(() => {
  const start = (currentPage.value - 1) * internalRowsPerPage.value
  return props.data.slice(start, start + internalRowsPerPage.value)
})
const pageRangeLabel = computed(() => {
  const start = (currentPage.value - 1) * internalRowsPerPage.value + 1
  const end = Math.min(start + internalRowsPerPage.value - 1, props.totalRecords)
  return `${start} - ${end} bản ghi`
})
function goToPrevPage() {
  if (currentPage.value > 1) {
    currentPage.value--
    emit('update:page', currentPage.value)
  }
}
function goToNextPage() {
  if (currentPage.value < maxPage.value) {
    currentPage.value++
    emit('update:page', currentPage.value)
  }
}
function changeRowsPerPage() {
  currentPage.value = 1 // Reset về trang 1
  emit('update:rowsPerPage', internalRowsPerPage.value)
}
// Scrollbar ngang bottom sync
const tableScrollWrapper = ref(null)
const hScroll = ref(null)
const hScrollInner = ref(null)
const minTableWidth = '900px' // change as needed
function updateExternalScrollWidth() {
  if (!tableScrollWrapper.value || !hScrollInner.value) return
  const scrollEl = tableScrollWrapper.value.querySelector('table')
  if (!scrollEl) return
  hScrollInner.value.style.width = scrollEl.scrollWidth + 'px'
  hScroll.value.scrollLeft = tableScrollWrapper.value.scrollLeft
}
function onHScroll() {
  if (!tableScrollWrapper.value || !hScroll.value) return
  tableScrollWrapper.value.scrollLeft = hScroll.value.scrollLeft
}
onMounted(() => {
  nextTick(() => updateExternalScrollWidth())
  window.addEventListener('resize', updateExternalScrollWidth)
})
watch(() => props.data, () => nextTick(updateExternalScrollWidth))
watch(() => props.columns, () => nextTick(updateExternalScrollWidth))
</script>

<style scoped>
.bs-table-wrapper {
  display: flex;
  flex-direction: column;
  height: 100%;
  min-height: 0;
}
.table-scroll {
  width: 100%;
  overflow-x: auto;
  overflow-y: auto;
  border: 1px solid #f0f0f0;
  border-radius: 6px;
  -webkit-overflow-scrolling: touch;
  flex: 1 1 0;
  min-height: 0;
}
.bs-table {
  width: 100%;
  border-collapse: separate;
  border-spacing: 0;
  font-size: 14px;
  min-width: 900px;
}
.bs-table th, .bs-table td {
  padding: 10px 8px;
  border-bottom: 1px solid #f0f0f0;
  text-align: left;
  vertical-align: middle;
  background: #fff;
  white-space: nowrap;
}
.bs-table th {
  font-weight: bold;
  background: #F2F2F2;
  position: sticky;
  top: 0;
  z-index: 2;
}
.bs-table .sortable {
  user-select: none;
}
.bs-table .sortable:hover {
  background: #e9ecef;
}
.bs-table .sort-icon {
  margin-left: 6px;
  color: #888;
}
.bs-table-footer {
  font-size: 14px;
  margin-top: 8px;
  display: flex;
  align-items: center;
  justify-content: space-between;
  position: relative;
  z-index: 20;
  background: #fff;
  gap: 12px;
}
.table-pagination {
  display: flex;
  align-items: center;
  gap: 8px;
}
.table-pagination select {
  padding: 2px 8px;
  border-radius: 4px;
  border: 1px solid #e0e0e0;
  font-size: 14px;
}
.table-action-btn {
  background: #f5f6fa;
  border: none;
  border-radius: 6px;
  padding: 6px 8px;
  cursor: pointer;
  font-size: 14px;
  color: #888;
}
.table-action-btn:disabled {
  cursor: not-allowed;
  color: #ccc;
}
.external-scroll-wrapper {
  height: 12px;
  overflow-x: auto;
  overflow-y: hidden;
  position: absolute;
  left: 0;
  right: 0;
  bottom: 0;
  background: transparent;
  z-index: 15;
}
.external-scroll-inner {
  height: 1px;
  width: 0;
}
.empty-message {
  text-align: center;
  color: #888;
}
</style>