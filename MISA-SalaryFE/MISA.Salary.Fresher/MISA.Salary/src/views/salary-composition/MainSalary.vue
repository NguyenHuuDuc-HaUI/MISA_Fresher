<template>
  <div class="main-salary d-flex flex1 flex-direction-column">
    <!-- Listing mode -->
    <template v-if="!showEditor">
      <HeaderMain
        title="Thành phần lương"
        :showBack="false"
        :actions="headerActions"
        :split="splitConfig"
        @back="onBack"
        @action="onAction"
        @split-click="onSplitMain"
        @split-select="onSplitSelect"
      />
      <div class="main-content with-filter" ref="mainContentRef">
        <div class="content-left" ref="contentLeftRef">
          <ActionSalary
            :selectedCount="selectedRows.length"
            @clear-selection="onClearSelection"
            @bulk-deactivate="onBulkDeactivate"
            @bulk-activate="onBulkActivate"
            @bulk-delete="onBulkDelete"
            @change-active="onActiveChange"
            @filter="toggleFilterPanel"
            @settings="onSettings"
            @search="onSearch"
          />
          <BaseTable
            :value="filteredRows"
            :columns="apiColumns"
            v-model:selection="selectedRows"
            v-model:filters="tableFilters"
            dataKey="salaryCompositionId"
            :paginator="true"
            :rows="15"
            :rowsPerPageOptions="[15, 25, 50, 100]"
            currentPageReportTemplate="Hiển thị {first} đến {last} trên {totalRecords} bản ghi"
            :selectable="true"
            :emptyMessage="emptyMessage"
            @row-click="handleRowClick"
          >
            <template #body-salaryCompositionId="{ data }">
              {{ display(data.salaryCompositionId) }}
            </template>
            <template #body-salaryCompositionType="{ data }">
              {{ typeLabels[data.salaryCompositionType] ?? data.salaryCompositionType ?? '' }}
            </template>
            <template #body-salaryCompositionNature="{ data }">
              {{ natureLabels[data.salaryCompositionNature] ?? data.salaryCompositionNature ?? '' }}
            </template>
            <template #body-salaryCompositionValueType="{ data }">
              {{
                valueTypeLabels[data.salaryCompositionValueType] ??
                data.salaryCompositionValueType ??
                ''
              }}
            </template>
            <template #body-createdDate="{ data }">
              {{ formatDate(data.createdDate) }}
            </template>
            <template #body-modifiedDate="{ data }">
              {{ formatDate(data.modifiedDate) }}
            </template>
            <template #body-natureTaxType="{ data }">{{
              natureTaxTypes[data.natureTaxType] ?? data.natureTaxType ?? '--'
            }}</template>
            <template #body-natureIsDeductible="{ data }">{{
              natureIsDeductibleLabels[data.natureIsDeductible] ?? data.natureIsDeductible ?? '--'
            }}</template>
            <template #body-salaryCompositionStandard="{ data }">{{
              display(data.salaryCompositionStandard)
            }}</template>
            <template #body-salaryCompositionIsStandard="{ data }">{{
              display(data.salaryCompositionIsStandard)
            }}</template>
            <template #body-salaryCompositionValue="{ data }">{{
              display(data.salaryCompositionValue)
            }}</template>
            <template #body-valueFormula="{ data }">{{ display(data.valueFormula) }}</template>
            <template #body-structureType="{ data }">{{ display(data.structureType) }}</template>
            <template #body-structureLevel="{ data }">{{ display(data.structureLevel) }}</template>
            <template #body-valueSourceId="{ data }">{{ display(data.valueSourceId) }}</template>
            <template #body-salaryCompositionDescription="{ data }">{{
              display(data.salaryCompositionDescription)
            }}</template>
            <template #body-salaryCompositionDisplayPayslip="{ data }">{{
              salaryCompositionDisplayPayslips[data.salaryCompositionDisplayPayslip] ??
              data.salaryCompositionDisplayPayslip ??
              '--'
            }}</template>
            <template #body-salaryCompositionSource="{ data }">{{
              salaryCompositionSources[data.salaryCompositionSource] ??
              data.salaryCompositionSource ??
              '--'
            }}</template>
            <template #body-salaryCompositionIsActive="{ data }">
              <span
                :class="[
                  'status-text',
                  data.salaryCompositionIsActive ? 'stt-active' : 'stt-inactive',
                ]"
              >
                • {{ data.salaryCompositionIsActive ? 'Đang theo dõi' : 'Ngừng theo dõi' }}
              </span>
            </template>

            <template #actions="{ data }">
              <span
                :class="[
                  'icon',
                  data.salaryCompositionIsActive
                    ? 'icon-closefollow stt-warning'
                    : 'icon-follow stt-success',
                  'row-action-btn',
                ]"
                :title="data.salaryCompositionIsActive ? 'Ngừng theo dõi' : 'Đang theo dõi'"
                @click.stop="onToggleFollow(data)"
              ></span>
              <span
                class="icon icon-clone row-action-btn"
                title="Nhân bản"
                @click.stop="onClone(data)"
              ></span>
              <span
                class="icon icon-pencil row-action-btn"
                title="Sửa"
                @click.stop="onEdit(data)"
              ></span>
              <span
                class="icon icon-delete stt-danger row-action-btn"
                title="Xóa"
                @click.stop="onDelete(data)"
              ></span>
            </template>
          </BaseTable>
        </div>
        <FilterPanel
          v-if="filterPanelVisible"
          :columns="filterableColumns"
          v-model="selectedFilterFields"
          :height="filterHeight"
          @close="filterPanelVisible = false"
          @clear="onFilterClear"
          @apply="onFilterApply"
          class="content-right"
        />
      </div>
    </template>

    <!-- Editor mode -->
    <template v-else>
      <EditSalary
        embedded
        :initialValues="editorInitialValues"
        @close="handleCloseEditor"
        @saved="handleSaved"
        @saved-add="handleSavedAdd"
      />
    </template>

    <!-- Modal xác nhận xóa một bản ghi (từ nút xóa trên từng dòng) -->
    <MsModal :show="confirmDeleteVisible" title="Thông báo" width="520px" @close="cancelDelete">
      <template #body>
        <span>
          Bạn có chắc chắn muốn xóa thành phần lương
          <strong style="font-weight: bold">{{ rowPendingDelete?.salaryCompositionName }}</strong>
          không?
        </span>
      </template>
      <template #footer>
        <MsButton class="btn-white" @click="cancelDelete">Hủy</MsButton>
        <MsButton class="btn-danger" style="margin-left: 8px" @click="confirmDelete">Xóa</MsButton>
      </template>
    </MsModal>

    <!-- Modal xác nhận xóa nhiều bản ghi (từ thanh hành động khi đã chọn) -->
    <MsModal :show="bulkDeleteVisible" title="Thông báo" width="520px" @close="cancelBulkDelete">
      <template #body>
        <span>
          {{
            (selectedRows.length || 0) <= 1
              ? 'Bạn có chắc chắn muốn xóa thành phần lương đã chọn không?'
              : 'Bạn có chắc chắn muốn xóa các thành phần lương đã chọn không?'
          }}
        </span>
      </template>
      <template #footer>
        <MsButton class="btn-white" @click="cancelBulkDelete">Hủy</MsButton>
        <MsButton class="btn-danger" style="margin-left: 8px" @click="confirmBulkDelete"
          >Xóa</MsButton
        >
      </template>
    </MsModal>

    <!-- Chuyển đổi chế độ xác nhận theo dõi/bỏ theo dõi -->
    <MsModal :show="confirmToggleVisible" title="Thông báo" width="520px" @close="cancelToggle">
      <template #body>
        <span>
          Bạn có chắc chắn muốn chuyển trạng thái thành phần lương
          <strong style="font-weight: bold">{{ rowPendingToggle?.salaryCompositionName }}</strong>
          sang
          <strong>{{
            !rowPendingToggle?.salaryCompositionIsActive ? 'đang theo dõi' : 'ngừng theo dõi'
          }}</strong>
          không?
        </span>
      </template>
      <template #footer>
        <MsButton class="btn-white" @click="cancelToggle">Hủy bỏ</MsButton>
        <MsButton class="btn-success" style="margin-left: 8px" @click="confirmToggle"
          >Đồng ý</MsButton
        >
      </template>
    </MsModal>

    <!-- Modal chọn danh mục hệ thống -->
    <MsModal :show="systemModalVisible" width="1140px" @close="closeSystemModal">
      <template #header>
        <h2 class="modal-title small">Thêm từ danh mục của hệ thống</h2>
      </template>
      <template #body>
        <ActionSalary
          :showOrganizationSelect="false"
          :showFilterButtons="false"
          :inlineActiveSelect="true"
          :activesOptions="systemActives"
          :showActiveTick="false"
          @change-active="onSystemActiveChange"
        />
        <BaseTable
          :value="systemFilteredRows"
          :columns="systemColumns"
          v-model:selection="systemSelectedRows"
          v-model:filters="systemTableFilters"
          dataKey="salarySystemId"
          :paginator="true"
          :rows="15"
          :rowsPerPageOptions="[15, 25, 50, 100]"
          :selectable="true"
          :emptyMessage="systemEmptyMessage"
          currentPageReportTemplate=""
          explicitHeight="360px"
        >
          <template #body-salarySystemType="{ data }">
            {{ typeLabels[data.salarySystemType] ?? data.salarySystemType ?? '' }}
          </template>
          <template #body-salarySystemNature="{ data }">
            {{ natureLabels[data.salarySystemNature] ?? data.salarySystemNature ?? '' }}
          </template>
          <template #body-systemNatureTaxType="{ data }">
            {{ natureTaxTypes[data.systemNatureTaxType] ?? data.systemNatureTaxType ?? '--' }}
          </template>
        </BaseTable>
      </template>
      <template #footer>
        <MsButton class="btn-white" @click="closeSystemModal">Hủy bỏ</MsButton>
        <MsButton
          class="btn-success"
          style="margin-left: 8px"
          :disabled="isAddingFromSystem || (systemSelectedRows?.length || 0) === 0"
          @click="confirmSystemSelect"
        >
          Đồng ý
        </MsButton>
      </template>
    </MsModal>

    <!-- Modal cảnh báo không thể xóa bản ghi mặc định -->
    <MsModal
      :show="defaultBlockedVisible"
      title="Thông báo"
      width="520px"
      @close="closeDefaultBlocked"
    >
      <template #body>
        <span>
          Đây là các thành phần lương mặc định của hệ thống nên không thể xóa. Vui lòng kiểm tra
          lại.
        </span>
      </template>
      <template #footer>
        <MsButton class="btn-success" @click="closeDefaultBlocked">Đóng</MsButton>
      </template>
    </MsModal>

    <!-- Modal thông báo cho nút cài đặt (icon-setting) -->
    <MsModal :show="settingsInfoVisible" title="Thông báo" width="520px" @close="closeSettingsInfo">
      <template #body>
        <span>Tính năng này đang được phát triển. Xin vui lòng quay lại sau.</span>
      </template>
      <template #footer>
        <MsButton class="btn-success" @click="closeSettingsInfo">Đóng</MsButton>
      </template>
    </MsModal>
  </div>
