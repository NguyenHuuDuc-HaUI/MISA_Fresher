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

      <div class="main-content">
        <ActionSalary @change-active="onActiveChange" />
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
            {{ valueTypeLabels[data.salaryCompositionValueType] ?? data.salaryCompositionValueType ?? '' }}
          </template>
          <template #body-createdDate="{ data }">
            {{ formatDate(data.createdDate) }}
          </template>
          <template #body-modifiedDate="{ data }">
            {{ formatDate(data.modifiedDate) }}
          </template>
          <template #body-natureTaxType="{ data }">{{ natureTaxTypes[data.natureTaxType] ?? data.natureTaxType ?? '--' }}</template>
          <template #body-natureIsDeductible="{ data }">{{ natureIsDeductibleLabels[data.natureIsDeductible] ?? data.natureIsDeductible ?? '--' }}</template>
          <template #body-salaryCompositionStandard="{ data }">{{ display(data.salaryCompositionStandard) }}</template>
          <template #body-salaryCompositionIsStandard="{ data }">{{ display(data.salaryCompositionIsStandard) }}</template>
          <template #body-salaryCompositionValue="{ data }">{{ display(data.salaryCompositionValue) }}</template>
          <template #body-valueFormula="{ data }">{{ display(data.valueFormula) }}</template>
          <template #body-structureType="{ data }">{{ display(data.structureType) }}</template>
          <template #body-structureLevel="{ data }">{{ display(data.structureLevel) }}</template>
          <template #body-valueSourceId="{ data }">{{ display(data.valueSourceId) }}</template>
          <template #body-salaryCompositionDescription="{ data }">{{ display(data.salaryCompositionDescription) }}</template>
          <template #body-salaryCompositionDisplayPayslip="{ data }">{{ salaryCompositionDisplayPayslips[data.salaryCompositionDisplayPayslip] ?? data.salaryCompositionDisplayPayslip ?? '--' }}</template>
          <template #body-salaryCompositionSource="{ data }">{{ salaryCompositionSources[data.salaryCompositionSource] ?? data.salaryCompositionSource ?? '--' }}</template>
          <template #body-salaryCompositionIsActive="{ data }">{{ salaryCompositionIsActives[data.salaryCompositionIsActive] ?? data.salaryCompositionIsActive ?? '--' }}</template>

          <template #actions="{ data }">
            <span
              :class="['icon', data.salaryCompositionIsActive ? 'icon-closefollow stt-warning' : 'icon-follow stt-success', 'row-action-btn']"
              :title="data.salaryCompositionIsActive ? 'Ngừng theo dõi' : 'Đang theo dõi'"
              @click.stop="onToggleFollow(data)"
            ></span>
            <span class="icon icon-clone row-action-btn" title="Nhân bản" @click.stop="onClone(data)"></span>
            <span class="icon icon-pencil row-action-btn" title="Sửa" @click.stop="onEdit(data)"></span>
            <span class="icon icon-delete stt-danger row-action-btn" title="Xóa" @click.stop="onDelete(data)"></span>
          </template>
        </BaseTable>
        
      </div>
    </template>

    <!-- Editor mode -->
    <template v-else>
      <EditSalary embedded @close="handleCloseEditor" @saved="handleSaved" @saved-add="handleSavedAdd" />
    </template>

    <!-- Delete confirmation modal -->
    <MsModal
      :show="confirmDeleteVisible"
      title="Thông báo"
      width="520px"
      @close="cancelDelete"
    >
      <template #body>
        <span>
          Bạn có chắc chắn muốn xóa thành phần lương
          <strong>{{ rowPendingDelete?.salaryCompositionName }}</strong>
          không?
        </span>
      </template>
      <template #footer>
        <MsButton class="btn-white" @click="cancelDelete">Hủy</MsButton>
        <MsButton class="btn-danger" style="margin-left: 8px" @click="confirmDelete">Xóa</MsButton>
      </template>
    </MsModal>
  </div>
</template>
<script setup>
import { reactive, ref, computed, onMounted, nextTick } from 'vue'
import { useRouter } from 'vue-router'
import HeaderMain from './HeaderMain.vue'
// import ActionSalary from './ActionSalary.vue'
import MsForm from '@/components/bases/ms-form/MsForm.vue'
import MsButton from '@/components/bases/ms-button/MsButton.vue'
import ActionSalary from './ActionSalary.vue'
import EditSalary from './EditSalary.vue'
import MsTable from '@/components/bases/ms-table/MsTable.vue'
import BaseTable from '@/components/bases/ms-table/BaseTable.vue'
import MsModal from '@/components/bases/ms-modal/MsModal.vue'
import { createSalaryComposition, getAllSalaryCompositions, deleteSalaryCompositionById } from '@/assets/js/services/salaryCompositionService.js'

