<template>
  <div class="form-wrap">
    <!-- Tên thành phần -->
    <div class="form-row d-flex align-items-center">
      <label class="form-label">Tên thành phần <span class="required">*</span></label>
      <div class="input-text1">
        <InputText
          ref="firstInputRef"
          v-model="form.SalaryCompositionName"
          @input="onInput('name')"
          placeholder="Nhập tên thành phần"
          class="input-text align-items-center"
        />
        <div v-if="errors.name" class="error-text">{{ errors.name }}</div>
      </div>
    </div>

    <!-- Mã thành phần -->
    <div class="form-row d-flex align-items-center">
      <label class="form-label">Mã thành phần <span class="required">*</span></label>
      <div class="input-text1">
        <InputText
          v-model="form.SalaryCompositionCode"
          @input="onInput('code')"
          placeholder="Nhập mã viết liền"
          class="input-text align-items-center"
        />
        <div v-if="errors.code" class="error-text">{{ errors.code }}</div>
      </div>
    </div>

    <!-- Đơn vị áp dụng -->
    <div class="form-row d-flex align-items-center">
      <label class="form-label">Đơn vị áp dụng</label>
      <template v-if="!readonly">
        <Select v-model="unit" :options="units" optionLabel="name" class="input-text" />
      </template>
      <span v-else class="readonly-text input-text">{{ display.unitName || '—' }}</span>
    </div>

    <!-- Loại thành phần -->
    <div class="form-row d-flex align-items-center">
      <label class="form-label">Loại thành phần <span class="required">*</span></label>
      <div class="input-text1">
        <template v-if="!readonly">
          <Select
            v-model="form.SalaryCompositionType"
            :options="typeOptions"
            optionLabel="name"
            optionValue="value"
            class="input-select align-items-center"
            @change="onSelect('type')"
          />
        </template>
        <span v-else class="readonly-text">{{
          display.typeName || resolveTypeName(form.SalaryCompositionType) || '—'
        }}</span>
        <div v-if="errors.type && !readonly" class="error-text">{{ errors.type }}</div>
      </div>
    </div>

    <!-- Tính chất + Radio -->
    <div class="form-row d-flex align-items-center">
      <label class="form-label">Tính chất <span class="required">*</span></label>
      <div class="nature-group d-flex align-items-center input-text">
        <div class="input-text1">
          <Select
            v-model="form.SalaryCompositionNature"
            :options="natureOptions"
            optionLabel="name"
            optionValue="value"
            class="input-select align-items-center"
            @change="onSelect('nature')"
          />
          <div v-if="errors.nature" class="error-text">{{ errors.nature }}</div>
        </div>
        <div class="nature-radios d-flex align-items-center">
          <MsRadioButton
            inputId="tax1"
            name="tax"
            value="1"
            v-model="form.natureTaxType"
            label="Chịu thuế"
          />
          <MsRadioButton
            inputId="tax2"
            name="tax"
            value="2"
            v-model="form.natureTaxType"
            label="Miễn thuế toàn phần"
          />
          <MsRadioButton
            inputId="tax3"
            name="tax"
            value="3"
            v-model="form.natureTaxType"
            label="Miễn thuế một phần"
          />
        </div>
      </div>
    </div>

    <!-- Định mức -->
    <div class="form-row d-flex align-items-start">
      <label class="form-label">Định mức</label>
      <Textarea
        v-model="form.salaryCompositionStandard"
        autoResize
        rows="3"
        placeholder="Tự động gợi ý công thức và tham số khi gõ"
        class="input-text align-items-center"
      />
    </div>

    <!-- Checkbox vượt định mức -->
    <div class="form-row d-flex align-items-center">
      <label class="form-label"></label>
      <div class="d-flex align-items-center gap-8">
        <Checkbox v-model="form.salaryCompositionIsStandard" :binary="true" inputId="allowExceed" />
        <label for="allowExceed">Cho phép giá trị tính vượt quá định mức</label>
      </div>
    </div>

    <!-- Kiểu giá trị -->
    <div class="form-row d-flex align-items-center">
      <label class="form-label">Kiểu giá trị</label>
      <Select
        v-model="form.SalaryCompositionValueType"
        :options="valueTypes"
        optionLabel="name"
        optionValue="id"
        class="input-select align-items-center"
      />
    </div>

    <!-- Giá trị -->
    <div class="form-row d-flex align-items-start">
      <label class="form-label">Giá trị</label>
      <div class="value-block input-text1" v-if="!readonly">
        <div class="d-flex align-items-center value-line">
          <MsRadioButton
            inputId="vm1"
            name="valueMode"
            value="autoSum"
            v-model="form.salaryCompositionValue"
            label="Tự động cộng tổng giá trị của các nhân viên"
          />
          <Select
            v-model="form.structureType"
            :options="valueScopes"
            optionLabel="name"
            class="input-select align-items-center ml-12"
          />
          <span class="info-icon" title="Chọn phạm vi áp dụng">i</span>
        </div>
        <Select
          v-model="form.valueSourceId"
          :options="valueSources"
          optionLabel="name"
          optionValue="id"
          class="input-select align-items-center ml-12"
          style="margin-bottom: 16px; width: 600px"
        />

        <div class="d-flex align-items-center value-line">
          <MsRadioButton
            inputId="vm2"
            name="valueMode"
            value="formula"
            v-model="form.salaryCompositionValue"
            label="Tính theo công thức tự đặt"
          />
        </div>

        <Textarea
          v-model="form.valueFormula"
          autoResize
          rows="3"
          placeholder="Tự động gợi ý công thức và tham số khi gõ"
          class="input-text mt-8"
        />
      </div>
      <div class="value-readonly input-text1" v-else>
        <div><strong>Chế độ:</strong> {{ display.valueModeLabel }}</div>
        <div v-if="display.structureTypeName">
          <strong>Phạm vi:</strong> {{ display.structureTypeName }}
        </div>
        <div v-if="display.valueSourceName">
          <strong>Nguồn:</strong> {{ display.valueSourceName }}
        </div>
        <div v-if="form.valueFormula" class="mt-8">
          <strong>Công thức:</strong>
          <pre class="code-block">{{ form.valueFormula }}</pre>
        </div>
      </div>
    </div>

    <!-- Mô tả -->
    <div class="form-row d-flex align-items-start">
      <label class="form-label">Mô tả</label>
      <Textarea
        v-model="form.SalaryCompositionDescription"
        autoResize
        rows="3"
        class="input-text"
      />
    </div>

    <!-- Hiển thị trên phiếu lương -->
    <div class="form-row d-flex align-items-center">
      <label class="form-label">Hiển thị trên phiếu lương</label>
      <div class="d-flex align-items-center payslip-group">
        <MsRadioButton
          inputId="ps1"
          name="payslip"
          value="yes"
          v-model="form.salaryCompositionDisplayPayslip"
          label="Có"
        />
        <MsRadioButton
          inputId="ps2"
          name="payslip"
          value="no"
          v-model="form.salaryCompositionDisplayPayslip"
          label="Không"
        />
        <MsRadioButton
          inputId="ps3"
          name="payslip"
          value="nonzero"
          v-model="form.salaryCompositionDisplayPayslip"
          label="Chỉ hiển thị nếu giá trị khác 0"
        />
      </div>
    </div>

    <!-- Nguồn tạo -->
    <div class="form-row d-flex align-items-center">
      <label class="form-label">Nguồn tạo</label>
      <span class="muted">Tự thêm</span>
    </div>

    <!-- Trạng thái (chỉ hiển thị trong ViewSalary) -->
    <div v-if="showStatus" class="form-row d-flex align-items-center">
      <label class="form-label">Trạng thái</label>
      <div class="d-flex align-items-center payslip-group">
        <MsRadioButton
          inputId="st1"
          name="active"
          :value="true"
          v-model="form.salaryCompositionIsActive"
          label="Đang theo dõi"
        />
        <MsRadioButton
          inputId="st2"
          name="active"
          :value="false"
          v-model="form.salaryCompositionIsActive"
          label="Ngừng theo dõi"
        />
      </div>
    </div>

    <!-- Toast container -->
    <MsToast ref="toastRef" />
  </div>