</template>
<script setup>
import { reactive, ref, computed, onMounted, nextTick, onBeforeUnmount } from 'vue'
import { useRouter } from 'vue-router'
import HeaderMain from './HeaderMain.vue'
import MsButton from '@/components/bases/ms-button/MsButton.vue'
import EditSalary from './EditSalary.vue'
import BaseTable from '@/components/bases/ms-table/BaseTable.vue'
import MsModal from '@/components/bases/ms-modal/MsModal.vue'
import ActionSalary from './ActionSalary.vue'
import {
  getAllSalaryCompositions,
  deleteSalaryCompositionById,
  updateSalaryCompositionActive,
} from '@/assets/js/services/salaryCompositionService.js'
import { createSalaryCompositionFromSystem } from '@/assets/js/services/salaryCompositionService.js'
import { getAllSalarySystems } from '@/assets/js/services/salarySystem.js'
import FilterPanel from './FilterPanel.vue'
import { formatDate } from '@/assets/js/common.js'

// Các cột bảng ánh xạ API vào BaseTable
const apiColumns = [
  { field: 'salaryCompositionCode', header: 'Mã thành phần', sortable: true, minWidth: '20rem' },
  { field: 'salaryCompositionName', header: 'Tên thành phần', sortable: true, minWidth: '20rem' },
  { field: 'salaryCompositionType', header: 'Loại thành phần', sortable: true, minWidth: '16rem' },
  { field: 'salaryCompositionNature', header: 'Tính chất', sortable: true, minWidth: '16rem' },
  { field: 'natureTaxType', header: 'Chịu thuế', sortable: true, minWidth: '20rem' },
  {
    field: 'natureIsDeductible',
    header: 'Giảm trừ khi tính thuế',
    sortable: true,
    minWidth: '16rem',
  },
  { field: 'salaryCompositionStandard', header: 'Định mức', sortable: true, minWidth: '16rem' },
  {
    field: 'salaryCompositionValueType',
    header: 'Kiểu giá trị',
    sortable: true,
    minWidth: '10rem',
  },
  { field: 'salaryCompositionValue', header: 'Giá trị', sortable: true, minWidth: '10rem' },
  { field: 'salaryCompositionDescription', header: 'Mô tả', sortable: false, minWidth: '20rem' },
  {
    field: 'salaryCompositionDisplayPayslip',
    header: 'Hiển thị phiếu lương',
    sortable: true,
    minWidth: '16rem',
  },
  { field: 'salaryCompositionSource', header: 'Nguồn tạo', sortable: true, minWidth: '16rem' },
  { field: 'salaryCompositionIsActive', header: 'Trạng thái', sortable: true, minWidth: '12rem' },
]
// Trạng thái bảng và dữ liệu
const apiRows = ref([])
const selectedRows = ref([])
const tableFilters = ref()
const loading = ref(false)
const loadError = ref('')
const showEditor = ref(false)
const editorInitialValues = ref(null)
const confirmDeleteVisible = ref(false)
const rowPendingDelete = ref(null)
const confirmToggleVisible = ref(false)
const rowPendingToggle = ref(null)
// Ghim tạm các bản ghi vừa thêm từ danh mục hệ thống để nổi lên đầu danh sách
const recentlyAddedIds = ref(new Set())
const recentlyAddedCodes = ref(new Set())
// Các id nguồn (valueSourceId = salarySystemId) vừa thêm từ SystemSalary (ghi vào sessionStorage)
const recentlyAddedSourceIds = ref(new Set())

