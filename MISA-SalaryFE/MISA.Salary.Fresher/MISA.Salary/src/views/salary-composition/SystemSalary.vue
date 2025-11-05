<template>
  <div class="main-salary d-flex flex1 flex-direction-column">
    <HeaderMain
      title="Danh mục thành phần lương của hệ thống"
      :showBack="true"
      :actions="headerActions"
      :split="null"
      @back="onBack"
      @action="onAction"
    />

    <div class="main-content">
      <ActionSalary
        :showOrganizationSelect="false"
        :showActiveTick="false"
        :activesOptions="systemActives"
        :selectedCount="selectedRows.length"
        @clear-selection="onClearSelection"
        @change-active="onChangeActive"
        @filter="onFilter"
        @settings="onSettings"
        @search="onSearch"
      >
        <template #selection-actions>
          <MsButton
            class="btn-plain-success"
            :disabled="isAddingFromSystem || selectedRows.length === 0"
            @click="onRequestAddSelectedFromSystem"
          >
            <i class="icon icon-plus"></i>
            <span>Đưa vào danh sách sử dụng</span>
          </MsButton>
        </template>
      </ActionSalary>
      <BaseTable
        :value="filteredRows"
        :columns="columns"
        dataKey="salarySystemId"
        :paginator="true"
        :rows="15"
        :rowsPerPageOptions="[15, 25, 50, 100]"
        :emptyMessage="emptyMessage"
        :selectable="true"
        v-model:selection="selectedRows"
      >
        <template #body-salarySystemType="{ data }">
          {{ typeLabels[data.salarySystemType] ?? data.salarySystemType ?? '' }}
        </template>
        <template #body-salarySystemNature="{ data }">
          {{ natureLabels[data.salarySystemNature] ?? data.salarySystemNature ?? '' }}
        </template>
        <template #body-salarySystemValueType="{ data }">
          {{ valueTypeLabels[data.salarySystemValueType] ?? data.salarySystemValueType ?? '' }}
        </template>
        <template #body-systemNatureTaxType="{ data }">
          {{ natureTaxTypes[data.systemNatureTaxType] ?? data.systemNatureTaxType ?? '' }}
        </template>
        <template #body-systemNatureIsDeductible="{ data }">
          {{
            natureIsDeductibleLabels[data.systemNatureIsDeductible] ??
            data.systemNatureIsDeductible ??
            ''
          }}
        </template>
        <template #body-salarySystemDisplayPayslip="{ data }">
          {{
            salaryCompositionDisplayPayslips[data.salarySystemDisplayPayslip] ??
            data.salarySystemDisplayPayslip ??
            ''
          }}
        </template>
        <template #body-createdDate="{ data }">{{ formatDate(data.createdDate) }}</template>
        <template #body-modifiedDate="{ data }">{{ formatDate(data.modifiedDate) }}</template>
        <template #actions="{ data }">
          <span
            class="icon icon-plus stt-success row-action-btn"
            title="Thêm thành phần này"
            @click.stop="onAddFromSystem(data)"
          ></span>
        </template>
      </BaseTable>
    </div>
    <!-- Xác nhận đưa vào danh sách sử dụng (batch) -->
    <MsModal :show="confirmAddVisible" title="Thông báo" width="520px" @close="cancelConfirmAdd">
      <template #body>
        <template v-if="(selectedRows?.length || 0) === 1">
          <span>
            Bạn có chắc chắn muốn đưa thành phần lương mặc định
            <strong style="font-weight: bold">{{ selectedRows[0]?.salarySystemName }}</strong>
            vào danh sách sử dụng không?
          </span>
        </template>
        <template v-else>
          <span>
            Bạn có chắc chắn muốn đưa các thành phần lương mặc định đã chọn vào danh sách sử dụng không?
          </span>
        </template>
      </template>
      <template #footer>
        <MsButton class="btn-white" @click="cancelConfirmAdd">Hủy bỏ</MsButton>
        <MsButton class="btn-success" style="margin-left: 8px" :disabled="isAddingFromSystem" @click="confirmAddSelected">Đồng ý</MsButton>
      </template>
    </MsModal>
  </div>
</template>
<script setup>
import { ref, computed, onMounted } from 'vue'
import { useRouter } from 'vue-router'
import HeaderMain from './HeaderMain.vue'
import ActionSalary from './ActionSalary.vue'
import BaseTable from '@/components/bases/ms-table/BaseTable.vue'
import MsButton from '@/components/bases/ms-button/MsButton.vue'
import MsModal from '@/components/bases/ms-modal/MsModal.vue'
import { getAllSalarySystems } from '@/assets/js/services/salarySystem.js'
import { formatDate } from '@/assets/js/common.js'
import { createSalaryCompositionFromSystem } from '@/assets/js/services/salaryCompositionService.js'

