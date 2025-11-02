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
        :activesOptions="systemActives"
        @filter="onFilter"
        @settings="onSettings"
      />
      <BaseTable
        :value="rows"
        :columns="columns"
        dataKey="salarySystemId"
        :paginator="true"
        :rows="15"
        :rowsPerPageOptions="[15, 25, 50, 100]"
        :emptyMessage="emptyMessage"
      >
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
  </div>
</template>
<script setup>
import { ref, computed, onMounted } from 'vue'
import { useRouter } from 'vue-router'
import HeaderMain from './HeaderMain.vue'
import ActionSalary from './ActionSalary.vue'
import BaseTable from '@/components/bases/ms-table/BaseTable.vue'
import { getAllSalarySystems } from '@/assets/js/services/salarySystem.js'
import { formatDate } from '@/assets/js/common.js'

// Header buttons (optional here; only back is needed)
const headerActions = []

const router = useRouter()

function onBack() {
  router.back()
}

function onAction(btn) {
  // Reserved for future actions
}

// Right-header actions
function onFilter() {
  // TODO: open filter panel for SystemSalary if needed
}
function onSettings() {
  // TODO: open column settings for SystemSalary if needed
}

// Table state and columns mapping all fields from API
const rows = ref([])
const loading = ref(false)
const loadError = ref('')
// Options for the left selects in ActionSalary (rename first item)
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
  { field: 'salarySystemCode', header: 'Mã thành phần', sortable: true, minWidth: '12rem' },
  { field: 'salarySystemName', header: 'Tên thành phần', sortable: true, minWidth: '16rem' },
  { field: 'salarySystemType', header: 'Loại thành phần', sortable: true, minWidth: '8rem' },
  { field: 'salarySystemNature', header: 'Tính chất', sortable: true, minWidth: '8rem' },
  { field: 'systemNatureTaxType', header: 'Chịu thuế', sortable: true, minWidth: '10rem' },
  {
    field: 'systemNatureIsDeductible',
    header: 'Giảm trừ khi tính thuế',
    sortable: true,
    minWidth: '8rem',
  },
  { field: 'salarySystemStandard', header: 'Định mức', sortable: true, minWidth: '16rem' },
  { field: 'salarySystemValueType', header: 'Kiểu giá trị', sortable: true, minWidth: '10rem' },
  { field: 'salarySystemValue', header: 'Giá trị', sortable: true, minWidth: '10rem' },
  { field: 'salarySystemDescription', header: 'Mô tả', sortable: false, minWidth: '20rem' },
  {
    field: 'salarySystemDisplayPayslip',
    header: 'Hiển thị phiếu lương',
    sortable: true,
    minWidth: '12rem',
  },
]

function onAddFromSystem(row) {
  // TODO: implement logic to add this system composition to user's catalog
  console.log('Add from system:', row)
}

onMounted(async () => {
  try {
    loading.value = true
    const res = await getAllSalarySystems()
    const arr = Array.isArray(res.data) ? res.data : res.data ? [res.data] : []
    rows.value = arr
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

/* row action icon styling consistent with MainSalary */
.row-action-btn {
  cursor: pointer;
}
</style>