function loadRecentlyAddedFromStorage() {
  try {
    const raw = sessionStorage.getItem('ms_recent_sys_added')
    if (!raw) return
    const obj = JSON.parse(raw)
    const srcIds = Array.isArray(obj?.sourceIds) ? obj.sourceIds : []
    const codes = Array.isArray(obj?.codes) ? obj.codes : []
    recentlyAddedSourceIds.value = new Set(srcIds.filter(Boolean))
    // cũng hợp nhất với recentlyAddedCodes để tăng độ bền nếu cần
    if (codes.length) {
      const merged = new Set([...(recentlyAddedCodes.value || new Set()), ...codes.map(String)])
      recentlyAddedCodes.value = merged
    }
    // Dùng một lần cho phiên hiển thị kế tiếp, sau đó xóa
    sessionStorage.removeItem('ms_recent_sys_added')
  } catch {}
}
// Bulk delete modal
const bulkDeleteVisible = ref(false)
// Modal cảnh báo chặn xóa bản ghi mặc định
const defaultBlockedVisible = ref(false)
// Modal thông báo cho nút cài đặt
const settingsInfoVisible = ref(false)
// Modal chọn từ danh mục hệ thống
const systemModalVisible = ref(false)
const systemRows = ref([])
const systemSelectedRows = ref([])
const systemTableFilters = ref()
const systemLoading = ref(false)
const systemLoadError = ref('')
const isAddingFromSystem = ref(false)
// Lọc theo Select "Tất cả thành phần" trong modal danh mục hệ thống
const systemActiveCode = ref('all')
const systemTypeCodeMap = {
  employeeinfo: 0,
  timekeeping: 1,
  sales: 2,
  kpi: 3,
  product: 4,
  salary: 5,
  tax: 6, // hỗ trợ cả 'Tax'/'tax'
  insurance: 7,
  other: 8,
}
const systemFilteredRows = computed(() => {
  const key = (systemActiveCode.value || 'all').toString().toLowerCase()
  if (key === 'all') return systemRows.value || []
  const typeVal = systemTypeCodeMap[key]
  if (typeVal === undefined) return systemRows.value || []
  const rows = Array.isArray(systemRows.value) ? systemRows.value : []
  return rows.filter((r) => Number(r?.salarySystemType) === Number(typeVal))
})
// Active status filter: 'ALL' | 'ACTIVE' | 'INACTIVE'
const activeFilter = ref('ALL')
const searchText = ref('')
// Helper: get comparable timestamp (ms) from modifiedDate/createdDate; prefer modifiedDate
function getRowRecency(row) {
  const toTs = (v) => {
    if (!v) return 0
    const d = new Date(v)
    const t = d.getTime()
    return isNaN(t) ? 0 : t
  }
  const mod = toTs(row?.modifiedDate)
  const created = toTs(row?.createdDate)
  return Math.max(mod, created)
}

