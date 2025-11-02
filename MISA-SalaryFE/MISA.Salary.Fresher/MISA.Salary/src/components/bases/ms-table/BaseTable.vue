<template>
  <div class="base-table" ref="wrapper" :style="{ height: containerHeight }">
    <div class="base-table-content">
      <div class="table-scroll-wrapper" ref="tableWrapper">
        <DataTable
          ref="dt"
          v-model:selection="internalSelection"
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
          <!-- selection checkbox column -->
          <Column
            v-if="selectable"
            selectionMode="multiple"
            style="width: 3rem"
            :exportable="false"
          />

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
            <template v-if="$slots[`body-${col.field}`]" #body="slotProps">
              <slot :name="`body-${col.field}`" v-bind="slotProps" />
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

    <!-- Sticky footer + external horizontal scrollbar + paginator -->
    <div class="base-table-footer">
      <div class="footer-left">
        Tổng số bản ghi: <b>{{ totalRecords }}</b>
      </div>

      <!-- external horizontal scrollbar area + paginator -->
      <div class="footer-right-area">
        <!-- external horizontal scrollbar (synchronized with table body) -->
        <div class="external-scroll-wrapper" ref="hScroll" @scroll="onHScroll">
          <!-- inner element's width will be set dynamically to match table scrollWidth -->
          <div class="external-scroll-inner" ref="hScrollInner"></div>
        </div>

        <!-- paginator placed to the right -->
        <div class="footer-paginator" style="background-color: #F2F2F2;">
          <Paginator
            :rows="internalRows"
            :totalRecords="totalRecords"
            :rowsPerPageOptions="rowsPerPageOptions"
            :template="paginatorTemplate"
            :currentPageReportTemplate="currentPageReportTemplate"
            :first="(currentPage - 1) * internalRows"
            @page="onPageChange"
            style="background-color: #F2F2F2;"
          />
        </div>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref, watch, computed, onMounted, onBeforeUnmount, nextTick } from 'vue'
import DataTable from 'primevue/datatable'
import Column from 'primevue/column'
import Paginator from 'primevue/paginator'
import { FilterMatchMode } from '@primevue/core/api'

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
})

const emit = defineEmits(['update:selection', 'update:filters', 'page-change', 'row-click'])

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

function onPageChange(event) {
  if (typeof event.page === 'number') currentPage.value = event.page + 1
  if (typeof event.rows === 'number') {
    internalRows.value = event.rows
    const maxPage = Math.max(1, Math.ceil(totalRecords.value / internalRows.value || 1))
    if (currentPage.value > maxPage) currentPage.value = maxPage
  }
  emit('page-change', { page: currentPage.value, rows: internalRows.value })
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
  background-color: #F2F2F2;
  border-top: 1px solid #e6e6e6;
  padding: 0 12px;
  display: flex;
  align-items: center;
  height: auto;
}

/* Footer left text */
.footer-left {
  font-size: 14px;
  padding: 8px 0;
  white-space: nowrap;
}

/* Footer right area contains external horizontal scrollbar + paginator */
.footer-right-area {
  display: flex;
  align-items: center;
  gap: 12px;
  width: 100%;
  justify-content: flex-end;
  background-color: #F2F2F2;
}

/* external scrollbar wrapper: visible scrollbar that controls horizontal scroll */
.external-scroll-wrapper {
  height: 12px; /* scrollbar area height */
  overflow-x: auto;
  overflow-y: hidden;
  flex: 1 1 auto;
  scrollbar-gutter: stable;
  background-color: #F2F2F2;
}

/* inner element sets width to table content width */
.external-scroll-inner {
  height: 1px; /* minimal height */
  width: 0; /* updated dynamically */
}

/* paginator area */
.footer-paginator {
  flex: 0 0 auto;
  background-color: #F2F2F2;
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
}

/* Set row height to 32px by controlling cell padding and line-height */
:deep(.p-datatable .p-datatable-tbody > tr > td) {
  padding-top: 6px !important;
  padding-bottom: 6px !important;
  line-height: 20px; /* 6 + 20 + 6 = 32px total row height */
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

:deep(.p-paginator) {
  background-color: #F2F2F2 !important;
  border: 0 !important;
}

:deep(.p-checkbox-box) {
  width: 16px !important;
  height: 16px !important;
  border: 2px solid #848484 !important;
}
</style>