// Form state bound to MsForm
const form = reactive({
  SalaryCompositionCode: '',
  SalaryCompositionName: '',
  SalaryCompositionNature: '',
  SalaryCompositionType: '',
  SalaryCompositionValueType: '',
  SalaryCompositionDescription: ''
})
// Columns to map API fields onto BaseTable (show all columns; null displays empty)
const apiColumns = [
  { field: 'salaryCompositionCode', header: 'Mã thành phần', sortable: true, minWidth: '16rem' },
  { field: 'salaryCompositionName', header: 'Tên thành phần', sortable: true, minWidth: '16rem' },
  { field: 'salaryCompositionType', header: 'Loại thành phần', sortable: true, minWidth: '16rem' },
  { field: 'salaryCompositionNature', header: 'Tính chất', sortable: true, minWidth: '16rem' },
  { field: 'natureTaxType', header: 'Chịu thuế', sortable: true, minWidth: '16rem' },
  { field: 'natureIsDeductible', header: 'Giảm trừ khi tính thuế', sortable: true, minWidth: '16rem' },
  { field: 'salaryCompositionStandard', header: 'Định mức', sortable: true, minWidth: '16rem' },
  { field: 'salaryCompositionValueType', header: 'Kiểu giá trị', sortable: true, minWidth: '10rem' },
  { field: 'salaryCompositionValue', header: 'Giá trị', sortable: true, minWidth: '10rem' },
  { field: 'salaryCompositionDescription', header: 'Mô tả', sortable: false, minWidth: '20rem' },
  { field: 'salaryCompositionDisplayPayslip', header: 'Hiển thị phiếu lương', sortable: true, minWidth: '16rem' },
  { field: 'salaryCompositionSource', header: 'Nguồn tạo', sortable: true, minWidth: '16rem' },
  { field: 'salaryCompositionIsActive', header: 'Trạng thái', sortable: true, minWidth: '12rem' },
]
const apiRows = ref([])
const selectedRows = ref([])
const tableFilters = ref()
const total = ref(0)
const page = ref(1)
const pageSize = ref(20)
const loading = ref(false)
const loadError = ref('')
const showEditor = ref(false)
const confirmDeleteVisible = ref(false)
const rowPendingDelete = ref(null)
// Active status filter: 'ALL' | 'ACTIVE' | 'INACTIVE'
const activeFilter = ref('ALL')
const filteredRows = computed(() => {
  const rows = apiRows.value || []
  const mode = activeFilter.value
  if (mode === 'ACTIVE') {
    return rows.filter((r) => Boolean(r?.salaryCompositionIsActive) === true)
  }
  if (mode === 'INACTIVE') {
    return rows.filter((r) => Boolean(r?.salaryCompositionIsActive) === false)
  }
  return rows
})

// dictionaries for display mapping (assumptions; fallback to raw value)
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
function formatDate(val) {
  if (!val) return ''
  const d = new Date(val)
  if (isNaN(d.getTime())) return ''
  try {
    return d.toLocaleDateString('vi-VN')
  } catch {
    const dd = String(d.getDate()).padStart(2, '0')
    const mm = String(d.getMonth() + 1).padStart(2, '0')
    const yyyy = d.getFullYear()
    return `${dd}/${mm}/${yyyy}`
  }
}

function display(val) {
  return val === null || val === undefined ? '' : val
}

const emptyMessage = computed(() => {
  if (loading.value) return 'Đang tải dữ liệu...'
  if (loadError.value) return `Lỗi tải dữ liệu: ${loadError.value}`
  return 'Không có bản ghi'
})
onMounted(async () => {
  try {
    loading.value = true
    const res = await getAllSalaryCompositions()
    const arr = Array.isArray(res.data) ? res.data : (res.data ? [res.data] : [])
    apiRows.value = arr
  } catch (e) {
    console.error('Lỗi tải danh sách thành phần lương:', e)
    loadError.value = e?.message || 'Không xác định'
  } finally {
    loading.value = false
  }
})

async function addSalaryComposition() {
  try {
    const res = await createSalaryComposition(form)
    alert('Thêm thành công!')
    console.log('Kết quả:', res.data)
  } catch (err) {
    console.error('Lỗi:', err)
    alert('Có lỗi khi thêm!')
  }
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
  items: [{ label: 'Chọn từ danh mục của hệ thống', value: 'manual' }],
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
  showEditor.value = true
}

function onSplitSelect(item) {
  // handle dropdown selection
}

function onActiveChange(code) {
  activeFilter.value = code || 'ALL'
}

async function reloadList() {
  try {
    loading.value = true
    const res = await getAllSalaryCompositions()
    const arr = Array.isArray(res.data) ? res.data : (res.data ? [res.data] : [])
    apiRows.value = arr
  } catch (e) {
    loadError.value = e?.message || 'Không xác định'
  } finally {
    loading.value = false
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
  // reload listing but keep editor open for next add
  await reloadList()
}

// row action handlers
function onEdit(row) {
  // open editor pre-filled if needed (future: pass id)
  showEditor.value = true
}
function onDelete(row) {
  rowPendingDelete.value = row
  confirmDeleteVisible.value = true
}
function onClone(row) {
  // TODO: implement clone logic (pre-fill form with row data)
  console.log('Clone row', row)
}
function onToggleFollow(row) {
  // TODO: implement follow/unfollow toggle depending on current state
  const next = !row?.salaryCompositionIsActive
  console.log('Toggle follow state to', next ? 'Đang theo dõi' : 'Ngừng theo dõi', row)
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
  } catch (e) {
    console.error('Xóa thất bại:', e)
  } finally {
    confirmDeleteVisible.value = false
    rowPendingDelete.value = null
  }
}

function cancelDelete() {
  confirmDeleteVisible.value = false
  rowPendingDelete.value = null
}
</script>
<style scoped>
.main-salary {
  padding: 16px 24px;
  background-color: #f2f2f2;
}

.main-content {
  flex: 1;
  background-color: #F2F2F2;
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

/* row action icons */
.row-action-btn {
  cursor: pointer;
  margin: 4px;
}

/* Make rows clearly clickable when opening ViewSalary on row hover/click */
:deep(.p-datatable .p-datatable-tbody > tr) {
  cursor: pointer;
}
</style>