// Kiểm tra bản ghi có thuộc nhóm "vừa thêm" để được ưu tiên hiển thị đầu danh sách
function isRecentlyAdded(row) {
  if (!row) return false
  const id = row?.salaryCompositionId
  const code = row?.salaryCompositionCode
  const srcId = row?.valueSourceId
  if (recentlyAddedIds.value && recentlyAddedIds.value.size && id) {
    if (recentlyAddedIds.value.has(id)) return true
  }
  if (recentlyAddedSourceIds.value && recentlyAddedSourceIds.value.size && srcId) {
    if (recentlyAddedSourceIds.value.has(srcId)) return true
  }
  if (recentlyAddedCodes.value && recentlyAddedCodes.value.size && code) {
    if (recentlyAddedCodes.value.has(code)) return true
  }
  return false
}

const filteredRows = computed(() => {
  const rows = apiRows.value || []
  const mode = activeFilter.value
  let list = rows
  if (mode === 'ACTIVE') {
    list = rows.filter((r) => Boolean(r?.salaryCompositionIsActive) === true)
  } else if (mode === 'INACTIVE') {
    list = rows.filter((r) => Boolean(r?.salaryCompositionIsActive) === false)
  }
  const q = (searchText.value || '').trim().toLowerCase()
  if (q) {
    list = list.filter((r) => {
      const code = (r?.salaryCompositionCode ?? '').toString().toLowerCase()
      const name = (r?.salaryCompositionName ?? '').toString().toLowerCase()
      return code.includes(q) || name.includes(q)
    })
  }
  // Always sort by most recently modified/created first so new/edited items appear on top
  const sorted = [...list].sort((a, b) => {
    // Ưu tiên các bản ghi vừa thêm từ danh mục hệ thống
    const ab = isRecentlyAdded(a) ? 1 : 0
    const bb = isRecentlyAdded(b) ? 1 : 0
    if (ab !== bb) return bb - ab

    const ta = getRowRecency(a)
    const tb = getRowRecency(b)
    if (tb !== ta) return tb - ta
    // tie-breaker: by code then name to stabilize ordering
    const ac = (a?.salaryCompositionCode ?? '').toString()
    const bc = (b?.salaryCompositionCode ?? '').toString()
    if (ac !== bc) return ac.localeCompare(bc)
    const an = (a?.salaryCompositionName ?? '').toString()
    const bn = (b?.salaryCompositionName ?? '').toString()
    return an.localeCompare(bn)
  })
  return sorted
})

