<template>
  <div class="base-table" ref="wrapper" :style="{ height: containerHeight }">
    <div class="base-table-content">
      <div class="table-scroll-wrapper" ref="tableWrapper">
        <DataTable
          ref="dt"
          :value="pagedValue"
          :dataKey="dataKey"
          :filters="internalFilters"
          :rows="internalRows"
          :rowsPerPageOptions="rowsPerPageOptions"
          scrollable
          scrollDirection="vertical"
          :scrollHeight="scrollHeight"
          class="datatable-flex datatable-scroll"
          :emptyMessage="emptyMessage"
          @row-click="onRowClick"
        >
          <!-- selection checkbox column using MsCheckbox -->
          <Column v-if="selectable" :exportable="false" style="width: 3rem">
            <template #header>
              <span @click.stop>
                <MsCheckbox
                  :modelValue="allSelectedOnPage"
                  :indeterminate="someSelectedOnPage"
                  @change="onToggleAll"
                />
              </span>
            </template>
            <template #body="{ data }">
              <span @click.stop>
                <MsCheckbox
                  :modelValue="isSelected(data)"
                  @change="(val) => onToggleRow(data, val === true)"
                />
              </span>
            </template>
          </Column>

          <!-- dynamic columns -->
          <Column
            v-for="col in columns"
            :key="col.field"
            :field="col.field"
            :header="col.header"
            :sortable="!!col.sortable"
            :style="{ minWidth: col.minWidth || '12rem' }"
            :frozen="!!col.frozen"
            :alignFrozen="col.alignFrozen || undefined"
          >
            <template #body="slotProps">
              <!-- Wrap cell content to auto-generate native tooltip (title) from visible text -->
              <span class="cell-text" v-title-text>
                <template v-if="$slots[`body-${col.field}`]">
                  <slot :name="`body-${col.field}`" v-bind="slotProps" />
                </template>
                <template v-else>
                  {{ resolveCellValue(slotProps.data, col.field) }}
                </template>
              </span>
            </template>
          </Column>

          <!-- actions column (show on row hover, sticky to right by default) -->
          <Column
            v-if="$slots.actions"
            :exportable="false"
            :frozen="actionsSticky"
            alignFrozen="right"
            style="min-width: 10rem"
          >
            <template #body="slotProps">
              <div class="row-actions" :class="{ 'row-actions--always': !actionsHover }">
                <slot name="actions" v-bind="slotProps" />
              </div>
            </template>
          </Column>
        </DataTable>
      </div>
    </div>

    <!-- Sticky footer + external horizontal scrollbar + compact paginator controls -->
    <div class="base-table-footer">
      <div class="footer-left">
        Tổng số bản ghi: <b style="font-weight: bold">{{ totalRecords }}</b>
      </div>

      <!-- external horizontal scrollbar area + compact controls -->
      <div class="footer-right-area">
        <!-- external horizontal scrollbar (synchronized with table body) -->
        <div class="external-scroll-wrapper" ref="hScroll" @scroll="onHScroll">
          <!-- inner element's width will be set dynamically to match table scrollWidth -->
          <div class="external-scroll-inner" ref="hScrollInner"></div>
        </div>

        <!-- compact controls placed to the right -->
        <div class="footer-controls">
          <span class="rows-label">Số bản ghi/trang</span>
          <Select
            v-model="internalRows"
            :options="rowsPerPageOptions"
            class="rows-select"
            :pt="{ root: { class: 'rows-select-root' } }"
          />

          <span class="page-report" style="font-weight: bold"
            >{{ displayStart }} - {{ displayEnd }} <span>bản ghi</span></span
          >

          <button
            class="nav-btn"
            :disabled="isFirstPage"
            @click="goPrev"
            aria-label="Trang trước"
            title="Trước"
          >
            <i class="icon icon-chevron-left"></i>
          </button>
          <button
            class="nav-btn"
            :disabled="isLastPage"
            @click="goNext"
            aria-label="Trang sau"
            title="Sau"
          >
            <i class="icon icon-chevron-right"></i>
          </button>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref, watch, computed, onMounted, onBeforeUnmount, nextTick } from 'vue'
import DataTable from 'primevue/datatable'
import Column from 'primevue/column'
import Select from 'primevue/select'
import { FilterMatchMode } from '@primevue/core/api'
import MsCheckbox from '@/components/bases/ms-checkbox/MsCheckbox.vue'

