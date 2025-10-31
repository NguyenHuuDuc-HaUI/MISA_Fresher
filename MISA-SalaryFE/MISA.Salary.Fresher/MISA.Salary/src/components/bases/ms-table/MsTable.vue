<template>
  <div class="ms-table" :style="wrapperStyle">
    <div class="table-scroll" ref="scrollRef" :style="scrollStyle">
      <table class="table">
        <thead>
          <tr>
            <th v-if="selectable" class="col-select sticky-col">
              <input type="checkbox" :checked="allChecked" @change="toggleAll($event)" />
            </th>
            <th
              v-for="col in columns"
              :key="col.key"
              :style="getColStyle(col)"
              :class="[{ sortable: col.sortable }, `align-${col.align || 'left'}`]"
              @click="onSort(col)"
            >
              <div class="th-inner">
                <span class="th-label">{{ col.label }}</span>
                <span v-if="col.sortable" class="th-sort" :class="sortIconClass(col)"></span>
              </div>
            </th>
            <th v-if="showActions" class="col-actions">&nbsp;</th>
          </tr>
        </thead>
        <tbody>
          <tr
            v-for="row in pagedRows"
            :key="rowKeyValue(row)"
            class="tb-row"
            @mouseenter="hoveredKey = rowKeyValue(row)"
            @mouseleave="hoveredKey = null"
          >
            <td v-if="selectable" class="col-select sticky-col">
              <input type="checkbox" :checked="isChecked(row)" @change="toggleRow(row, $event)" />
            </td>
            <td
              v-for="col in columns"
              :key="col.key"
              :class="[`align-${col.align || 'left'}`]"
              :style="getColStyle(col)"
            >
              <slot :name="`cell-${col.key}`" :row="row" :value="row[col.key]">{{
                row[col.key]
              }}</slot>
            </td>
            <td v-if="showActions" class="col-actions">
              <div class="row-actions" :class="{ visible: hoveredKey === rowKeyValue(row) }">
                <button class="icon-btn edit" title="Sửa" @click.stop="$emit('edit', row)">
                  <i class="icon icon-pencil"></i>
                </button>
                <button class="icon-btn del" title="Xóa" @click.stop="$emit('delete', row)">
                  <i class="icon icon-delete"></i>
                </button>
              </div>
            </td>
          </tr>
          <tr v-if="!pagedRows.length">
            <td
              :colspan="columns.length + (selectable ? 1 : 0) + (showActions ? 1 : 0)"
              class="empty"
            >
              Không có dữ liệu
            </td>
          </tr>
        </tbody>
      </table>
    </div>

    <div class="table-footer">
      <div class="footer-left">
        Tổng số bản ghi: <b>{{ total }}</b>
      </div>
      <div class="footer-right">
        <span class="mr-8">Số bản ghi/trang</span>
        <select class="page-size" :value="pageSize" @change="onPageSize($event)">
          <option v-for="s in pageSizeOptions" :key="s" :value="s">{{ s }}</option>
        </select>
        <span class="ml-12">{{ fromRecord }} - {{ toRecord }} bản ghi</span>
        <button class="pager" :disabled="page <= 1" @click="$emit('page-change', page - 1)">
          «
        </button>
        <button
          class="pager"
          :disabled="page >= totalPages"
          @click="$emit('page-change', page + 1)"
        >
          »
        </button>
      </div>
    </div>
  </div>
</template>

<script setup>
import { computed, ref } from 'vue'

const props = defineProps({
  columns: { type: Array, required: true },
  rows: { type: Array, default: () => [] },
  rowKey: { type: [String, Function], default: 'id' },
  height: { type: [String, Number], default: 480 },
  selectable: { type: Boolean, default: false },
  showActions: { type: Boolean, default: true },
  // sorting
  serverSort: { type: Boolean, default: false },
  sortKey: { type: String, default: '' },
  sortDir: { type: String, default: '' }, // '', 'asc', 'desc'
  // paging
  total: { type: Number, default: 0 },
  page: { type: Number, default: 1 },
  pageSize: { type: Number, default: 100 },
  pageSizeOptions: { type: Array, default: () => [20, 50, 100] },
})

const emit = defineEmits([
  'sort-change',
  'page-change',
  'page-size-change',
  'edit',
  'delete',
  'update:sortKey',
  'update:sortDir',
])

const hoveredKey = ref(null)
const checkedSet = ref(new Set())

const internalSortKey = ref(props.sortKey)
const internalSortDir = ref(props.sortDir) // '', 'asc', 'desc'

const sortIconClass = (col) => {
  const key = internalSortKey.value
  const dir = internalSortDir.value
  if (key !== col.key || !dir) return 'none'
  return dir === 'asc' ? 'asc' : 'desc'
}

function onSort(col) {
  if (!col.sortable) return
  // cycle: '' -> 'asc' -> 'desc' -> ''
  if (internalSortKey.value !== col.key) {
    internalSortKey.value = col.key
    internalSortDir.value = 'asc'
  } else {
    internalSortDir.value =
      internalSortDir.value === 'asc' ? 'desc' : internalSortDir.value === 'desc' ? '' : 'asc'
    if (!internalSortDir.value) internalSortKey.value = ''
  }
  emit('update:sortKey', internalSortKey.value)
  emit('update:sortDir', internalSortDir.value)
  emit('sort-change', { key: internalSortKey.value, dir: internalSortDir.value })
}