const headerActions = []

const router = useRouter()

function onBack() {
  router.back()
}

function onAction(btn) {
  // Dành riêng cho các action mở rộng
}

// Right-header actions
function onFilter() {
  // TODO: mở bảng lọc cho SystemSalary nếu cần
}

const activeFilter = ref('all')
const searchText = ref('')

// Map option code -> numeric type used in API rows
const typeCodeMap = {
  employeeinfo: 0,
  timekeeping: 1,
  sales: 2,
  kpi: 3,
  product: 4,
  salary: 5,
  tax: 6,
  insurance: 7,
  other: 8,
}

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

function onChangeActive(code) {
  activeFilter.value = (code || 'all').toString().toLowerCase()
}
function onSearch(text) {
  searchText.value = (text || '').toString()
}
function onSettings() {
  // TODO: mở cài đặt cột cho SystemSalary nếu cần
}

// Trạng thái bảng và các cột ánh xạ tất cả các trường từ API
const rows = ref([])
const selectedRows = ref([])
const isAddingFromSystem = ref(false)
const loading = ref(false)
const loadError = ref('')
// Modal xác nhận thêm từ lựa chọn
const confirmAddVisible = ref(false)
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
const columns = [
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
  { field: 'salarySystemValueType', header: 'Kiểu giá trị', sortable: true, minWidth: '10rem' },
  { field: 'salarySystemValue', header: 'Giá trị', sortable: true, minWidth: '10rem' },
  { field: 'salarySystemDescription', header: 'Mô tả', sortable: false, minWidth: '20rem' },
  {
    field: 'salarySystemDisplayPayslip',
    header: 'Hiển thị phiếu lương',
    sortable: true,
    minWidth: '16rem',
  },
]

async function onAddFromSystem(row) {
  if (!row || !row.salarySystemId) return
  try {
    await createSalaryCompositionFromSystem(row.salarySystemId)
    // Remove the added row from the system list
    rows.value = (rows.value || []).filter((r) => r?.salarySystemId !== row.salarySystemId)
    // Also ensure it's not left in selection
    selectedRows.value = (selectedRows.value || []).filter(
      (r) => r?.salarySystemId !== row.salarySystemId,
    )
    // Ghi vào sessionStorage để MainSalary ghim bản ghi lên đầu danh sách
    appendRecentAddedToStorage([row.salarySystemId], [row.salarySystemCode])
    // Optional: toast success
    window.dispatchEvent(
      new CustomEvent('ms-toast', {
        detail: { type: 'success', message: 'Thêm thành công từ danh mục hệ thống' },
      }),
    )
  } catch (e) {
    console.error('Thêm từ danh mục hệ thống thất bại:', e)
    const msg = getErrorMessage(e)
    window.dispatchEvent(new CustomEvent('ms-toast', { detail: { type: 'error', message: msg } }))
  }
}

function onClearSelection() {
  selectedRows.value = []
}