const props = defineProps({
  value: { type: Array, default: () => [] },
  columns: { type: Array, default: () => [] },
  selection: { type: [Array, Object, null], default: null },
  dataKey: { type: String, default: 'id' },
  paginator: { type: Boolean, default: true },
  rows: { type: Number, default: 100 },
  rowsPerPageOptions: { type: Array, default: () => [15, 25, 50, 100] },
  paginatorTemplate: {
    type: String,
    default: 'FirstPageLink PrevPageLink PageLinks NextPageLink LastPageLink RowsPerPageDropdown',
  },
  currentPageReportTemplate: { type: String, default: '{first} - {last} bản ghi' },
  filters: { type: Object, default: null },
  title: { type: String, default: 'Manage Items' },
  scrollHeight: { type: String, default: 'flex' },
  searchable: { type: Boolean, default: true },
  selectable: { type: Boolean, default: true },
  emptyMessage: { type: String, default: 'Không có bản ghi' },
  // if false, actions are always visible; if true, only on row hover
  actionsHover: { type: Boolean, default: true },
  // keep actions column visible at the right edge on horizontal scroll
  actionsSticky: { type: Boolean, default: true },
  // If provided, overrides automatic viewport-based height (e.g., use inside modals)
  explicitHeight: { type: String, default: null },
  // Optional guard callback to allow/deny selecting a row. Signature: (row) => boolean
  selectionGuard: { type: Function, default: null },
})

const emit = defineEmits([
  'update:selection',
  'update:filters',
  'page-change',
  'row-click',
  // Emitted when a selection action is prevented by selectionGuard
  'selection-blocked',
])

// Helper to resolve plain text value for a cell when no custom slot provided
function resolveCellValue(row, field) {
  if (!row) return ''
  const val = row[field]
  if (val === null || val === undefined) return ''
  try {
    return String(val)
  } catch {
    return ''
  }
}

// Directive: set native title to the element's visible text content
function updateTitle(el) {
  const txt = (el.textContent || '').replace(/\s+/g, ' ').trim()
  if (txt) el.setAttribute('title', txt)
  else el.removeAttribute('title')
}
const vTitleText = {
  mounted(el) {
    // slight delay to ensure slot/content rendered
    requestAnimationFrame(() => updateTitle(el))
  },
  updated(el) {
    requestAnimationFrame(() => updateTitle(el))
  },
}

// selection handling
const internalSelection = ref(props.selection)
watch(
  () => props.selection,
  (v) => (internalSelection.value = v),
)
watch(internalSelection, (v) => emit('update:selection', v))

// filters handling
const defaultFilters = () => ({
  global: { value: null, matchMode: FilterMatchMode.CONTAINS },
})
const internalFilters = ref(props.filters ?? defaultFilters())
watch(
  () => props.filters,
  (v) => (internalFilters.value = v ?? defaultFilters()),
)
watch(internalFilters, (v) => emit('update:filters', v), { deep: true })

// pagination state
const currentPage = ref(1)
const internalRows = ref(props.rows)
watch(
  () => props.rows,
  (v) => (internalRows.value = v),
)

// When rows-per-page changes via the compact control, clamp page and emit
watch(
  () => internalRows.value,
  (v) => {
    if (typeof v !== 'number' || v <= 0) return
    const maxPage = Math.max(1, Math.ceil((totalRecords.value || 0) / v))
    if (currentPage.value > maxPage) currentPage.value = maxPage
    emit('page-change', { page: currentPage.value, rows: v })
  },
)

// paging compute
const totalRecords = computed(() => props.value?.length ?? 0)
const startIndex = computed(() => (currentPage.value - 1) * internalRows.value)
const endIndex = computed(() =>
  Math.min(currentPage.value * internalRows.value, totalRecords.value),
)
const pagedValue = computed(() => {
  if (!props.paginator) return props.value
  return (props.value || []).slice(startIndex.value, endIndex.value)
})