const sortedRows = computed(() => {
  if (props.serverSort || !internalSortKey.value || !internalSortDir.value) return props.rows
  const key = internalSortKey.value
  const dir = internalSortDir.value
  const arr = [...props.rows]
  arr.sort((a, b) => {
    const va = a[key]
    const vb = b[key]
    if (va == null && vb == null) return 0
    if (va == null) return dir === 'asc' ? -1 : 1
    if (vb == null) return dir === 'asc' ? 1 : -1
    if (typeof va === 'number' && typeof vb === 'number') return dir === 'asc' ? va - vb : vb - va
    return dir === 'asc'
      ? String(va).localeCompare(String(vb))
      : String(vb).localeCompare(String(va))
  })
  return arr
})

const totalPages = computed(() => Math.max(1, Math.ceil(props.total / props.pageSize)))
const fromRecord = computed(() => (props.total === 0 ? 0 : (props.page - 1) * props.pageSize + 1))
const toRecord = computed(() => Math.min(props.page * props.pageSize, props.total))

const pagedRows = computed(() => {
  // If server-side paging provided via props.rows already sliced, just return sortedRows
  // For client-side demo, slice here as fallback
  const start = (props.page - 1) * props.pageSize
  return sortedRows.value.slice(start, start + props.pageSize)
})

function onPageSize(e) {
  const s = Number(e.target.value)
  emit('page-size-change', s)
}

function rowKeyValue(row) {
  return typeof props.rowKey === 'function' ? props.rowKey(row) : row[props.rowKey]
}

// selection helpers
function isChecked(row) {
  return checkedSet.value.has(rowKeyValue(row))
}
const allChecked = computed(
  () => props.rows.length > 0 && checkedSet.value.size === props.rows.length,
)
function toggleRow(row, e) {
  const key = rowKeyValue(row)
  if (e.target.checked) checkedSet.value.add(key)
  else checkedSet.value.delete(key)
}
function toggleAll(e) {
  if (e.target.checked) {
    checkedSet.value = new Set(props.rows.map(rowKeyValue))
  } else {
    checkedSet.value.clear()
  }
}

// styles
const wrapperStyle = computed(() => ({}))
const scrollStyle = computed(() => ({
  maxHeight: typeof props.height === 'number' ? `${props.height}px` : props.height,
}))

function getColStyle(col) {
  const s = {}
  if (col.width) s.width = typeof col.width === 'number' ? `${col.width}px` : col.width
  return s
}
</script>

<style scoped>
*{
    font-size: 14px;
}
.ms-table {
  display: flex;
  flex-direction: column;
  border: 1px solid #e5e7eb;
  border-radius: 6px;
  background: #fff;
}
.table-scroll {
  overflow: auto;
}
.table {
  width: 100%;
  border-collapse: separate;
  border-spacing: 0;
  min-width: 800px;
}
thead th {
  position: sticky;
  top: 0;
  z-index: 2;
  background: #f7f7f7;
  border-bottom: 1px solid #e5e7eb;
  font-weight: 600;
  color: #374151;
  padding: 10px 12px;
  text-align: left;
}
tbody td {
  border-bottom: 1px solid #f1f5f9;
  padding: 10px 12px;
  color: #111827;
  white-space: nowrap;
}

.tb-row:hover {
  background: #eaf9f1;
}

.col-select {
  width: 36px;
  text-align: center;
}
.sticky-col {
  position: sticky;
  left: 0;
  background: #fff;
  z-index: 3;
}
.col-actions {
  width: 88px;
  position: sticky;
  right: 0;
  background: #fff;
  z-index: 3;
}

.row-actions {
  display: inline-flex;
  gap: 8px;
  opacity: 0;
  transition: opacity 0.15s ease;
  justify-content: flex-end;
  width: 100%;
}
.tb-row:hover .row-actions {
  opacity: 1;
}
.icon-btn {
  width: 28px;
  height: 28px;
  border-radius: 4px;
  border: 1px solid #e5e7eb;
  background: #fff;
  display: inline-flex;
  align-items: center;
  justify-content: center;
  cursor: pointer;
}
.icon-btn.edit:hover {
  border-color: #34b057;
  color: #34b057;
}
.icon-btn.del:hover {
  border-color: #ef4444;
  color: #ef4444;
}

.align-left {
  text-align: left;
}
.align-center {
  text-align: center;
}
.align-right {
  text-align: right;
}

.th-inner {
  display: inline-flex;
  align-items: center;
  gap: 6px;
}
.th-sort {
  width: 0;
  height: 0;
  border-left: 5px solid transparent;
  border-right: 5px solid transparent;
}
.th-sort.asc {
  border-bottom: 7px solid #374151;
}
.th-sort.desc {
  border-top: 7px solid #374151;
}
.th-sort.none {
  opacity: 0.25;
  border-top: 7px solid transparent;
}
.sortable {
  cursor: pointer;
}

.table-footer {
  position: sticky;
  bottom: 0;
  z-index: 2;
  display: flex;
  align-items: center;
  justify-content: space-between;
  padding: 10px 12px;
  border-top: 1px solid #e5e7eb;
  background: #fff;
}
.footer-left {
  color: #111827;
}
.footer-right {
  display: inline-flex;
  align-items: center;
  gap: 8px;
}
.page-size {
  height: 32px;
  border: 1px solid #e5e7eb;
  border-radius: 6px;
  padding: 0 8px;
}
.pager {
  height: 32px;
  min-width: 32px;
  border: 1px solid #e5e7eb;
  border-radius: 6px;
  background: #fff;
  cursor: pointer;
}
.pager:disabled {
  opacity: 0.5;
  cursor: not-allowed;
}
.mr-8 {
  margin-right: 8px;
}
.ml-12 {
  margin-left: 12px;
}
.empty {
  text-align: center;
  color: #6b7280;
  padding: 24px 12px;
}
</style>