</template>
<script setup>
import MsButton from '@/components/bases/ms-button/MsButton.vue'
import { ref, reactive, onMounted, nextTick } from 'vue'
import InputText from 'primevue/inputtext'
import Textarea from 'primevue/textarea'
import Checkbox from 'primevue/checkbox'
import MsRadioButton from '@/components/bases/ms-radiobutton/MsRadioButton.vue'
import { createSalaryComposition } from '@/assets/js/services/salaryCompositionService.js'
import MsToast from '@/components/bases/ms-toast/MsToast.vue'

const props = defineProps({
  autoFocus: { type: Boolean, default: true },
  readonly: { type: Boolean, default: false },
  showStatus: { type: Boolean, default: false },
})

// core API form that current backend expects (as per existing MsForm behavior)
const form = reactive({
  SalaryCompositionCode: '',
  SalaryCompositionName: '',
  SalaryCompositionNature: null,
  SalaryCompositionType: null,
  SalaryCompositionValueType: null,
  SalaryCompositionDescription: '',
  salaryCompositionIsActive: true,
})

// validation state
const errors = reactive({ name: '', code: '', type: '', nature: '' })

// UI-only fields (kept locally for UX; not posted by current MsForm behavior)
const unit = ref(null)
const units = ref([
  { id: 1, name: 'Misa Test pdthien 2024' },
  { id: 2, name: 'Đơn vị A' },
  { id: 3, name: 'Đơn vị B' },
])
const organizations = ref([
  { id: 1, name: 'Misa Test pdthien 2024' },
  { id: 2, name: 'Đơn vị A' },
  { id: 3, name: 'Đơn vị B' },
])
const typeOptions = ref([
  { value: 1, name: 'Phụ cấp' },
  { value: 2, name: 'Khấu trừ' },
  { value: 3, name: 'Thưởng' },
])
const natureOptions = ref([
  { value: 1, name: 'Thu nhập' },
  { value: 2, name: 'Chi phí' },
  { value: 3, name: 'Khác' },
])
const valueTypes = ref([
  { id: 1, name: 'Tiền tệ' },
  { id: 2, name: 'Số' },
  { id: 3, name: 'Phần trăm' },
  { id: 4, name: 'Chữ' },
  { id: 5, name: 'Ngày' },
])
const valueScopes = ref([
  { id: 1, name: 'Trong cùng đơn vị công tác' },
  { id: 2, name: 'Dưới quyền' },
  { id: 3, name: 'Thuộc cơ cấu tổ chức' },
])
// minimal sources to avoid undefined in edit mode; replace with real data when wired
const valueSources = ref([
  { id: 1, name: 'Mặc định' },
  { id: 2, name: 'Nguồn khác' },
])