// Selection helpers for custom MsCheckbox column
const keyOf = (row) => (row && props.dataKey ? row[props.dataKey] : row)
const selectionKeySet = computed(() => {
  const arr = Array.isArray(internalSelection.value) ? internalSelection.value : []
  return new Set(arr.map((r) => keyOf(r)))
})
function isSelected(row) {
  const key = keyOf(row)
  return selectionKeySet.value.has(key)
}
const allSelectedOnPage = computed(() => {
  const list = pagedValue.value || []
  if (list.length === 0) return false
  return list.every((r) => isSelected(r))
})
const someSelectedOnPage = computed(() => {
  const list = pagedValue.value || []
  const any = list.some((r) => isSelected(r))
  return any && !allSelectedOnPage.value
})
function onToggleRow(row, checked) {
  // If trying to select and guard denies, block and notify
  if (checked && typeof props.selectionGuard === 'function') {
    try {
      const ok = props.selectionGuard(row)
      if (!ok) {
        emit('selection-blocked', { row })
        return
      }
    } catch (e) {
      // if guard throws, treat as blocked just in case
      emit('selection-blocked', { row, error: e })
      return
    }
  }
  const current = Array.isArray(internalSelection.value) ? [...internalSelection.value] : []
  const key = keyOf(row)
  const idx = current.findIndex((r) => keyOf(r) === key)
  if (checked && idx === -1) current.push(row)
  if (!checked && idx !== -1) current.splice(idx, 1)
  internalSelection.value = current
}
function onToggleAll(checked) {
  const page = pagedValue.value || []
  if (!checked) {
    // deselect all rows on current page
    const toRemove = new Set(page.map((r) => keyOf(r)))
    const current = Array.isArray(internalSelection.value) ? [...internalSelection.value] : []
    internalSelection.value = current.filter((r) => !toRemove.has(keyOf(r)))
  } else {
    // select all rows on current page (respect selectionGuard)
    const current = Array.isArray(internalSelection.value) ? [...internalSelection.value] : []
    const present = new Set(current.map((r) => keyOf(r)))
    let blocked = false
    page.forEach((r) => {
      const k = keyOf(r)
      if (present.has(k)) return
      if (typeof props.selectionGuard === 'function') {
        let ok = true
        try {
          ok = props.selectionGuard(r)
        } catch (e) {
          ok = false
        }
        if (!ok) {
          blocked = true
          return
        }
      }
      current.push(r)
    })
    internalSelection.value = current
    if (blocked) emit('selection-blocked', { scope: 'page' })
  }
}

function onPageChange(event) {
  if (typeof event.page === 'number') currentPage.value = event.page + 1
  if (typeof event.rows === 'number') {
    internalRows.value = event.rows
    const maxPage = Math.max(1, Math.ceil(totalRecords.value / internalRows.value || 1))
    if (currentPage.value > maxPage) currentPage.value = maxPage
  }
  emit('page-change', { page: currentPage.value, rows: internalRows.value })
}

// Compact controls helpers
const maxPage = computed(() =>
  Math.max(1, Math.ceil((totalRecords.value || 0) / (internalRows.value || 1))),
)
const isFirstPage = computed(() => currentPage.value <= 1)
const isLastPage = computed(() => currentPage.value >= maxPage.value)
const displayStart = computed(() => (totalRecords.value === 0 ? 0 : startIndex.value + 1))
const displayEnd = computed(() => endIndex.value)

function goPrev() {
  if (currentPage.value > 1) {
    currentPage.value -= 1
    emit('page-change', { page: currentPage.value, rows: internalRows.value })
  }
}
function goNext() {
  if (currentPage.value < maxPage.value) {
    currentPage.value += 1
    emit('page-change', { page: currentPage.value, rows: internalRows.value })
  }
}

// Refs for syncing scroll
const wrapper = ref(null)
const tableWrapper = ref(null)
const containerHeight = ref('auto')
const hScroll = ref(null)
const hScrollInner = ref(null)

let tableBodyEl = null
let tableHeaderEl = null
let syncing = false

const updateHeight = () => {
  if (props.explicitHeight) {
    containerHeight.value = props.explicitHeight
    return
  }
  if (!wrapper.value) return
  const rect = wrapper.value.getBoundingClientRect()
  const top = rect.top < 0 ? 0 : rect.top
  containerHeight.value = `calc(100vh - 24px - ${top}px)`
}

function updateExternalScrollWidth() {
  // find scrollable body element generated by PrimeVue
  if (!tableWrapper.value) return
  tableBodyEl = tableWrapper.value.querySelector('.p-datatable-scrollable-body')
  tableHeaderEl = tableWrapper.value.querySelector('.p-datatable-scrollable-header')
  if (!tableBodyEl || !hScrollInner.value) return
  // set external inner width to match table scrollWidth
  const sw = tableBodyEl.scrollWidth
  hScrollInner.value.style.width = `${sw}px`
  // set external scrollLeft to current body scrollLeft (keeps sync on resize)
  if (hScroll.value) hScroll.value.scrollLeft = tableBodyEl.scrollLeft
}