// Ánh xạ hiển thị
const typeLabels = {
  0: 'Thông tin nhân viên',
  1: 'Chấm công',
  2: 'Doanh số',
  3: 'KPI',
  4: 'Sản phẩm',
  5: 'Lương',
  6: 'Thuế TNCN',
  7: 'Bảo hiểm - Công đoàn',
  8: 'Khác',
}
const natureLabels = {
  0: 'Thu nhập',
  1: 'Chi phí',
  2: 'Khác',
}
const valueTypeLabels = {
  0: 'Số tiền',
  1: 'Tiền tệ',
  2: 'Phần trăm',
  3: 'Chữ',
  4: 'Ngày',
}
const natureTaxTypes = {
  0: 'Chịu thuế',
  1: 'Miễn thuế toàn phần',
  2: 'Miễn thuế một phần',
}
const natureIsDeductibleLabels = {
  true: 'Có',
  false: 'Không',
}
const salaryCompositionDisplayPayslips = {
  0: 'Không',
  1: 'Có',
  2: 'Chỉ hiển thị nếu giá trị khác 0',
}
const salaryCompositionSources = {
  0: 'Mặc định',
  1: 'Tự thêm',
}
const salaryCompositionIsActives = {
  true: 'Đang theo dõi',
  false: 'Ngừng theo dõi',
}
// Hàm định dạng ngày tháng
// function formatDate(val) {
//   if (!val) return ''
//   const d = new Date(val)
//   if (isNaN(d.getTime())) return ''
//   try {
//     return d.toLocaleDateString('vi-VN')
//   } catch {
//     const dd = String(d.getDate()).padStart(2, '0')
//     const mm = String(d.getMonth() + 1).padStart(2, '0')
//     const yyyy = d.getFullYear()
//     return `${dd}/${mm}/${yyyy}`
//   }
// }

function display(val) {
  return val === null || val === undefined ? '' : val
}

const emptyMessage = computed(() => {
  if (loading.value) return 'Đang tải dữ liệu...'
  if (loadError.value) return `Lỗi tải dữ liệu: ${loadError.value}`
  return 'Không có bản ghi'
})

// Trạng thái và ràng buộc bộ lọc
const filterPanelVisible = ref(false)
const selectedFilterFields = ref([])
const contentLeftRef = ref(null)
const mainContentRef = ref(null)
const filterHeight = ref(0)
let ro = null
const filterFieldsOrder = [
  'salaryCompositionCode',
  'salaryCompositionName',
  'salaryCompositionType',
  'salaryCompositionNature',
  'natureTaxType',
  'natureIsDeductible',
  'salaryCompositionStandard',
  'salaryCompositionValueType',
  'salaryCompositionValue',
  'salaryCompositionDescription',
  'salaryCompositionSource',
  'salaryCompositionDisplayPayslip',
]
// Các cột có thể lọc
const filterableColumns = computed(() =>
  filterFieldsOrder.map((f) => apiColumns.find((c) => c.field === f)).filter(Boolean),
)
// Hàm mở/đóng panel bộ lọc
function toggleFilterPanel() {
  filterPanelVisible.value = !filterPanelVisible.value
}
// Hàm xóa bộ lọc
function onFilterClear() {
  selectedFilterFields.value = []
}
// Hàm áp dụng bộ lọc
function onFilterApply(fields) {
  // Tích hợp vào logic bảng
  filterPanelVisible.value = false
}

//Hàm tải danh mục hệ thống
onMounted(async () => {
  try {
    loading.value = true
    const res = await getAllSalaryCompositions()
    const arr = Array.isArray(res.data) ? res.data : res.data ? [res.data] : []
    apiRows.value = arr
  } catch (e) {
    console.error('Lỗi tải danh sách thành phần lương:', e)
    loadError.value = e?.message || 'Không xác định'
  } finally {
    loading.value = false
    // measure after DOM update
    nextTick(() => {
      measureLeftHeight()
    })
  }
  // Nạp thông tin các bản ghi vừa thêm từ SystemSalary (one-shot)
  loadRecentlyAddedFromStorage()
  if (window && 'ResizeObserver' in window) {
    ro = new ResizeObserver(() => measureLeftHeight())
    if (contentLeftRef.value) ro.observe(contentLeftRef.value)
  } else {
    window.addEventListener('resize', measureLeftHeight)
  }
})

