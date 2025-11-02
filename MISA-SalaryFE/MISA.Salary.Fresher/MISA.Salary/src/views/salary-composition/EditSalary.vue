<template>
  <div :class="['edit-salary-root', { 'main-salary': !embedded }]">
    <HeaderMain
      title="Thêm thành phần"
      :showBack="true"
      :actions="headerActions"
      :split="splitConfig"
      @back="onBack"
      @action="onAction"
      @split-click="onSplitMain"
      @split-select="onSplitSelect"
    />

    <div class="main-content" ref="contentRef" :style="{ height: containerHeight }">
      <MsForm ref="msFormRef" />
    </div>
  </div>
</template>
<script setup>
import HeaderMain from './HeaderMain.vue'
import MsForm from '@/components/bases/ms-form/MsForm.vue'
import { ref, onMounted, onBeforeUnmount, nextTick } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import { getSalaryCompositionById } from '@/assets/js/services/salaryCompositionService.js'

const props = defineProps({
  embedded: { type: Boolean, default: false },
  // When provided, prefill the form with these values (used for clone)
  initialValues: { type: Object, default: null },
})
const emit = defineEmits(['close', 'saved', 'saved-add'])

const headerActions = [
  { key: 'cancel', label: 'Hủy bỏ', curClass: 'btn-white' },
  { key: 'save-add', label: 'Lưu và thêm', curClass: 'btn-white' },
  { key: 'save', label: 'Lưu', curClass: 'btn-success' },
]

const router = useRouter()
const route = useRoute()
const splitConfig = null

function onBack() {
  if (props.embedded) emit('close')
  else router.push({ name: 'MainSalary' })
}
const msFormRef = ref()
const contentRef = ref(null)
const containerHeight = ref('auto')

function updateHeight() {
  // Calculate available viewport height from the top of the scroll area
  if (!contentRef.value) return
  const rect = contentRef.value.getBoundingClientRect()
  const top = rect.top < 0 ? 0 : rect.top
  // small bottom padding (16px) to avoid cutting off box shadow/spacing
  containerHeight.value = `calc(100vh - ${Math.ceil(top)}px - 95px)`
}
async function onAction(btn) {
  if ((btn.key === 'save' || btn.key === 'save-add') && msFormRef?.value?.submit) {
    try {
      const ok = await msFormRef.value.submit()
      if (!ok) return
      if (btn.key === 'save') {
        if (props.embedded) emit('saved')
        else router.push({ name: 'MainSalary' })
      } else if (btn.key === 'save-add') {
        // notify parent to refresh list but keep editor open for next entry
        if (props.embedded) emit('saved-add')
        // stay on form and focus first input for next entry
        msFormRef.value?.focusFirst?.()
      }
    } catch (e) {
      // errors already toasted in form
    }
  }
  if (btn.key === 'cancel') {
    // When embedded, cancel should behave like back/close
    if (props.embedded) emit('close')
    else router.push({ name: 'MainSalary' })
  }
}
function onSplitMain() {}
function onSplitSelect() {}

onMounted(async () => {
  // focus first field when opening
  nextTick(() => msFormRef.value?.focusFirst?.())
  // If cloning, prefill values (name/code might be blanked by parent)
  if (props.initialValues && msFormRef.value?.setValues) {
    nextTick(() => msFormRef.value.setValues(props.initialValues))
  }
  // Also support navigation via route query ?cloneFrom=<id> (e.g., ViewSalary three-dots clone)
  const cloneId = route?.query?.cloneFrom
  if (!props.initialValues && cloneId) {
    try {
      const res = await getSalaryCompositionById(cloneId)
      const src = res?.data || {}
      const init = {
        ...src,
        salaryCompositionName: '',
        SalaryCompositionName: '',
        salaryCompositionCode: '',
        SalaryCompositionCode: '',
      }
      nextTick(() => msFormRef.value?.setValues?.(init))
    } catch (e) {
      // silent fail; user can input manually
      console.error('Clone prefill failed:', e)
    }
  }
  // ensure vertical scroll area has explicit height regardless of ancestors
  nextTick(() => {
    updateHeight()
    window.addEventListener('resize', updateHeight)
  })
})

onBeforeUnmount(() => {
  window.removeEventListener('resize', updateHeight)
})
</script>
<style scoped>
.main-salary {
  /* Fill available space and allow inner scroll area to work */
  display: flex;
  flex-direction: column;
  padding: 16px 24px;
  height: 100%;
  flex: 1 1 auto;
  min-height: 0; /* critical for nested flex scrolling */
}
.main-salary > .main-content {
  flex: 1 1 auto;
  min-height: 0; /* enable scrolling container */
  overflow-y: auto; /* only this area scrolls vertically */
  overflow-x: hidden;
  background-color: #F2F2F2;
}
.form-row {
  margin-bottom: 16px;
  gap: 12px;
}
.form-label {
  width: 186px;
  font-weight: 600;
}
.required {
  color: #e53935;
}
.w-100 {
  width: 100%;
}
.w-200 {
  width: 200px;
}
.w-260 {
  width: 260px;
}
.gap-8 {
  gap: 8px;
}
.nature-group {
  gap: 16px;
}
.nature-select {
  width: 240px;
}
.nature-radios label {
  margin: 0 12px 0 6px;
}
.value-block .value-line {
  gap: 10px;
  margin-bottom: 8px;
}
.payslip-group label {
  margin: 0 16px 0 6px;
}
.muted {
  color: #6b7280;
}
.ml-12 {
  margin-left: 12px;
}
.mt-8 {
  margin-top: 8px;
}
.info-icon {
  margin-left: 8px;
  color: #6b7280;
  border: 1px solid #d9d9d9;
  border-radius: 50%;
  width: 18px;
  height: 18px;
  display: inline-flex;
  align-items: center;
  justify-content: center;
  font-size: 12px;
}
</style>