function onBodyScroll() {
  if (!tableBodyEl || !hScroll.value) return
  if (syncing) return
  syncing = true
  hScroll.value.scrollLeft = tableBodyEl.scrollLeft
  // sync header horizontal position too
  if (tableHeaderEl) {
    // header often contains inner box with same scrollLeft; set scrollLeft
    const headerScrollable =
      tableHeaderEl.querySelector('.p-datatable-scrollable-header-box') || tableHeaderEl
    headerScrollable.scrollLeft = tableBodyEl.scrollLeft
  }
  // next tick release syncing flag
  requestAnimationFrame(() => (syncing = false))
}

function onHScroll() {
  if (!tableBodyEl || !hScroll.value) return
  if (syncing) return
  syncing = true
  tableBodyEl.scrollLeft = hScroll.value.scrollLeft
  if (tableHeaderEl) {
    const headerScrollable =
      tableHeaderEl.querySelector('.p-datatable-scrollable-header-box') || tableHeaderEl
    headerScrollable.scrollLeft = hScroll.value.scrollLeft
  }
  requestAnimationFrame(() => (syncing = false))
}

function onRowClick(event) {
  emit('row-click', event)
}

onMounted(() => {
  updateHeight()
  window.addEventListener('resize', updateHeight)

  // wait DOM update to find DataTable generated elements
  nextTick(() => {
    // initial find
    updateExternalScrollWidth()

    // attach body scroll listener
    if (tableWrapper.value) {
      tableBodyEl = tableWrapper.value.querySelector('.p-datatable-scrollable-body')
      tableHeaderEl = tableWrapper.value.querySelector('.p-datatable-scrollable-header')
    }
    if (tableBodyEl) {
      // hide native horizontal scrollbar visually but keep ability to scroll via scrollLeft
      // we set overflow-x: hidden via CSS, but still need to listen to scroll events (vertical or programmatic horizontal)
      tableBodyEl.addEventListener('scroll', onBodyScroll, { passive: true })
    }

    // watch for window resize and also observe tableBody size changes to update ext scrollbar width
    window.addEventListener('resize', updateExternalScrollWidth)

    // MutationObserver to handle column width changes / data changes that affect scrollWidth
    const moTarget = tableWrapper.value
    if (moTarget) {
      const mo = new MutationObserver(() => {
        // small debounce
        setTimeout(updateExternalScrollWidth, 30)
      })
      mo.observe(moTarget, { childList: true, subtree: true, attributes: true })
      // store to cleanup
      wrapper.value._mutationObserver = mo
    }

    // if external scroll exists, ensure clicking/scrolling it triggers onHScroll (we have @scroll on it)
    // and initial scroll position aligned
    if (hScroll.value && tableBodyEl) {
      hScroll.value.scrollLeft = tableBodyEl.scrollLeft
    }
  })
})

onBeforeUnmount(() => {
  window.removeEventListener('resize', updateHeight)
  window.removeEventListener('resize', updateExternalScrollWidth)
  if (tableBodyEl) tableBodyEl.removeEventListener('scroll', onBodyScroll)
  if (wrapper.value && wrapper.value._mutationObserver) wrapper.value._mutationObserver.disconnect()
})
</script>

<style scoped>
.base-table {
  display: flex;
  flex-direction: column;
  height: 100%;
  min-height: 0;
  border: 1px solid #e6e6e6;
  background: #fff;
  border-radius: 4px;
  overflow: hidden;
}

.base-table-content {
  display: flex;
  flex-direction: column;
  flex: 1 1 auto;
  min-height: 0;
  /* allow horizontal overflow inside wrapper, but we'll hide native horizontal scrollbar of body */
  overflow: hidden;
}

.table-scroll-wrapper {
  flex: 1 1 auto;
  min-height: 0;
}

/* Hide native horizontal scrollbar of PrimeVue body but allow programmatic scrollLeft */
:deep(.p-datatable-scrollable-body) {
  overflow-x: hidden !important; /* hide horizontal scrollbar */
  overflow-y: auto !important; /* keep vertical scroll */
  -webkit-overflow-scrolling: touch;
}

/* Also ensure all scrollable wrappers do not show native horizontal scrollbar */
:deep(.p-datatable-wrapper),
:deep(.p-datatable-scrollable-view),
:deep(.p-datatable-scrollable-header),
:deep(.p-datatable-scrollable-header-box),
:deep(.p-datatable-scrollable-footer) {
  overflow-x: hidden !important;
}