onBeforeUnmount(() => {
  if (ro) {
    try {
      ro.disconnect()
    } catch {}
  } else {
    window.removeEventListener('resize', measureLeftHeight)
  }
})

function measureLeftHeight() {
  const el = contentLeftRef.value
  if (!el) return
  let leftHeight = el.offsetHeight || 0
  // Limit to available viewport height so footer of panel is always visible
  const host = mainContentRef.value
  if (host && typeof window !== 'undefined') {
    const rect = host.getBoundingClientRect()
    const viewportAvail = Math.max(0, window.innerHeight - rect.top - 16) // 16px bottom padding buffer
    leftHeight = Math.min(leftHeight, viewportAvail)
  }
  filterHeight.value = leftHeight
}

//Hàm khai báo mảng các nút hành động ở header
const headerActions = [
  { key: 'refresh', label: 'Danh mục của hệ thống', curClass: 'btn-white', icon: 'icon-system' },
]

//Cấu hình cho nút split ở header
const splitConfig = {
  label: 'Thêm mới',
  curClass: 'btn-success',
  icon: 'icon-plus',
  items: [{ label: 'Chọn từ danh mục của hệ thống', value: 'system' }],
}

const router = useRouter()

function onBack() {
  router.back()
}

function onAction(btn) {
  if (btn?.key === 'refresh') {
    router.push({ name: 'SystemSalary' })
    return
  }
}

function onSplitMain() {
  // Open empty add form
  editorInitialValues.value = null
  showEditor.value = true
}

function onSplitSelect(item) {
  if (!item) return
  if (item.value === 'system') {
    loadSystemRows()
    systemModalVisible.value = true
  }
}

function onActiveChange(code) {
  activeFilter.value = code || 'ALL'
}
function onSearch(text) {
  searchText.value = (text || '').toString()
}
function onSettings() {
  settingsInfoVisible.value = true
}

// Selection actions handlers
function onClearSelection() {
  selectedRows.value = []
}

async function onBulkSetActive(active) {
  const rows = Array.isArray(selectedRows.value) ? selectedRows.value : []
  if (!rows.length) return
  let errors = 0
  for (const r of rows) {
    try {
      await updateSalaryCompositionActive(r.salaryCompositionId, active)
    } catch (e) {
      console.error('Cập nhật trạng thái thất bại cho', r?.salaryCompositionId, e)
      errors++
    }
  }
  await reloadList()
  selectedRows.value = []
  const ok = errors === 0
  window.dispatchEvent(
    new CustomEvent('ms-toast', {
      detail: {
        type: ok ? 'success' : 'warning',
        message: ok
          ? 'Cập nhật trạng thái thành công'
          : `Cập nhật trạng thái hoàn tất với ${errors} lỗi`,
      },
    }),
  )
}

function onBulkActivate() {
  return onBulkSetActive(true)
}
function onBulkDeactivate() {
  return onBulkSetActive(false)
}

function onBulkDelete() {
  const rows = Array.isArray(selectedRows.value) ? selectedRows.value : []
  const count = rows.length
  if (count <= 0) return
  // Nếu có bất kỳ bản ghi mặc định, hiển thị cảnh báo và không mở xác nhận xóa
  const hasDefault = rows.some((r) => Number(r?.salaryCompositionSource) === 0)
  if (hasDefault) {
    defaultBlockedVisible.value = true
    return
  }
  bulkDeleteVisible.value = true
}

async function confirmBulkDelete() {
  const rows = Array.isArray(selectedRows.value) ? selectedRows.value : []
  bulkDeleteVisible.value = false
  if (!rows.length) return
  let errors = 0
  for (const r of rows) {
    try {
      await deleteSalaryCompositionById(r.salaryCompositionId)
    } catch (e) {
      console.error('Xóa thất bại cho', r?.salaryCompositionId, e)
      errors++
    }
  }
  await reloadList()
  selectedRows.value = []
  const ok = errors === 0
  window.dispatchEvent(
    new CustomEvent('ms-toast', {
      detail: {
        type: ok ? 'success' : 'warning',
        message: ok ? 'Xóa thành công' : `Xóa hoàn tất với ${errors} lỗi`,
      },
    }),
  )
}

function cancelBulkDelete() {
  bulkDeleteVisible.value = false
}

