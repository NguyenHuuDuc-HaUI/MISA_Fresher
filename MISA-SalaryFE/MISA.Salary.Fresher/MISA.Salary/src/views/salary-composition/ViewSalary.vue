<template>
  <div class="view-salary d-flex flex-direction-column">
    <HeaderMain
      :title="headerTitle"
      :showBack="true"
      :actions="headerActions"
      :split="splitConfig"
      @back="onBack"
      @action="onHeaderAction"
      @split-click="onSplitMain"
      @split-select="onSplitSelect"
    />

    <div
      class="content-card"
      :class="{ 'view-only': isViewOnly }"
      ref="contentRef"
      :style="{ height: containerHeight }"
    >
      <!-- Sử dụng lại MsForm để hiển thị các trường; tương tác bị vô hiệu hóa thông qua CSS bên dưới -->
      <MsForm ref="msFormRef" :autoFocus="false" :showStatus="true" />
    </div>
    <!-- Modal xác nhận xóa -->
    <MsModal :show="confirmDeleteVisible" title="Thông báo" width="520px" @close="cancelDelete">
      <template #body>
        <p>
          Bạn có chắc chắn muốn xóa thành phần lương
          <strong style="font-weight: bold;">{{ detail?.salaryCompositionName }}</strong>
          không?
        </p>
      </template>
      <template #footer>
        <MsButton class="btn-white" @click="cancelDelete">Hủy</MsButton>
        <MsButton class="btn-danger" style="margin-left: 8px" @click="confirmDelete">Xóa</MsButton>
      </template>
    </MsModal>
  </div>
</template>

<script setup>
import { ref, computed, onMounted, onBeforeUnmount, watch, nextTick } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import HeaderMain from './HeaderMain.vue'
import {
  getSalaryCompositionById,
  deleteSalaryCompositionById,
  updateSalaryComposition,
} from '@/assets/js/services/salaryCompositionService.js'
import MsForm from '@/components/bases/ms-form/MsForm.vue'
import MsModal from '@/components/bases/ms-modal/MsModal.vue'
import MsButton from '@/components/bases/ms-button/MsButton.vue'

const route = useRoute()
const router = useRouter()
const id = computed(() => route.params.id)

const detail = ref({})
const loading = ref(false)
const error = ref('')

const headerTitle = computed(() => detail.value?.salaryCompositionName || 'Xem thành phần lương')
const isViewOnly = ref(true)
// Khai báo cấu hình các action trong tiêu đề
const headerActions = computed(() => {
  return isViewOnly.value
    ? [{ key: 'edit', label: 'Sửa', curClass: 'btn-success' }]
    : [
        { key: 'cancel', label: 'Hủy bỏ', curClass: 'btn-white' },
        { key: 'save', label: 'Lưu', curClass: 'btn-success' },
      ]
})
// Khai báo cấu hình cho nút "..." trong tiêu đề
const splitConfig = {
  label: ' ',
  curClass: 'btn-white',
  icon: 'icon-three-dots',
  primaryToggles: true,
  hideToggle: true,
  items: [
    { label: 'Nhân bản', value: 'clone', icon: 'icon-clone' },
    { label: 'Xóa', value: 'delete', icon: 'icon-delete', variant: 'danger' },
  ],
}

function onBack() {
  router.back()
}

// const payslipVal = computed(() => {
//   const v = detail.value?.salaryCompositionDisplayPayslip
//   if (v === 0 || v === 1 || v === 2) return v
//   return 1
// })
// const activeVal = computed(() => {
//   const v = detail.value?.salaryCompositionIsActive
//   return !!v
// })

const msFormRef = ref(null)
const confirmDeleteVisible = ref(false)
const contentRef = ref(null)
const containerHeight = ref('auto')

function updateHeight() {
  if (!contentRef.value) return
  const rect = contentRef.value.getBoundingClientRect()
  const top = rect.top < 0 ? 0 : rect.top
  // trừ đi phần padding dưới cùng của phần tử cha để vùng cuộn kết thúc phẳng mà không có khoảng trống thừa
  let padBottom = 0
  const parent = contentRef.value.parentElement
  if (parent && window.getComputedStyle) {
    const cs = window.getComputedStyle(parent)
    padBottom = parseFloat(cs.paddingBottom || '0') || 0
  }
  containerHeight.value = `calc(100vh - ${Math.ceil(top)}px - ${Math.ceil(padBottom)}px)`
}