/* Header sticky */
:deep(.p-datatable-scrollable-header) {
  position: sticky;
  top: 0;
  z-index: 10;
  background-color: #f8f9fa;
}

/* Footer (sticky) */
.base-table-footer {
  position: sticky;
  bottom: 0;
  z-index: 30;
  background-color: #f2f2f2;
  border-top: 1px solid #e6e6e6;
  padding: 10px 12px;
  display: flex;
  align-items: center;
  gap: 8px;
}

/* Footer left text */
.footer-left {
  font-size: 14px;
  padding: 8px 0;
  white-space: nowrap;
  /* Do not allow shrinking so the record count is always fully visible */
  flex: 0 0 auto;
}

/* Footer right area contains external horizontal scrollbar + paginator */
.footer-right-area {
  display: flex;
  align-items: center;
  gap: 12px;
  justify-content: flex-end;
  background-color: #f2f2f2;
  flex: 1 1 auto;
  min-width: 0;
}

/* external scrollbar wrapper: visible scrollbar that controls horizontal scroll */
.external-scroll-wrapper {
  height: 12px; /* scrollbar area height */
  overflow-x: auto;
  overflow-y: hidden;
  flex: 1 1 auto;
  scrollbar-gutter: stable;
  background-color: #f2f2f2;
}

/* inner element sets width to table content width */
.external-scroll-inner {
  height: 1px; /* minimal height */
  width: 0; /* updated dynamically */
}

/* paginator area */
.footer-controls {
  flex: 0 0 auto;
  display: inline-flex;
  align-items: center;
  gap: 10px;
  flex-wrap: nowrap;
}
.rows-label {
  font-size: 14px;
  color: #212121;
  white-space: nowrap;
}
.rows-select {
  width: 80px; /* exact width */
}
:deep(.rows-select-root),
:deep(.p-select.rows-select),
:deep(.p-dropdown.rows-select) {
  height: 36px; /* exact height */
  min-height: 36px;
  display: inline-flex;
  align-items: center; /* center label and dropdown icon vertically */
  width: 80px; /* exact width */
  padding: 0; /* remove extra padding to fit content */
}
:deep(.p-select.rows-select .p-select-label),
:deep(.p-dropdown.rows-select .p-dropdown-label) {
  line-height: 36px; /* vertical centering with 36px height */
  font-size: 16px; /* requested font size */
  padding-left: 8px; /* tight left padding */
  padding-right: 18px; /* reduced space before trigger to avoid truncation */
  white-space: nowrap;
  overflow: hidden;
  text-overflow: clip; /* ensure "100" doesn't become ellipsis */
}
/* Reduce trigger width and spacing to free more room for the number */
:deep(.p-select.rows-select [data-pc-section='trigger']),
:deep(.p-dropdown.rows-select [data-pc-section='trigger']),
:deep(.p-select.rows-select .p-select-trigger),
:deep(.p-dropdown.rows-select .p-dropdown-trigger) {
  width: 16px;
  min-width: 16px;
  margin-left: 2px;
}
/* Slightly smaller dropdown icon for compact fit */
:deep(.p-select.rows-select .p-select-trigger-icon),
:deep(.p-dropdown.rows-select .p-dropdown-trigger-icon) {
  font-size: 12px;
}
.page-report {
  font-size: 14px;
  color: #212121;
  white-space: nowrap;
  max-width: 40vw;
  overflow: hidden;
  text-overflow: ellipsis;
}
.nav-btn {
  width: 28px;
  height: 28px;
  display: inline-flex;
  align-items: center;
  justify-content: center;
  background: transparent;
  border: none;
  border-radius: 4px;
  cursor: pointer;
  color: #6e737a;
}
.nav-btn:hover:not(:disabled) {
  background: #eee;
}
.nav-btn:disabled {
  opacity: 0.4;
  cursor: default;
  pointer-events: none;
}

/* Visual tweaks */
:deep(.p-datatable .p-datatable-thead > tr > th) {
  background-color: #f2f2f2 !important;
  font-weight: 600;
  padding-top: 6px !important;
  padding-bottom: 6px !important;
  line-height: 20px;
  height: 32px;
  vertical-align: middle;
}

/* hide built-in sort icon (optional) */
:deep(.p-datatable .p-sortable-column .p-sortable-column-icon) {
  display: none !important;
}