async function reloadList() {
  try {
    loading.value = true
    const res = await getAllSalaryCompositions()
    const arr = Array.isArray(res.data) ? res.data : res.data ? [res.data] : []
    apiRows.value = arr
  } catch (e) {
    loadError.value = e?.message || 'Không xác định'
  } finally {
    loading.value = false
    // Mỗi lần reload thì cũng thử đọc dữ liệu vừa thêm (nếu có)
    loadRecentlyAddedFromStorage()
  }
}

function handleCloseEditor() {
  showEditor.value = false
}

async function handleSaved() {
  // reload listing and close editor
  await reloadList()
  showEditor.value = false
}

async function handleSavedAdd() {
  await reloadList()
}

// row action handlers
function onEdit(row) {
  if (!row || !row.salaryCompositionId) return
  router.push({
    name: 'ViewSalary',
    params: { id: row.salaryCompositionId },
    query: { mode: 'edit' },
  })
}
function onDelete(row) {
  // Chặn xóa nếu là bản ghi mặc định của hệ thống
  if (Number(row?.salaryCompositionSource) === 0) {
    defaultBlockedVisible.value = true
    return
  }
  rowPendingDelete.value = row
  confirmDeleteVisible.value = true
}
function onClone(row) {
  if (!row) return
  // Điền trước tất cả các trường từ hàng đã chọn nhưng xóa tên/mã cho bản ghi mới
  editorInitialValues.value = {
    ...row,
    salaryCompositionName: '',
    SalaryCompositionName: '',
    salaryCompositionCode: '',
    SalaryCompositionCode: '',
  }
  showEditor.value = true
}
function onToggleFollow(row) {
  rowPendingToggle.value = row
  confirmToggleVisible.value = true
}

function handleRowClick(evt) {
  const row = evt?.data || evt
  if (!row || !row.salaryCompositionId) return
  router.push({ name: 'ViewSalary', params: { id: row.salaryCompositionId } })
}

async function confirmDelete() {
  if (!rowPendingDelete.value?.salaryCompositionId) {
    confirmDeleteVisible.value = false
    return
  }
  try {
    await deleteSalaryCompositionById(rowPendingDelete.value.salaryCompositionId)
    await reloadList()
    // Global success toast
    window.dispatchEvent(
      new CustomEvent('ms-toast', { detail: { type: 'success', message: 'Xóa thành công' } }),
    )
  } catch (e) {
    console.error('Xóa thất bại:', e)
    window.dispatchEvent(
      new CustomEvent('ms-toast', { detail: { type: 'error', message: 'Xóa thất bại' } }),
    )
  } finally {
    confirmDeleteVisible.value = false
    rowPendingDelete.value = null
  }
}

function cancelDelete() {
  confirmDeleteVisible.value = false
  rowPendingDelete.value = null
}

// Confirm toggle active status
async function confirmToggle() {
  if (!rowPendingToggle.value?.salaryCompositionId) {
    confirmToggleVisible.value = false
    return
  }
  const id = rowPendingToggle.value.salaryCompositionId
  const nextActive = !Boolean(rowPendingToggle.value.salaryCompositionIsActive)
  try {
    await updateSalaryCompositionActive(id, nextActive)
    await reloadList()
    window.dispatchEvent(
      new CustomEvent('ms-toast', {
        detail: { type: 'success', message: 'Cập nhật trạng thái thành công' },
      }),
    )
  } catch (e) {
    console.error('Cập nhật trạng thái thất bại:', e)
    window.dispatchEvent(
      new CustomEvent('ms-toast', {
        detail: { type: 'error', message: 'Cập nhật trạng thái thất bại' },
      }),
    )
  } finally {
    confirmToggleVisible.value = false
    rowPendingToggle.value = null
  }
}

function cancelToggle() {
  confirmToggleVisible.value = false
  rowPendingToggle.value = null
}

// Danh mục hệ thống: lấy từ API PaSalaryCompositionSystems
async function loadSystemRows() {
  try {
    systemLoading.value = true
    systemLoadError.value = ''
    const res = await getAllSalarySystems()
    const arr = Array.isArray(res.data) ? res.data : res.data ? [res.data] : []
    systemRows.value = arr
  } catch (e) {
    console.error('Lỗi tải danh mục hệ thống:', e)
    systemLoadError.value = e?.message || 'Không xác định'
  } finally {
    systemLoading.value = false
  }
}