async function addSelectedFromSystem() {
  const rowsSel = Array.isArray(selectedRows.value) ? selectedRows.value : []
  if (!rowsSel.length || isAddingFromSystem.value) return
  isAddingFromSystem.value = true
  let errors = 0
  const successIds = []
  const successCodes = []
  for (const r of rowsSel) {
    try {
      await createSalaryCompositionFromSystem(r.salarySystemId)
      successIds.push(r.salarySystemId)
      if (r?.salarySystemCode) successCodes.push(String(r.salarySystemCode))
    } catch (e) {
      console.error('Thêm từ danh mục hệ thống thất bại:', r?.salarySystemId, e)
      errors++
    }
  }
  isAddingFromSystem.value = false
  // Remove successfully added rows from the system list and clear selection
  if (successIds.length > 0) {
    const removeSet = new Set(successIds)
    rows.value = (rows.value || []).filter((r) => !removeSet.has(r?.salarySystemId))
    selectedRows.value = (selectedRows.value || []).filter(
      (r) => !removeSet.has(r?.salarySystemId),
    )
    appendRecentAddedToStorage(successIds, successCodes)
  }
  // Clear selection in any case (e.g., if all failed, leave selection empty for clarity)
  selectedRows.value = []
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

function onRequestAddSelectedFromSystem() {
  const count = Array.isArray(selectedRows.value) ? selectedRows.value.length : 0
  if (count <= 0) return
  confirmAddVisible.value = true
}
function cancelConfirmAdd() {
  confirmAddVisible.value = false
}
async function confirmAddSelected() {
  confirmAddVisible.value = false
  await addSelectedFromSystem()
}

onMounted(async () => {
  try {
    loading.value = true
    const sysRes = await getAllSalarySystems()
    const systems = Array.isArray(sysRes.data) ? sysRes.data : sysRes.data ? [sysRes.data] : []
    // Chỉ hiển thị những bản ghi có salary_system_is_used == 0 (hoặc tương đương)
    rows.value = (systems || []).filter((s) => getSystemIsUsedFlag(s) === 0)
  } catch (e) {
    loadError.value = e?.message || 'Không xác định'
  } finally {
    loading.value = false
  }
})

const emptyMessage = computed(() => {
  if (loading.value) return 'Đang tải dữ liệu...'
  if (loadError.value) return `Lỗi tải dữ liệu: ${loadError.value}`
  return 'Không có bản ghi'
})

// Filtered rows according to the selected component type
const filteredRows = computed(() => {
  const all = rows.value || []
  const key = activeFilter.value
  let list = all
  if (key && key !== 'all') {
    const typeVal = typeCodeMap[key]
    if (typeVal !== undefined) list = list.filter((r) => r?.salarySystemType === typeVal)
  }
  const q = (searchText.value || '').trim().toLowerCase()
  if (!q) return list
  return list.filter((r) => {
    const code = (r?.salarySystemCode ?? '').toString().toLowerCase()
    const name = (r?.salarySystemName ?? '').toString().toLowerCase()
    return code.includes(q) || name.includes(q)
  })
})

// Lưu danh sách vừa thêm vào sessionStorage để MainSalary ghim lên đầu
function appendRecentAddedToStorage(sourceIds, codes) {
  try {
    const raw = sessionStorage.getItem('ms_recent_sys_added')
    const cur = raw ? JSON.parse(raw) : { sourceIds: [], codes: [] }
    const idSet = new Set([...(cur.sourceIds || []), ...(sourceIds || []).filter(Boolean)])
    const codeSet = new Set([...(cur.codes || []), ...(codes || []).filter(Boolean).map(String)])
    sessionStorage.setItem(
      'ms_recent_sys_added',
      JSON.stringify({ sourceIds: Array.from(idSet), codes: Array.from(codeSet) }),
    )
  } catch {}
}

// Chuẩn hóa cờ salary_system_is_used từ API thành 0/1
function getSystemIsUsedFlag(row) {
  try {
    const v =
      row?.salarySystemIsUsed ??
      row?.salary_system_is_used ??
      row?.systemIsUsed ??
      row?.isUsed ??
      0
    if (v === true || v === '1' || v === 1) return 1
    const num = Number(v)
    return Number.isFinite(num) && num === 1 ? 1 : 0
  } catch {
    return 0
  }
}

// Extract a clean API error message for toasts
function getErrorMessage(err) {
  try {
    // Axios-style response with JSON body
    const data = err?.response?.data
    if (data) {
      if (typeof data === 'string') {
        // Try parse JSON string, else return the string itself (trim braces/quotes if any)
        try {
          const parsed = JSON.parse(data)
          if (parsed?.message) return String(parsed.message).replace(/[.\s]*$/, '')
        } catch {}
        return String(data)
          .replace(/^\s*\{.*"message"\s*:\s*"([^"]+)".*\}\s*$/, '$1')
          .replace(/[.\s]*$/, '')
      }
      if (typeof data === 'object') {
        if (data.message) return String(data.message).replace(/[.\s]*$/, '')
        if (data.userMsg) return String(data.userMsg).replace(/[.\s]*$/, '')
        if (data.devMsg) return String(data.devMsg).replace(/[.\s]*$/, '')
      }
    }
    // Fallback to generic error message
    const m = err?.message || 'Thêm thất bại'
    // If the message contains a JSON payload, try to extract message field via regex
    const fromJson = String(m).replace(/^.*\{.*"message"\s*:\s*"([^"]+)".*\}.*$/, '$1')
    if (fromJson && fromJson !== m) return fromJson.replace(/[.\s]*$/, '')
    return String(m)
  } catch {
    return 'Thêm thất bại'
  }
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

.dashboard {
  padding: 30px;
  overflow-x: auto;
}

.header-cell {
  display: flex;
  align-items: center;
  justify-content: space-between;
  font-weight: 600;
}

.row-action-btn {
  cursor: pointer;
}

/* Ensure Select option rows are spaced with label left and tick right */
:deep(.p-select-panel .p-select-option),
:deep(.p-dropdown-panel .p-dropdown-item) {
  display: flex;
  align-items: center;
  justify-content: space-between;
}
/* PrimeVue attribute-based selectors for robustness */
:deep(.p-select-panel [data-pc-section='option']) {
  display: flex;
  align-items: center;
  justify-content: space-between;
}
:deep(.p-dropdown-panel [data-pc-section='item']) {
  display: flex;
  align-items: center;
  justify-content: space-between;
}
/* Hide the tick icon specifically on this page's Select (handled via prop too) */
/* Kept empty to avoid global overrides; visibility controlled by :showActiveTick prop */
</style>