const taxNature = ref(1)
const quota = ref('')
const allowExceed = ref(false)
const valueType = ref(null)
const valueMode = ref('formula')
const valueScope = ref(null)
const formula = ref('')
const description = ref('')
const showOnPayslip = ref('yes')
const toastRef = ref(null)
const codeEditedByUser = ref(false)

// display-only labels for readonly mode
const display = reactive({
  unitName: '',
  typeName: '',
  valueModeLabel: '',
  structureTypeName: '',
  valueSourceName: '',
})

const typeDict = {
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
const structureTypeDict = {
  1: 'Trong cùng đơn vị công tác',
  2: 'Dưới quyền',
  3: 'Thuộc cơ cấu tổ chức',
}
function dictLabel(dict, v) {
  if (v === undefined || v === null || v === '') return ''
  const n = Number(v)
  return Object.prototype.hasOwnProperty.call(dict, n) ? dict[n] : ''
}
function resolveTypeName(v) {
  return dictLabel(typeDict, v)
}

const firstInputRef = ref(null)

async function submit() {
  // Validate required fields
  errors.name = form.SalaryCompositionName?.trim() ? '' : 'Không được để trống'
  errors.code = form.SalaryCompositionCode?.trim() ? '' : 'Không được để trống'
  errors.type =
    form.SalaryCompositionType !== null &&
    form.SalaryCompositionType !== undefined &&
    form.SalaryCompositionType !== ''
      ? ''
      : 'Không được để trống'
  errors.nature =
    form.SalaryCompositionNature !== null &&
    form.SalaryCompositionNature !== undefined &&
    form.SalaryCompositionNature !== ''
      ? ''
      : 'Không được để trống'

  //Hàm kiểm tra nếu có lỗi thì không cho submit
  const hasError = Object.values(errors).some(Boolean)
  //Hàm dừng nếu có lỗi
  if (hasError) return false

  // Trả về kết quả
  try {
    await createSalaryComposition(form)
    // Toast success
    const payload = { type: 'success', message: 'Thêm thành công' }
    // local toast (visible if component stays mounted)
    toastRef.value?.show(payload)
    // global toast (persists across route change)
    window.dispatchEvent(new CustomEvent('ms-toast', { detail: payload }))
  } catch (e) {
    // Log detailed backend error for debugging
    console.error('Thêm thất bại:', e?.response?.data || e)
    const payload = { type: 'error', message: 'Thêm thất bại' }
    toastRef.value?.show(payload)
    window.dispatchEvent(new CustomEvent('ms-toast', { detail: payload }))
    throw e
  }

  // Đặt lại biểu mẫu sau khi thành công
  resetForm();
  // default trạng thái đang theo dõi cho bản ghi mới
  form.salaryCompositionIsActive = true

  return true
}
function resetForm(){
  form.SalaryCompositionCode = ''
  form.SalaryCompositionName = ''
  form.SalaryCompositionNature = ''
  form.SalaryCompositionType = ''
  form.SalaryCompositionValueType = null
  form.SalaryCompositionDescription = ''
  unit.value = null
  taxNature.value = 1
  quota.value = ''
  allowExceed.value = false
  valueType.value = null
  valueMode.value = 'formula'
  valueScope.value = null
  formula.value = ''
  description.value = ''
  showOnPayslip.value = 'yes'
  codeEditedByUser.value = false
}

//Hàm xử lý khi nhập liệu
function generateCodeFromName(name) {
  if (!name) return ''
  const withoutAccents = name.normalize('NFD').replace(/[\u0300-\u036f]/g, '') // remove diacritics
  let s = withoutAccents
    .replace(/[^A-Za-z0-9]+/g, '_') // non-alphanum to underscore
    .replace(/^_+|_+$/g, '') // trim leading/trailing underscores
    .replace(/_+/g, '_') // collapse multiple underscores
    .toUpperCase()
  return s
}

function onInput(field) {
  if (field === 'name') {
    if (form.SalaryCompositionName?.trim()) errors.name = ''
    // Auto-generate code while user has not edited code manually
    if (!codeEditedByUser.value) {
      form.SalaryCompositionCode = generateCodeFromName(form.SalaryCompositionName)
    }
  }
  if (field === 'code') {
    codeEditedByUser.value = true
    if (form.SalaryCompositionCode?.trim()) errors.code = ''
  }
}

function onSelect(field) {
  if (
    field === 'type' &&
    form.SalaryCompositionType !== null &&
    form.SalaryCompositionType !== undefined
  )
    errors.type = ''
  if (
    field === 'nature' &&
    form.SalaryCompositionNature !== null &&
    form.SalaryCompositionNature !== undefined
  )
    errors.nature = ''
}

// Hiển thị submit để lớp cha (EditSalary) có thể kích hoạt lưu từ nút header của nó
function focusFirst() {
  // Focus underlying input element of PrimeVue InputText
  nextTick(() => {
    const el = firstInputRef.value?.$el?.querySelector('input') || firstInputRef.value?.$el
    el && el.focus && el.focus()
  })
}

onMounted(() => {
  if (props.autoFocus) {
    focusFirst()
  }
})

function setValues(data) {
  if (!data) return
  // Map API camelCase or same-case fields into MsForm's expected keys
  const pick = (a, b) => (a !== undefined && a !== null ? a : b)
  form.SalaryCompositionCode = pick(data.SalaryCompositionCode, data.salaryCompositionCode)
  form.SalaryCompositionName = pick(data.SalaryCompositionName, data.salaryCompositionName)

  // Nature: API may be 0..2; MsForm options expect 1..3
  const natureRaw = pick(data.SalaryCompositionNature, data.salaryCompositionNature)
  form.SalaryCompositionNature =
    natureRaw == null ? null : Number(natureRaw) + (Number(natureRaw) <= 3 ? 1 : 0)

  // Type: backend may be 0..n; edit options use 1..3. Keep raw for edit; compute display name for readonly.
  const typeRaw = pick(data.SalaryCompositionType, data.salaryCompositionType)
  form.SalaryCompositionType = typeRaw
  display.typeName =
    pick(data.SalaryCompositionTypeName, data.salaryCompositionTypeName) ||
    dictLabel(typeDict, typeRaw)

  // ValueType: API may be 0..4; MsForm options expect 1..5
  const vtRaw = pick(data.SalaryCompositionValueType, data.salaryCompositionValueType)
  form.SalaryCompositionValueType =
    vtRaw == null ? null : Number(vtRaw) >= 0 && Number(vtRaw) <= 4 ? Number(vtRaw) + 1 : vtRaw

  form.SalaryCompositionDescription = pick(
    data.SalaryCompositionDescription,
    data.salaryCompositionDescription,
  )

  // Optional extended fields used in the form UI
  form.salaryCompositionStandard = pick(
    data.salaryCompositionStandard,
    data.SalaryCompositionStandard,
  )
  form.salaryCompositionIsStandard = pick(
    data.salaryCompositionIsStandard,
    data.SalaryCompositionIsStandard,
  )

  // Value mode and related params (best-effort)
  const formulaText = pick(data.valueFormula, data.ValueFormula)
  form.valueFormula = formulaText
  // Derive mode: if there is a formula, assume 'formula', else 'autoSum'
  form.salaryCompositionValue = formulaText && String(formulaText).trim() ? 'formula' : 'autoSum'
  form.structureType = pick(data.structureType, data.StructureType)
  form.valueSourceId = pick(data.valueSourceId, data.ValueSourceId)
  display.structureTypeName = dictLabel(structureTypeDict, form.structureType)
  display.valueSourceName = pick(data.valueSourceName, data.ValueSourceName) || ''
  display.valueModeLabel =
    form.salaryCompositionValue === 'formula'
      ? 'Tính theo công thức tự đặt'
      : 'Tự động cộng tổng giá trị của các nhân viên'

  // Payslip display: API likely 0/1/2 -> yes/no/nonzero
  const payslipRaw = pick(
    data.salaryCompositionDisplayPayslip,
    data.SalaryCompositionDisplayPayslip,
  )
  form.salaryCompositionDisplayPayslip =
    payslipRaw === 1 || payslipRaw === '1'
      ? 'yes'
      : payslipRaw === 0 || payslipRaw === '0'
        ? 'no'
        : payslipRaw === 2 || payslipRaw === '2'
          ? 'nonzero'
          : form.salaryCompositionDisplayPayslip

  // Tax type: API 0..2 -> MsForm radios expect '1' | '2' | '3'
  const taxRaw = pick(data.natureTaxType, data.NatureTaxType)
  form.natureTaxType =
    taxRaw === undefined || taxRaw === null ? form.natureTaxType : String(Number(taxRaw) + 1)

  // Unit/Organization display name (readonly)
  display.unitName =
    pick(data.organizationName, data.OrganizationName) || pick(data.unitName, data.UnitName) || ''

  // Map Unit select value by name; if not found in list, inject it for display
  const uName = display.unitName
  if (uName) {
    let found = units.value.find((u) => u.name === uName)
    if (!found) {
      found = { id: -1, name: uName }
      units.value = [found, ...units.value]
    }
    unit.value = found
  }

  // Ensure Type select displays correct option: if API provides type name not in typeOptions, add it
  if (
    display.typeName &&
    form.SalaryCompositionType !== null &&
    form.SalaryCompositionType !== undefined
  ) {
    const existing = typeOptions.value.find((o) => o.value === form.SalaryCompositionType)
    if (!existing) {
      typeOptions.value = [
        { value: form.SalaryCompositionType, name: display.typeName },
        ...typeOptions.value,
      ]
    }
  }

  // Ensure Value Source select shows API-provided option
  if (form.valueSourceId != null) {
    const vsExisting = valueSources.value.find((v) => v.id === form.valueSourceId)
    if (!vsExisting && display.valueSourceName) {
      valueSources.value = [
        { id: form.valueSourceId, name: display.valueSourceName },
        ...valueSources.value,
      ]
    }
  }

  // Active status
  const activeRaw = pick(data.salaryCompositionIsActive, data.SalaryCompositionIsActive)
  form.salaryCompositionIsActive =
    activeRaw === undefined || activeRaw === null
      ? form.salaryCompositionIsActive
      : Boolean(activeRaw)
}

defineExpose({ submit, focusFirst, setValues })
</script>
<style scoped>
.form-wrap {
  padding: 40px;
  background: #fff;
  border-radius: 8px;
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
.input-text {
  width: 676px;
  height: 36px;
  font-size: 14px;
}
.input-select {
  width: 237px;
  height: 36px;
}
/* style for readonly inline text to align with inputs */
.readonly-text {
  line-height: 36px;
  display: inline-block;
}
/* When a row places controls directly (no wrapper div), keep the same 80% rule */

.w-80 {
  width: 676px;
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
/* Ensure the select wrapper inside nature-group doesn't consume full width */
.nature-group > .input-text {
  width: auto;
  flex: 0 0 auto;
}
/* Keep radios right next to the select */
.nature-radios {
  flex: 0 0 auto;
}
.value-block .value-line {
  gap: 10px;
  margin-bottom: 8px;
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
.code-block {
  background: #f5f5f5;
  border: 1px solid #e5e7eb;
  border-radius: 4px;
  padding: 8px;
  white-space: pre-wrap;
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
.error-text {
  color: #e53935;
  font-size: 12px;
  margin-top: 4px;
}
/* spacing between custom radios */
.nature-radios :deep(.ms-radio) + :deep(.ms-radio) {
  margin-left: 16px;
}
.payslip-group :deep(.ms-radio) + :deep(.ms-radio) {
  margin-left: 16px;
}
</style>