const systemColumns = [
  { field: 'salarySystemCode', header: 'Mã thành phần', sortable: true, minWidth: '20rem' },
  { field: 'salarySystemName', header: 'Tên thành phần', sortable: true, minWidth: '20rem' },
  { field: 'salarySystemType', header: 'Loại thành phần', sortable: true, minWidth: '12rem' },
  { field: 'salarySystemNature', header: 'Tính chất', sortable: true, minWidth: '12rem' },
  { field: 'systemNatureTaxType', header: 'Chịu thuế', sortable: true, minWidth: '16rem' },
  {
    field: 'systemNatureIsDeductible',
    header: 'Giảm trừ khi tính thuế',
    sortable: true,
    minWidth: '16rem',
  },
  { field: 'salarySystemStandard', header: 'Định mức', sortable: true, minWidth: '16rem' },
  { field: 'salarySystemValueType', header: 'Kiểu giá trị', sortable: true, minWidth: '12rem' },
  { field: 'salarySystemValue', header: 'Giá trị', sortable: true, minWidth: '12rem' },
  { field: 'salarySystemDescription', header: 'Mô tả', sortable: false, minWidth: '20rem' },
  {
    field: 'salarySystemDisplayPayslip',
    header: 'Hiển thị phiếu lương',
    sortable: true,
    minWidth: '12rem',
  },
]

const systemEmptyMessage = computed(() => {
  if (systemLoading.value) return 'Đang tải dữ liệu...'
  if (systemLoadError.value) return `Lỗi tải dữ liệu: ${systemLoadError.value}`
  return 'Không có bản ghi'
})

const systemActives = [
  { name: 'Tất cả thành phần', code: 'all' },
  { name: 'Thông tin nhân viên', code: 'employeeinfo' },
  { name: 'Chấm công', code: 'timekeeping' },
  { name: 'Doanh số', code: 'sales' },
  { name: 'KPI', code: 'kpi' },
  { name: 'Sản phẩm', code: 'product' },
  { name: 'Lương', code: 'salary' },
  { name: 'Thuế TNCN', code: 'Tax' },
  { name: 'Bảo hiểm - Công đoàn', code: 'insurance' },
  { name: 'Khác', code: 'other' },
]

function onSystemActiveChange(code) {
  // lưu code lựa chọn để computed systemFilteredRows áp dụng lọc
  systemActiveCode.value = (code ?? 'all').toString()
}

function closeSystemModal() {
  systemModalVisible.value = false
}
async function confirmSystemSelect() {
  const rows = Array.isArray(systemSelectedRows.value) ? systemSelectedRows.value : []
  if (!rows.length || isAddingFromSystem.value) return
  isAddingFromSystem.value = true
  let errors = 0
  const createdIds = []
  const createdCodes = []
  for (const r of rows) {
    try {
      const res = await createSalaryCompositionFromSystem(r.salarySystemId)
      // Thu thập id bản ghi vừa tạo (nếu API trả về)
      const newId =
        res?.data?.salaryCompositionId ??
        res?.salaryCompositionId ??
        res?.data?.id ??
        res?.id ??
        null
      if (newId) createdIds.push(newId)
      // Dùng mã hệ thống làm fallback để nhận diện bản ghi vừa thêm
      if (r?.salarySystemCode) createdCodes.push(String(r.salarySystemCode))
    } catch (e) {
      console.error('Thêm từ danh mục hệ thống thất bại:', r?.salarySystemId, e)
      errors++
    }
  }
  await reloadList()
  isAddingFromSystem.value = false
  // Clear selection and close modal
  systemSelectedRows.value = []
  systemModalVisible.value = false
  // Ghim tạm các id/mã vừa thêm để đẩy lên đầu danh sách
  try {
    recentlyAddedIds.value = new Set((createdIds || []).filter(Boolean))
    recentlyAddedCodes.value = new Set((createdCodes || []).filter(Boolean))
  } catch {}
  const ok = errors === 0
  window.dispatchEvent(
    new CustomEvent('ms-toast', {
      detail: {
        type: ok ? 'success' : 'warning',
        message: ok ? 'Thêm thành công từ danh mục hệ thống' : `Thêm hoàn tất với ${errors} lỗi`,
      },
    }),
  )
}

function closeDefaultBlocked() {
  defaultBlockedVisible.value = false
}
function closeSettingsInfo() {
  settingsInfoVisible.value = false
}
</script>
<style scoped>
.main-salary {
  padding: 16px 24px;
  background-color: #f2f2f2;
}

.main-content {
  flex: 1;
  background-color: #f2f2f2;
}

.with-filter {
  display: flex;
  gap: 16px;
  align-items: stretch;
  overflow: hidden;
  min-height: 0;
}
.content-left {
  flex: 1 1 auto;
  min-width: 0;
}
.content-right {
  flex: 0 0 320px;
  display: flex;
}

.row-action-btn {
  cursor: pointer;
  margin: 4px;
}

/* Status text colors for Trạng thái column */
.status-text {
  font-weight: 500;
}
.status-text.stt-active {
  color: #34b057;
}
.status-text.stt-inactive {
  color: #ff9900;
}

:deep(.dx-datagrid-rowsview .dx-data-row) {
  cursor: pointer;
}

:deep(.modal .modal-title.small) {
  font-size: 20px;
  font-weight: bold;
}
</style>