/* hover row */
:deep(.p-datatable .p-datatable-tbody > tr.p-highlight),
:deep(.p-datatable .p-datatable-tbody > tr:hover) {
  background-color: #eaf7ee !important;
  cursor: pointer; /* show pointer when hovering a row */
}

/* Target ~32px body row height: tighten padding and enforce row height */
:deep(.p-datatable .p-datatable-tbody > tr) {
  height: 32px; /* enforce target row height */
}
:deep(.p-datatable .p-datatable-tbody > tr > td) {
  padding-top: 5px !important;
  padding-bottom: 5px !important;
  line-height: 20px;
  vertical-align: middle;
}

/* Row actions: hidden by default, visible on row hover */
:deep(.p-datatable .p-datatable-tbody > tr .row-actions) {
  opacity: 0;
  visibility: hidden;
  pointer-events: none;
  display: flex;
  justify-content: flex-end;
  gap: 8px;
  transition: opacity 0.15s ease;
}
:deep(.p-datatable .p-datatable-tbody > tr:hover .row-actions) {
  opacity: 1;
  visibility: visible;
  pointer-events: auto;
}
.row-actions--always {
  opacity: 1 !important;
  visibility: visible !important;
  pointer-events: auto !important;
}

/* Visual separation for frozen right actions column */
:deep(.p-datatable .p-datatable-tbody > tr > td.p-frozen-column) {
  background: #fff;
  box-shadow: -4px 0 6px -4px rgba(0, 0, 0, 0.08);
}
:deep(.p-datatable .p-datatable-thead > tr > th.p-frozen-column) {
  background: #f2f2f2 !important;
  box-shadow: -4px 0 6px -4px rgba(0, 0, 0, 0.08);
}

/* Make actions column overlay instead of reserving space: remove right margin placeholder of unfrozen view */
:deep(.p-datatable-scrollable .p-datatable-unfrozen-view) {
  margin-right: 0 !important;
}
:deep(.p-datatable-scrollable .p-datatable-scrollable-header .p-datatable-unfrozen-view),
:deep(.p-datatable-scrollable .p-datatable-scrollable-body .p-datatable-unfrozen-view),
:deep(.p-datatable-scrollable .p-datatable-scrollable-footer .p-datatable-unfrozen-view) {
  margin-right: 0 !important;
}

/* Ensure frozen view stays on top at the right edge */
:deep(.p-datatable-scrollable .p-datatable-frozen-view) {
  position: sticky;
  right: 0;
  z-index: 15;
  background: transparent;
}

/* removed built-in paginator styling */

:deep(.p-checkbox-box) {
  width: 16px !important;
  height: 16px !important;
  border: 2px solid #848484 !important;
}
/* Show white tick when checked and keep green background */
:deep(.p-checkbox .p-checkbox-box.p-highlight) {
  background-color: #34b057 !important;
  border-color: #34b057 !important;
}
/* PrimeVue renders check as an element (often svg) with currentColor; force white */
:deep(.p-checkbox .p-checkbox-box .p-checkbox-icon),
:deep(.p-checkbox .p-checkbox-box [data-pc-section='icon']) {
  color: #ffffff !important;
  width: 12px;
  height: 12px;
}
:deep(.p-datatable-sort-icon) {
  display: none !important;
}

/* Responsive footer layout */
@media (max-width: 992px) {
  .base-table-footer {
    flex-direction: column;
    align-items: stretch;
    gap: 8px;
  }
  .footer-right-area {
    flex-direction: column;
    align-items: stretch;
    gap: 8px;
  }
  .external-scroll-wrapper {
    width: 100%;
    flex: 0 0 auto;
  }
  .footer-controls {
    justify-content: space-between;
    flex-wrap: wrap;
    gap: 8px;
  }
  .rows-select {
    width: 76px;
  }
  :deep(.rows-select-root),
  :deep(.p-select.rows-select),
  :deep(.p-dropdown.rows-select) {
    width: 76px;
  }
  .page-report {
    max-width: 60vw;
  }
}

@media (max-width: 576px) {
  .footer-controls {
    gap: 6px;
  }
  .rows-label {
    display: none;
  }
  .rows-select {
    width: 70px;
  }
  :deep(.rows-select-root),
  :deep(.p-select.rows-select),
  :deep(.p-dropdown.rows-select) {
    width: 70px;
  }
  .page-report {
    font-size: 13px;
    max-width: 70vw;
  }
}
</style>