async function fetchDetail() {
  if (!id.value) return
  try {
    loading.value = true
    const res = await getSalaryCompositionById(id.value)
    detail.value = res?.data || {}
    // Populate MsForm with fetched data
    nextTick(() => {
      msFormRef.value?.setValues?.(detail.value)
      // Nếu điều hướng ?mode=edit hoặc ?edit=true, sẽ tự động vào chế độ chỉnh sửa
      const q = route.query || {}
      const autoEdit = q.mode === 'edit' || q.edit === 'true' || q.edit === true
      if (autoEdit) {
        isViewOnly.value = false
        msFormRef.value?.focusFirst?.()
      }
    })
  } catch (e) {
    error.value = e?.message || 'Không xác định'
  } finally {
    loading.value = false
  }
}

onMounted(fetchDetail)
watch(id, fetchDetail)

onMounted(() => {
  nextTick(() => {
    updateHeight()
    window.addEventListener('resize', updateHeight)
  })
})

onBeforeUnmount(() => {
  window.removeEventListener('resize', updateHeight)
})
// Hàm xử lý các hành động từ header
function onHeaderAction(btn) {
  if (!btn?.key) return
  if (btn.key === 'edit') {
    isViewOnly.value = false
    nextTick(() => msFormRef.value?.focusFirst?.())
    return
  }
  if (btn.key === 'cancel') {
    nextTick(() => msFormRef.value?.setValues?.(detail.value))
    isViewOnly.value = true
    return
  }
  if (btn.key === 'save') {
    ;(async () => {
      try {
        const valid = await msFormRef.value?.validate?.()
        if (!valid) return
        const values = msFormRef.value?.getValues?.() || {}
        await updateSalaryComposition(id.value, values)
        window.dispatchEvent(
          new CustomEvent('ms-toast', {
            detail: { type: 'success', message: 'Cập nhật thành phần lương thành công' },
          }),
        )
        router.push({ name: 'MainSalary' })
      } catch (e) {
        console.error('Cập nhật thất bại:', e)
        window.dispatchEvent(
          new CustomEvent('ms-toast', {
            detail: { type: 'error', message: 'Cập nhật thành phần lương thất bại' },
          }),
        )
      }
    })()
  }
}

function onSplitMain() {
}
function onSplitSelect(item) {
  if (!item) return
  if (item.value === 'clone') {
    router.push({ name: 'EditSalary', query: { cloneFrom: id.value } })
  }
  if (item.value === 'delete') {
    confirmDeleteVisible.value = true
  }
}

function cancelDelete() {
  confirmDeleteVisible.value = false
}
async function confirmDelete() {
  if (!id.value) return
  try {
    await deleteSalaryCompositionById(id.value)
    window.dispatchEvent(
      new CustomEvent('ms-toast', { detail: { type: 'success', message: 'Xóa thành công' } }),
    )
    router.push({ name: 'MainSalary' })
  } catch (e) {
    console.error('Xóa thất bại:', e)
    window.dispatchEvent(
      new CustomEvent('ms-toast', { detail: { type: 'error', message: 'Xóa thất bại' } }),
    )
  } finally {
    confirmDeleteVisible.value = false
  }
}
</script>

<style scoped>
.view-salary {
  padding: 16px 24px;
  background-color: #f2f2f2;
  display: flex;
  flex-direction: column;
  height: 100%;
  flex: 1 1 auto;
  min-height: 0;
}
/* Ensure the top header section never shrinks */
.view-salary > *:first-child {
  flex: 0 0 auto;
  min-height: 0;
}
.content-card {
  background: #fff;
  /* padding: 16px 20px; */
  border-radius: 4px;
  position: relative;
  min-height: 0; 
  overflow-y: auto;
  overflow-x: hidden;
}

/* Responsive to match MainSalary */
@media (max-width: 768px) {
  .view-salary {
    padding: 12px 16px;
  }
  .content-card {
    padding: 12px 14px;
  }
}
.view-only :deep(.form-wrap .p-inputtext,
			.form-wrap .p-inputtextarea,
			.form-wrap .p-dropdown,
			.form-wrap .p-radiobutton,
			.form-wrap .p-checkbox,
			.form-wrap input,
			.form-wrap textarea,
			.form-wrap select,
			.form-wrap button,
			/* custom radio component */
			.form-wrap .ms-radio,
			.form-wrap .ms-radio__label,
			.form-wrap .ms-radio__input,
			.form-wrap .p-multiselect,
			.form-wrap .p-calendar,
			.form-wrap .p-inputnumber) {
  pointer-events: none;
}

.view-only :deep(.form-wrap) {
  pointer-events: none;
}
</style>
